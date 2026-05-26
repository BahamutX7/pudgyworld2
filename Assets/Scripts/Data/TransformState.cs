using System;
using UnityEngine;

public struct TransformState : IEquatable<TransformState>
{
    public readonly Vector3 position;
    public readonly Vector3 eulerAngles;
    public readonly Vector3 scale;

    public TransformState(Transform transform, bool local = false)
    {
        position = !local ? transform.position : transform.localPosition;
        eulerAngles = !local ? transform.eulerAngles : transform.localEulerAngles;
        scale = transform.localScale;
    }

    public bool Equals(TransformState other)
    {
        return position.Equals(other.position) &&
            eulerAngles.Equals(other.eulerAngles) &&
            scale.Equals(other.scale);
    }
}
