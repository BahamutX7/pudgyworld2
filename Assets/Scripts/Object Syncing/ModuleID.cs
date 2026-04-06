using PurrNet.Packing;
using System;
using UnityEngine;

[Serializable]
public struct ModuleID : IPackedAuto, IEquatable<ModuleID>
{
    public readonly ushort ownerUID;
    public readonly byte localModuleID;

    public ModuleID(ushort ownerUID, byte localModuleID)
    {
        this.ownerUID = ownerUID;
        this.localModuleID = localModuleID;
    }

    public bool Equals(ModuleID other)
    {
        return ownerUID == other.ownerUID && localModuleID == other.localModuleID;
    }

    public override string ToString() => $"{ownerUID}.{localModuleID}";
}
