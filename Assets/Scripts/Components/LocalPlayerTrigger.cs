using BlueMuffinGames.Utility;
using PurrNet;
using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalPlayerTrigger : ColliderEvents
{
    public event Action<Player> LocalPlayerEntered = delegate { };
    public event Action<Player> LocalPlayerExited = delegate { };

    private HashSet<Collider> _handledEnteredColliders = new();
    private HashSet<Collider> _handledExitedColliders = new();

    private void Start()
    {
        TriggerEnter += HandleTriggerEnter;
        TriggerExit += HandleTriggerExit;
    }

    private void OnDestroy()
    {
        TriggerEnter -= HandleTriggerEnter;
        TriggerExit -= HandleTriggerExit;
    }

    private void FixedUpdate()
    {
        _handledEnteredColliders.Clear();
        _handledExitedColliders.Clear();
    }

    private void HandleTriggerEnter(Collider obj)
    {
        if (_handledEnteredColliders.Contains(obj)) return;
        _handledEnteredColliders.Add(obj);

        if (!obj.TryGetComponent(out Player player) || !PlayerShouldBeConsidered(player)) return;
        LocalPlayerEntered?.Invoke(player);
    }

    private void HandleTriggerExit(Collider obj)
    {
        if (_handledExitedColliders.Contains(obj)) return;
        _handledExitedColliders.Add(obj);

        if (!obj.TryGetComponent(out Player player) || !PlayerShouldBeConsidered(player)) return;
        LocalPlayerExited?.Invoke(player);
    }

    private bool PlayerShouldBeConsidered(Player player) => NetworkManager.main.isServer || player.OwnerIsLocalPlayer();
}
