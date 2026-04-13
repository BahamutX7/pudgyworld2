using PurrNet.Prediction;
using System;
using UnityEngine;

public class Player : BaseObject
{
    [SerializeField] private Transform _handTransform;
    [SerializeField] private Transform _cameraReferencePoint;
    
    public Transform CameraReferencePoint => _cameraReferencePoint;
    public PlayerMovement Movement { get; private set; }
    public PlayerCamera PlayerCamera { get; private set; }

    public override void Initialize()
    {
        base.Initialize();

        Movement = GetComponent<PlayerMovement>();

        if (this.OwnerIsLocalPlayer()) EventManager.ClientEvents.OnLocalPlayerSpawned(this);

        Debug.Log($"(Player) Initialized {this}");
    }

    public void AssignCamera(PlayerCamera playerCamera)
    {
        PlayerCamera = playerCamera;
    }

}
