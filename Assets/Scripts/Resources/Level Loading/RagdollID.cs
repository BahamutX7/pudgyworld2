using PurrNet.Packing;
using System;
using UnityEngine;

[Serializable]
public struct RagdollID : IPackedAuto
{
    public readonly ushort uid;

    public RagdollID(ushort uid)
    {
        this.uid = uid;
    }
}
