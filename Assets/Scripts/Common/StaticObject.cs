using UnityEngine;

[RequireComponent(typeof(ObjectNetworkID))]
public class StaticObject : BaseObject
{
    [SerializeField] private StaticData _staticData;
    public override ObjectData Data => _staticData;
    public StaticData StaticData => _staticData;
}
