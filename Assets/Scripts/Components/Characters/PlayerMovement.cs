using PurrNet;
using UnityEngine;

public class PlayerMovement : MovementStateMachine
{
    private Player _player;

    protected override void Awake()
    {
        base.Awake();
        
        if (TryGetComponent(out _player))
        {
            _player.PlayerInputIndexChanged += HandlePlayerInputIndexChanged;
        }
    }

    protected override void OnDestroy()
    {
        if (_player != null)
        {
            _player.PlayerInputIndexChanged -= HandlePlayerInputIndexChanged;
        }
    }

    private void HandlePlayerInputIndexChanged(int oldIndex, int newIndex)
    {
        UnregisterEvents(oldIndex);
        RegisterEvents(newIndex);
    }

    private void UnregisterEvents(int index)
    {
        if (index < 0 || index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        EventManager.InputEvents.PlayerInputEvents[index].Move -= SetInputDirection;

        _active = false;
    }

    private void RegisterEvents(int index)
    {
        if (index < 0 || index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        EventManager.InputEvents.PlayerInputEvents[index].Move += SetInputDirection;

        _active = true;
    }
}
