using System.Collections.Generic;
using UnityEngine;

public class InputEvents : MonoBehaviour
{
    [SerializeField] private List<PlayerInputEvents> playerInputEvents = new List<PlayerInputEvents>();

    public IReadOnlyList<PlayerInputEvents> PlayerInputEvents => playerInputEvents;
}
