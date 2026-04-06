using PurrNet.Packing;
using System;
using UnityEngine;

public struct RagdollState : IPackedAuto, IEquatable<RagdollState>
{
    public readonly ushort sourceUID;
    public readonly ushort thrownObjectUID;
    public readonly TransformState ragdollTransformState;
    public readonly Vector3 ragdollRigidbodyLinearVelocity;
    public readonly Vector3 ragdollRigidbodyAngularVelocity;

    public RagdollState(BaseCharacter source, Ragdoll ragdoll)
    {
        sourceUID = source?.UID ?? 0;
        thrownObjectUID = ragdoll.ThrownObject?.UID ?? 0;
        ragdollTransformState = new TransformState(ragdoll.transform);
        ragdollRigidbodyLinearVelocity = ragdoll?.Rigidbody?.linearVelocity ?? Vector3.zero;
        ragdollRigidbodyAngularVelocity = ragdoll?.Rigidbody?.angularVelocity ?? Vector3.zero;
    }

    public bool Equals(RagdollState other) => sourceUID == other.sourceUID &&
        thrownObjectUID == other.thrownObjectUID &&
        ragdollTransformState.Equals(other.ragdollTransformState) &&
        ragdollRigidbodyLinearVelocity == other.ragdollRigidbodyLinearVelocity &&
        ragdollRigidbodyAngularVelocity == other.ragdollRigidbodyAngularVelocity;
}
