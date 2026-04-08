using UnityEngine;

public class BaseMisc : BaseObject
{
    [SerializeField] private MiscData _miscData;
    public override ObjectData Data => _miscData;
    public MiscData MiscData => _miscData;
}
