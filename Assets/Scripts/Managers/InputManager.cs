using PurrNet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InputManager : NetworkBehaviour
{
    public static InputManager Instance;

    private Dictionary<Player, int> playerInputDictionary = new();

    public void RegisterPlayer(Player player)
    {
        if (player.OwnerIsLocalPlayer)
        {
            ResetCenter(player);
        }
        else
        {
            int newIndex = playerInputDictionary.Count;
            player.PlayerInputIndex = newIndex;
            playerInputDictionary[player] = newIndex;
        }

        Debug.Log($"Added Player {player.Owner}");
    }

    public void ResetCenter(Player centerPlayer)
    {
        playerInputDictionary.Clear();

        centerPlayer.PlayerInputIndex = 0;
        playerInputDictionary[centerPlayer] = 0;

        Debug.Log($"(InputManager) Recentered player: {centerPlayer.name} ({centerPlayer.UID})");

        foreach (var player in ObjectManager.CharacterList.Where(c => c is Player))
        {
            if (player != centerPlayer) RegisterPlayer(player as Player);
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

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
