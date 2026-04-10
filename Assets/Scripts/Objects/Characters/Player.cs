using System;
using UnityEngine;

public class Player : BaseCharacter
{
    [SerializeField] private Transform _cameraReferencePoint;
    
    public Transform CameraReferencePoint => _cameraReferencePoint;
    public PlayerMovement Movement { get; private set; }
    public PlayerCamera PlayerCamera { get; private set; }

    public override void Initialize()
    {
        base.Initialize();

        Movement = GetComponent<PlayerMovement>();

        RegisterEventHandlers();

        if (OwnerIsLocalPlayer) EventManager.ClientEvents.OnLocalPlayerSpawned(this);

        Debug.Log($"(Player) Initialized {this}");
    }

    public override void Release()
    {
        base.Release();

        UnregisterEventHandlers();
    }

    public void AssignCamera(PlayerCamera playerCamera)
    {
        PlayerCamera = playerCamera;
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
