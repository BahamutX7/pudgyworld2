using PurrNet.Prediction;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerTrait : BaseObject<PlayerTrait.Input, PlayerTrait.State>
{
    [SerializeField] private TraitDefinition _definition;
    [SerializeField] private List<SkinnedMeshRenderer> _skinnedMeshRenderers;
    public TraitDefinition Definition => _definition;
    public IReadOnlyList<SkinnedMeshRenderer> SkinnedMeshRenderer => _skinnedMeshRenderers;

    private Input _localInput;
    private bool _isRemapped = false;

    public void RemapToPlayer(Player player)
    {
        if (player == null) return;

        _localInput.playerToRemapTo = player.id.objectId;
    }

    protected override void GetFinalInput(ref Input input) => input = _localInput;

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (_isRemapped) return;
        if (!input.playerToRemapTo.HasValue) return;
        if (!input.playerToRemapTo.TryGetComponent(PredictionManager.Instance, out Player player)) return;

        foreach (var skinnedMeshRenderer in _skinnedMeshRenderers)
        {
            RemapBones(skinnedMeshRenderer, player.ArmatureRootBone);
        }
        
        _isRemapped = true;
    }

    private void RemapBones(SkinnedMeshRenderer skinnedMeshRenderer, Transform playerRootBone)
    {
        if (playerRootBone == null)
        {
            Debug.LogError($"({nameof(PlayerTrait)}) Player Armature Root is null.");
            return;
        }

        if (skinnedMeshRenderer == null)
        {
            Debug.LogError($"({nameof(PlayerTrait)}) SkinnedMeshRenderer is null.");
            return;
        }

        if (skinnedMeshRenderer.rootBone == null)
        {
            Debug.LogError($"({nameof(PlayerTrait)}) SkinnedMeshRenderer's root bone is null.");
            return;
        }

        Transform[] playerBones = playerRootBone.GetComponentsInChildren<Transform>();
        Transform[] traitBones = skinnedMeshRenderer.bones;

        Dictionary<string, Transform> playerBoneRegistry = new();
        foreach (var bone in playerBones) playerBoneRegistry[bone.name] = bone;

        Transform[] remappedBones = new Transform[traitBones.Length];
        for (int i = 0; i < traitBones.Length; i++)
        {
            if (!playerBoneRegistry.TryGetValue(traitBones[i].name, out var correspondingPlayerBone))
            {
                Debug.LogError($"({nameof(PlayerTrait)}) The trait bone {traitBones[i].name} doesn't match any player bone.");
                return;
            }

            remappedBones[i] = correspondingPlayerBone;
        }

        skinnedMeshRenderer.bones = remappedBones;
        skinnedMeshRenderer.rootBone = playerRootBone;
    }

    public struct Input : IPredictedData
    {
        public PredictedObjectID? playerToRemapTo;

        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }

#if UNITY_EDITOR
    public void AssignDefinition(TraitDefinition definition) => _definition = definition;
    public void AssignSkinnedMeshRenderer(IEnumerable<SkinnedMeshRenderer> skinnedMeshRenderers, Material materialOverrde = null)
    {
        _skinnedMeshRenderers = skinnedMeshRenderers.ToList();

        if (materialOverrde == null) return;

        foreach (var skinnedMeshRenderer in _skinnedMeshRenderers)
        {
            skinnedMeshRenderer.material = materialOverrde;
        }
    }
#endif
}
