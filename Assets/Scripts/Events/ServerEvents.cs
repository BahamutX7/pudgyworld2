using PurrNet;
using System;
using UnityEngine;

public class ServerEvents : MonoBehaviour
{
    public event Action<PlayerID> OnPlayerJoined = delegate { };
    public event Action<PlayerID> OnPlayerLeft = delegate { };
    public event Action<PlayerID> OnPlayerReconnected = delegate { };

    public void PlayerJoined(PlayerID playerID) => OnPlayerJoined?.Invoke(playerID);
    public void PlayerLeft(PlayerID playerID) => OnPlayerLeft?.Invoke(playerID);
    public void PlayerReconnected(PlayerID playerID) => OnPlayerReconnected?.Invoke(playerID);
}
