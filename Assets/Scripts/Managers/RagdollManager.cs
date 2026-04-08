using BlueMuffinGames.Utility;
using PurrNet;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class RagdollManager : StaticObject
{
    public const string RAGDOLL_PREFAB_ID_PARAM = "ragdoll_prefab_id";

    public static RagdollManager Instance { get; private set; }
    public IReadOnlyList<Ragdoll> ActiveRagdolls => _activeRagdolls;

    private List<Ragdoll> _activeRagdolls = new List<Ragdoll>();

    

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
