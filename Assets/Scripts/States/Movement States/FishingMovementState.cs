using Unity.VisualScripting;
using UnityEngine;

public class FishingMovementState : RestrictedMovementState
{
    [SerializeField] private bool _debug = false;
    [SerializeField] private TraitDefinition _defaultRodTrait;
    [SerializeField] private TraitDefinition _defaultRopeTrait;
    [SerializeField] private TraitDefinition _defaultBaitTrait;

    private TraitEquipper _traitEquipper;
    private FishingStep[] _sequence;

    public override void Enter()
    {
        base.Enter();

        if (_traitEquipper != null)
        {
            if (_defaultRodTrait != null) _traitEquipper.EquipTrait(_defaultRodTrait.ID);
            if (_defaultRopeTrait != null) _traitEquipper.EquipTrait(_defaultRopeTrait.ID);
            if (_defaultBaitTrait != null) _traitEquipper.EquipTrait(_defaultBaitTrait.ID);
        }

        _player.RequestAnimationTrigger(AnimationTriggerConstants.FISHING_IDLE_TRIGGER);

        if (_player.PredictedRigidbody != null)
        {
            _player.PredictedRigidbody.linearVelocity = Vector3.zero;
            _player.PredictedRigidbody.angularVelocity = Vector3.zero;
            _player.PredictedRigidbody.isKinematic = true;
        }
    }

    public override void Exit()
    {
        base.Exit();

        if (_traitEquipper != null)
        {
            _traitEquipper.RequestRemoveTraitOfType(TraitType.Rod);
            _traitEquipper.RequestRemoveTraitOfType(TraitType.Rope);
            _traitEquipper.RequestRemoveTraitOfType(TraitType.Bait);
        }

        if (_player.PredictedRigidbody != null)
        {
            _player.PredictedRigidbody.isKinematic = false;
        }
    }

    protected override void LateAwake()
    {
        base.LateAwake();

        if (_player == null) return;

        _traitEquipper = _player.GetComponent<TraitEquipper>();
        _player.StartedFishing += HandleStartedFishing;
    }

    private void HandleStartedFishing(FishingStep[] sequence)
    {
        _sequence = sequence;
        machine.SetState(this);

        Debug.Log($"Entered fishing state with sequence: {sequence.ToCommaSeparatedString()}");
    }
}
