using System;
using UnityEngine;

public class ClientEvents : MonoBehaviour
{
    public event Action Connected = delegate { };
    public event Action Connecting = delegate { };
    public event Action Disconnected = delegate { };
    public event Action Disconnecting = delegate { };
    public event Action<Player> LocalPlayerSpawned = delegate { };

    public void OnConnected() => Connected?.Invoke();
    public void OnConnecting() => Connecting?.Invoke();
    public void OnDisconnected() => Disconnected?.Invoke();
    public void OnDisconnecting() => Disconnecting?.Invoke();
    public void OnLocalPlayerSpawned(Player player) => LocalPlayerSpawned?.Invoke(player);
}
