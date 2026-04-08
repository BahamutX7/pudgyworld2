using PurrNet.Packing;
using System;

[Serializable]
public struct ObjectID : IEquatable<ObjectID>, IPackedAuto
{
    public readonly ushort prefabIndex;
    public readonly ushort uid;
    public readonly TransformState transformState;

    public ObjectID(BaseObject obj)
    {
        prefabIndex = RegistryManager.IdToIndex[obj.Data.PrefabID];
        uid = obj.UID;
        transformState = new TransformState(obj.transform);
    }

    public bool Equals(ObjectID other)
    {
        return prefabIndex == other.prefabIndex &&
            uid == other.uid &&
            transformState.Equals(other.transformState);
    }

    public static bool operator ==(ObjectID left, ObjectID right) => left.Equals(right);
    public static bool operator !=(ObjectID left, ObjectID right) => !left.Equals(right);

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(this, obj)) return true;

        if (ReferenceEquals(obj, null)) return false;

        if (obj is ObjectID) return this == (ObjectID)obj;

        return false;
    }

    public override int GetHashCode() => HashCode.Combine(prefabIndex, uid);

    public override string ToString() => $"{prefabIndex} ({uid})";
}
