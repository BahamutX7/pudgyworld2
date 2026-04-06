using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/Object Data/Item Data")]
public class ItemData : ObjectData
{
    [Header("Item Data")]
    [SerializeField] private ushort _maxStack = 1;
    [SerializeField] private float _stackSpacing = 0.25f;

    public ushort MaxStack => _maxStack;
    public float StackSpacing => Mathf.Abs(_stackSpacing);
}
