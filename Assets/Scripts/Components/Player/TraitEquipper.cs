using PurrNet.Pooling;
using PurrNet.Prediction;
using System.Collections.Generic;
using UnityEngine;

public class TraitEquipper : BaseObject<TraitEquipper.Input, TraitEquipper.State>
{
    [SerializeField] private SkinnedMeshRenderer _defaultSkin;

    private Player _player;

    private List<string> _traitsToEquip = new();
    private List<TraitType> _typesToRemove = new();

    public void EquipTrait(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (_player == null || !_player.OwnerIsLocalPlayer()) return;
        if (_traitsToEquip.Contains(id)) return;

        if (!RegistryManager.TryGetRegisteredTrait(id, out var trait))
        {
            Debug.Log($"({nameof(TraitEquipper)}) The trait ID {id} is not registered.");
            return;
        }

        _traitsToEquip.Add(trait.Definition.ID);
    }

    public void RequestRemoveTraitOfType(TraitType type)
    {
        if (!currentState.activeTraits.ContainsKey(type)) return;
        if (_typesToRemove.Contains(type)) return;

        _typesToRemove.Add(type);
    }

    protected override void GetFinalInput(ref Input input)
    {
        input.traitsToEquip = DisposableList<string>.Create(_traitsToEquip);
        input.typesToRemove = DisposableList<TraitType>.Create(_typesToRemove);
    }

    protected override State GetInitialState() => new State() { activeTraits = new() };

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (!input.traitsToEquip.isDisposed && input.traitsToEquip.Count > 0)
        {
            foreach (var trait in input.traitsToEquip)
            {
                SimulateEquipTrait(trait, ref state);
            }

            _traitsToEquip.Clear();
        }

        if (!input.typesToRemove.isDisposed && input.typesToRemove.Count > 0)
        {
            foreach (var type in input.typesToRemove)
            {
                RemoveTraitOfType(type);
            }

            _typesToRemove.Clear();
        }
    }

    private void SimulateEquipTrait(string traitToEquip, ref State state)
    {
        if (!RegistryManager.TryGetRegisteredTrait(traitToEquip, out var trait))
        {
            Debug.Log($"({nameof(TraitEquipper)}) The trait ID {id} is not registered.");
            return;
        }

        if (!PredictionManager.TryCreate(trait.gameObject, out PredictedObjectID newInstanceID, out GameObject newInstance)) return;
        if (!newInstance.TryGetComponent(out PlayerTrait newPlayerTrait))
        {
            Debug.Log($"({nameof(TraitEquipper)}) Couldn't find a {nameof(PlayerTrait)} component on the spawned GameObject {newInstance.name}.");
            return;
        }

        // remove existing, if any
        RemoveTraitOfType(trait.Definition.Type);

        // remove conflicting, if any
        switch (trait.Definition.Type)
        {
            case TraitType.Head:
            case TraitType.Body:
                RemoveTraitOfType(TraitType.FullBody);
                break;
            case TraitType.FullBody:
                RemoveTraitOfType(TraitType.Body);
                RemoveTraitOfType(TraitType.Head);
                break;
            case TraitType.Skin:
                if (_defaultSkin != null) _defaultSkin.enabled = false;
                break;
        }

        newInstance.transform.SetParent(transform);
        newInstance.transform.localPosition = Vector3.zero;
        newInstance.transform.localRotation = Quaternion.identity;

        newPlayerTrait.RemapToPlayer(_player);

        state.activeTraits[trait.Definition.Type] = newInstanceID;
    }

    private void RemoveTraitOfType(TraitType type)
    {
        if (!currentState.activeTraits.TryGetValue(type, out var existingTrait)) return;

        if (existingTrait.HasValue) PredictionManager.Destroy(existingTrait.Value);

        currentState.activeTraits.Remove(type);

        // show default skin when removing non-default skins
        if (type == TraitType.Skin && _defaultSkin != null) _defaultSkin.enabled = true;
    }

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    public struct Input : IPredictedData
    {
        public DisposableList<string> traitsToEquip;
        public DisposableList<TraitType> typesToRemove;

        public void Dispose()
        {
            traitsToEquip.Dispose(); 
            typesToRemove.Dispose();
        }
    }

    public struct State : IPredictedData<State>
    {
        public Dictionary<TraitType, PredictedObjectID?> activeTraits;

        public void Dispose() { }
    }
}
