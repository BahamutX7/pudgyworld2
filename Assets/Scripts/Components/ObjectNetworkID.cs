using PurrNet;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectNetworkID : NetworkBehaviour
{
    public ushort UID
    {
        get => _uid.value;
        set
        {
            if (!isServer) return;
            _uid.value = value;
        }
    }

    public bool IsReady => isFullySpawned;

    private SyncVar<ushort> _uid = new(0);
    private List<Action> _pendingActions = new List<Action>();

    public void AwaitSync(Action onSync)
    {
        _pendingActions.Add(onSync);
    }

    protected override void OnEarlySpawn()
    {
        _uid.onChanged += (uid) => HandleIDChanged();
    }

    protected virtual void HandleIDChanged()
    {
        if (UID == 0) return;

        foreach (var action in _pendingActions)
        {
            action?.Invoke();
        }
        _pendingActions.Clear();
    }

    [ContextMenu("Print UID")]
    public void PrintUID()
    {
        Debug.Log($"UID: {UID}");
    }

    
}
