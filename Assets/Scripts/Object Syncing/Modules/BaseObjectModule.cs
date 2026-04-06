using PurrNet.Packing;
using System;

public abstract class BaseObjectModule : IPackedAuto, IEquatable<BaseObjectModule>
{
    public event Action<ModuleID, BaseObjectModule> Changed = delegate { };
    public abstract bool Equals(BaseObjectModule other);
    public abstract override string ToString();
    public void SetDirty() => Changed?.Invoke(id, this);

    public readonly ModuleID id;

    public BaseObjectModule(ushort ownerUID, byte localModuleId)
    {
        id = new ModuleID(ownerUID, localModuleId);
    }
}
