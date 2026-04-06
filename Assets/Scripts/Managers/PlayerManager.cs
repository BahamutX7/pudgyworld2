using PurrNet;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : NetworkBehaviour
{
    public static PlayerManager Instance { get; private set; }
    public static IReadOnlyCollection<PlayerID> SeenPlayers => Instance._seenPlayers;
    public static IReadOnlyCollection<PlayerID> CurrentPlayers => Instance._playerList;
    public static IReadOnlyDictionary<PlayerID, Player> PlayerCharacters => Instance._playerCharacters;
    public static int PlayerCount => Instance._playerList.Count;

    [SerializeField] private List<PlayerID> _seenPlayers = new List<PlayerID>();
    [SerializeField] private List<PlayerID> _playerList = new List<PlayerID>();
    [SerializeField] private Dictionary<PlayerID, Player> _playerCharacters = new Dictionary<PlayerID, Player>();

    [ServerRpc]
    public void CheckSpawnedCharacters()
    {
        if (CurrentPlayers.Count == 0) { Debug.LogWarning("(PlayerManager) No players to check."); return; }

        string playerPrefabId = RegistryManager.CommonIDs[CommonID.Player];
        foreach (var player in CurrentPlayers)
        {
            if (_playerCharacters.ContainsKey(player)) continue;

            if (!ObjectManager.TrySpawnObject_Server(new SpawnObjectArgs(playerPrefabId), out BaseObject obj, player)) continue;
            if (obj is not Player newPlayer) continue;

            _playerCharacters[player] = newPlayer;
            Debug.Log($"(PlayerManager) Spawned Character for Player {player} with UID {obj.UID}");
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        EventManager.ServerEvents.OnPlayerJoined += HandlePlayerJoined;
        EventManager.ServerEvents.OnPlayerLeft += HandlePlayerLeft;
        EventManager.ServerEvents.OnPlayerReconnected += HandlePlayerReconnected;
        EventManager.LoadingEvents.LoadingComplete += HandleLoadingComplete;
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (EventManager.Instance != null)
        {
            EventManager.ServerEvents.OnPlayerJoined -= HandlePlayerJoined;
            EventManager.ServerEvents.OnPlayerLeft -= HandlePlayerLeft;
            EventManager.ServerEvents.OnPlayerReconnected -= HandlePlayerReconnected;
            EventManager.LoadingEvents.LoadingComplete -= HandleLoadingComplete;
        }
    }

    private void HandlePlayerJoined(PlayerID player)
    {
        _playerList.Add(player);
        _seenPlayers.Add(player);

        CheckSpawnedCharacters();
    }

    private void HandlePlayerLeft(PlayerID player)
    {
        _playerList.Remove(player);
    }

    private void HandlePlayerReconnected(PlayerID player)
    {
        _playerList.Add(player);
    }

    private void HandleLoadingComplete()
    {
        if (isFullySpawned) CheckSpawnedCharacters();
        else QueueOnSpawned(CheckSpawnedCharacters);
    }
}
