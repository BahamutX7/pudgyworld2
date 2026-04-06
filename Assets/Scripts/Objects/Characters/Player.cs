using System;
using UnityEngine;

public class Player : BaseCharacter
{
    [Header("Runtime")]
    [SerializeField] private int _playerInputIndex = 0;

    public int PlayerInputIndex
    {
        get => _playerInputIndex;
        set
        {
            if (value < 0) return;
            if (value == _playerInputIndex) return;
            PlayerInputIndexChanged?.Invoke(_playerInputIndex, value); // invoke before setting to pass before and after
            _playerInputIndex = value;
        }
    }

    public event Action<int, int> PlayerInputIndexChanged = delegate { };

    public override void Initialize()
    {
        base.Initialize();

        var oldPlayerInputIndex = PlayerInputIndex;
        InputManager.Instance.RegisterPlayer(this);
        PlayerInputIndexChanged?.Invoke(oldPlayerInputIndex, _playerInputIndex);
    }

    protected override void Awake()
    {
        base.Awake();

        PlayerInputIndexChanged += HandlePlayerInputIndexChanged;
    }

    private void HandlePlayerInputIndexChanged(int oldIndex, int newIndex)
    {
        UnregisterInputEventHandlers(oldIndex);
        if (OwnerIsLocalPlayer) RegisterInputEventHandlers(newIndex);
    }

    private void UnregisterInputEventHandlers(int index)
    {
        if (index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        var playerInput = EventManager.InputEvents.PlayerInputEvents[index];
        /* UNREGISTER INPUT HANDLERS HERE
        playerInput.PickUpOrPutDown -= HandlePickUpOrPutDownPerformed;
        playerInput.Interact -= HandleInteractPerformed;
        playerInput.StartUse -= HandleUseStarted;
        playerInput.StopUse -= HandleUseStopped;
        playerInput.Rotate -= HandleRotatePerformed;
        playerInput.Throw -= HandleThrowPerformed;
        playerInput.Dash -= HandleDashPerformed;
        */
    }

    private void RegisterInputEventHandlers(int index)
    {
        if (index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        var playerInput = EventManager.InputEvents.PlayerInputEvents[index];
        /* REGISTER INPUT HANDLERS HERE
        playerInput.PickUpOrPutDown += HandlePickUpOrPutDownPerformed;
        playerInput.Interact += HandleInteractPerformed;
        playerInput.StartUse += HandleUseStarted;
        playerInput.StopUse += HandleUseStopped;
        playerInput.Rotate += HandleRotatePerformed;
        playerInput.Throw += HandleThrowPerformed;
        playerInput.Dash += HandleDashPerformed;
        */
    }
}
