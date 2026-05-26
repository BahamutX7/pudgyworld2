using PurrNet.Packing;
using System;
using UnityEngine;

public struct ThrowContext : IPackedAuto, IEquatable<ThrowContext>
{
    public readonly Vector3 startPosition;
    public readonly Vector3 initialVelocity;

    public ThrowContext(Vector3 startPosition, Vector3 initialVelocity)
    {
        this.startPosition = startPosition;
        this.initialVelocity = initialVelocity;
    }

    public bool Equals(ThrowContext other) => startPosition == other.startPosition && initialVelocity == other.initialVelocity;

    public override string ToString() => $"StartPosition: {startPosition} | InitialVelocity: {initialVelocity}";
}
