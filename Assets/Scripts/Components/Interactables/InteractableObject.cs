using PurrNet.Prediction;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractableObject<TState> : PredictedIdentity<TState>, IInteractable
    where TState : struct, IPredictedData<TState>
{
    [SerializeField] private LocalPlayerTrigger _playerRangeTrigger;

    public bool AllowInteract(Player player) => _playersInRange.Contains(player);

    public abstract void Interact(Player player);

    private HashSet<Player> _playersInRange = new();

    protected virtual void Awake()
    {
        if (_playerRangeTrigger == null) return;

        _playerRangeTrigger.LocalPlayerEntered += HandleLocalPlayerEnteredRange;
        _playerRangeTrigger.LocalPlayerExited += HandleLocalPlayerExitedRange;
    }

    protected virtual void OnDestroy()
    {
        if (_playerRangeTrigger == null) return;

        _playerRangeTrigger.LocalPlayerEntered -= HandleLocalPlayerEnteredRange;
        _playerRangeTrigger.LocalPlayerExited -= HandleLocalPlayerExitedRange;
    }

    protected virtual void OnLocalPlayerEnteredRange(Player player) { }
    protected virtual void OnLocalPlayerExitedRange(Player player) { }

    private void HandleLocalPlayerEnteredRange(Player player)
    {
        _playersInRange.Add(player);
        OnLocalPlayerEnteredRange(player);
    }

    private void HandleLocalPlayerExitedRange(Player player)
    {
        _playersInRange.Remove(player);
        OnLocalPlayerExitedRange(player);
    }
}
