using System;
using UnityEngine;

public class Player : BaseCharacter
{
    [SerializeField] private Transform _cameraReferencePoint;

    [Header("Runtime")]
    [SerializeField] private int _playerInputIndex = 0;

    public Transform CameraReferencePoint => _cameraReferencePoint;
    public PlayerMovementSyncer MovementSyncer { get; private set; }

    public override void Initialize()
    {
        base.Initialize();

        MovementSyncer = GetComponent<PlayerMovementSyncer>();

        RegisterEventHandlers();

        if (OwnerIsLocalPlayer) EventManager.ClientEvents.OnLocalPlayerSpawned(this);
    }

    public override void Release()
    {
        base.Release();

        UnregisterEventHandlers();
    }

    private void UnregisterInputEventHandlers()
    {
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

    private void RegisterInputEventHandlers()
    {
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
