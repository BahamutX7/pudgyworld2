using PurrNet.Packing;
using System;

[Serializable]
public struct ActionResult : IPackedAuto
{
    public readonly ResultMode result;
    public readonly object context;

    public ActionResult(ResultMode result, object context)
    {
        this.result = result;
        this.context = context;
    }

    public bool Equals<TResult>(ActionResult other)
        where TResult : IEquatable<TResult>
    {
        return result == other.result && 
            SameContext(context);

        bool SameContext(object context) => context is TResult casted &&
            other.context is TResult otherCasted &&
            casted.Equals(otherCasted);
    }

    public override string ToString() => $"Result: {result.ToString()} | Context: {context}";

    public enum ResultMode : byte
    {
        Fail = 0,
        Retry = 1,
        Success = 2,
    }
}