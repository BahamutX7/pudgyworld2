using PurrNet;
using PurrNet.Prediction;
using System;
using UnityEngine;

public abstract class BaseObject : BaseObject<BaseObject.Input, BaseObject.State>
{
    protected override void Simulate(Input input, ref State state, float delta)
    {
        
    }

    public struct Input : IPredictedData
    {
        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }
}
