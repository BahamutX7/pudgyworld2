using PurrNet;
using PurrNet.Transports;
using UnityEngine;

[RequireComponent (typeof(NetworkManager))]
public class NetworkEventInvoker : MonoBehaviour
{
    private NetworkManager _networkManager;

    private void Awake()
    {
        _networkManager = GetComponent<NetworkManager>();

        _networkManager.onPlayerJoined += HandlePlayerJoined;
        _networkManager.onPlayerLeft += HandlePlayerLeft;
        _networkManager.onClientConnectionState += HandleClientConnectionState;
    }

    private void OnDestroy()
    {
        if (_networkManager == null) return;

        _networkManager.onPlayerJoined -= HandlePlayerJoined;
        _networkManager.onPlayerLeft -= HandlePlayerLeft;
    }

    private void HandlePlayerJoined(PlayerID player, bool isReconnect, bool asServer)
    {
        if (!asServer) return;

        if (!isReconnect) EventManager.ServerEvents.PlayerJoined(player);
        else EventManager.ServerEvents.PlayerReconnected(player);
    }

    private void HandlePlayerLeft(PlayerID player, bool asServer)
    {
        if (!asServer) return;

        EventManager.ServerEvents.PlayerLeft(player);
    }

    private void HandleClientConnectionState(ConnectionState state)
    {
        switch (state)
        {
            case ConnectionState.Connecting:
                if (EventManager.Instance != null) EventManager.ClientEvents.OnConnecting();
                break;
            case ConnectionState.Connected:
                if (EventManager.Instance != null) EventManager.ClientEvents.OnConnected();
                break;
            case ConnectionState.Disconnected:
                if (EventManager.Instance != null) EventManager.ClientEvents.OnDisconnected();
                break;
            case ConnectionState.Disconnecting:
                if (EventManager.Instance != null) EventManager.ClientEvents.OnDisconnecting();
                break;
            default:
                break;
        }
    }
}
