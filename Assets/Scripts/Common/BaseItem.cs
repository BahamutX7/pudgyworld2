using UnityEngine;

public class BaseItem : BaseObject
{
    [SerializeField] private ItemData _itemData;
    public override ObjectData Data => _itemData;
    public ItemData ItemData => _itemData;

    
}
