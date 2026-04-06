using BlueMuffinGames.Utility;
using PurrNet;
using UnityEngine;

[RequireComponent(typeof(ObservableTransform), typeof(CharacterNetworkID))]
[RequireComponent(typeof(MovementStateMachine), typeof(ColliderEvents))]
public abstract class BaseCharacter : BaseObject
{
    [SerializeField] private CharacterData _characterData;
    [SerializeField] private Transform _handTransform;
    public override ObjectData Data => _characterData;
    public CharacterData CharacterData => _characterData;

    public PlayerID? Owner => CharacterNetworkID.owner;


    public MovementStateMachine MovementStateMachine { get; private set; }
    public ObservableTransform ObservableTransform { get; private set; }
    public ColliderEvents ColliderEvents { get; private set; }
    
    public Ragdoll DesignatedRagdoll => _designatedRagdoll;

    public bool OwnerIsLocalPlayer => CharacterNetworkID.OwnerIsLocalPlayer;
    public CharacterNetworkID CharacterNetworkID { get; private set; }

    private SyncData<ushort> _designatedRagdollUIDSyncer;
    private Ragdoll _designatedRagdoll;

    public override void Initialize()
    {
        base.Initialize();
        
        _designatedRagdollUIDSyncer = new SyncData<ushort>(this, 0, HandleDesignatedRagdollUIDChanged);
        if (CharacterNetworkID.isServer) RagdollManager.RequestRagdoll(this);
    }

    public void GiveOwnership(PlayerID newOwner) => CharacterNetworkID.GiveOwnership(newOwner);

    protected override void Awake()
    {
        MovementStateMachine = GetComponent<MovementStateMachine>();
        ObservableTransform = GetComponent<ObservableTransform>();
        CharacterNetworkID = GetComponent<CharacterNetworkID>();
        ColliderEvents = GetComponent<ColliderEvents>();
    }

    private void OnDestroy()
    {
        
    }

    #region Ragdoll Management
    public bool TryGetDesignatedRagdoll(out Ragdoll ragdoll)
    {
        ragdoll = _designatedRagdoll;
        return ragdoll != null;
    }
    public void DesignateNewRagdoll(Ragdoll ragdoll)
    {
        _designatedRagdoll = ragdoll;
        _designatedRagdollUIDSyncer.Value = ragdoll.UID;
        Debug.Log($"Designated ragdoll {ragdoll.UID} to Character {UID}");
    }
    private void HandleDesignatedRagdollUIDChanged(ushort newUID)
    {
        if (!ObjectManager.TryGetObject(
            newUID, 
            out BaseObject obj, 
            silentFailure: true, 
            awaitObjectRegisterOnFailure: () => { HandleDesignatedRagdollUIDChanged(newUID); })) 
        {
            return;
        }
        if (obj is Ragdoll ragdoll)
        {
            _designatedRagdoll = ragdoll;

            _designatedRagdoll.transform.SetParent(_handTransform ?? transform);
            _designatedRagdoll.transform.localPosition = Vector3.zero;
            _designatedRagdoll.transform.localRotation = Quaternion.identity;
            Debug.Log($"Parented Ragdoll {ragdoll.UID} to Player {UID}");
        }
        else _designatedRagdoll = null;
    }
    #endregion
}
