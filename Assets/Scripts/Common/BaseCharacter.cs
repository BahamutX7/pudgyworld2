using BlueMuffinGames.Utility;
using PurrNet;
using UnityEngine;

[RequireComponent(typeof(ObservableTransform), typeof(ColliderEvents))]
public abstract class BaseCharacter : BaseObject
{
    [SerializeField] private CharacterData _characterData;
    [SerializeField] private Transform _handTransform;
    public override ObjectData Data => _characterData;
    public CharacterData CharacterData => _characterData;

    public ObservableTransform ObservableTransform { get; private set; }
    public ColliderEvents ColliderEvents { get; private set; }
    
    public bool OwnerIsLocalPlayer => NetworkManager.main != null &&
        Owner.HasValue &&
        NetworkManager.main.localPlayer == Owner;

    protected override void Awake()
    {
        ObservableTransform = GetComponent<ObservableTransform>();
        ColliderEvents = GetComponent<ColliderEvents>();
    }

    private void OnDestroy()
    {
        
    }
}
