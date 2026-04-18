using PurrNet.Prediction;
using System.Collections.Generic;
using UnityEngine;

public class TraitEquipper : BaseObject<TraitEquipper.Input, TraitEquipper.State>
{
    [SerializeField] private SkinnedMeshRenderer _defaultSkin;

    private Player _player;

    private Input _localInput;

    public void EquipTrait(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (_player == null || !_player.OwnerIsLocalPlayer()) return;
        if (!string.IsNullOrEmpty(_localInput.traitToEquip)) return;

        if (!RegistryManager.TryGetRegisteredTrait(id, out var trait))
        {
            Debug.Log($"({nameof(TraitEquipper)}) The trait ID {id} is not registered.");
            return;
        }

        _localInput.traitToEquip = trait.Definition.ID;
    }

    public void RequestRemoveTraitOfType(TraitType type)
    {
        if (!currentState.activeTraits.ContainsKey(type)) return;

        _localInput.typeToRemove = type;
    }

    protected override void GetFinalInput(ref Input input) => input = _localInput;

    protected override State GetInitialState() => new State() { activeTraits = new() };

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (!string.IsNullOrEmpty(input.traitToEquip))
        {
            SimulateEquipTrait(input.traitToEquip, ref state);
        }

        if (input.typeToRemove.HasValue)
        {
            RemoveTraitOfType(input.typeToRemove.Value);

            _localInput.typeToRemove = null; // keep this outside the function since the function is also used internally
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

        _localInput.traitToEquip = string.Empty;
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
        public string traitToEquip;
        public TraitType? typeToRemove;

        public void Dispose() {}
    }

    public struct State : IPredictedData<State>
    {
        public Dictionary<TraitType, PredictedObjectID?> activeTraits;

        public void Dispose() { }
    }
}
