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
    
    public bool OwnerIsLocalPlayer => CharacterNetworkID.OwnerIsLocalPlayer;
    public CharacterNetworkID CharacterNetworkID { get; private set; }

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
}
