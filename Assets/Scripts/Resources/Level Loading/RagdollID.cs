using PurrNet.Packing;
using System;
using UnityEngine;

[Serializable]
public struct RagdollID : IPackedAuto
{
    public readonly ushort uid;
    public readonly ObjectState objectState;

    public RagdollID(ushort uid, ObjectState objectState)
    {
        this.uid = uid;
        this.objectState = objectState;
    }
}
