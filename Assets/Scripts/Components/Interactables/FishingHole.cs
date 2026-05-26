using PurrNet.Prediction;
using System.Collections.Generic;
using UnityEngine;

public class FishingHole : InteractableObject<FishingHole.State>
{
    [SerializeField] private List<FishingStepDefinition> _stepDefinitions = new();

    [Header("Visuals")]
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _outOfRangeColor = Color.white;
    [SerializeField] private Color _withinRangeColor = Color.white;

    public override void Interact(Player player)
    {
        if (player == null) return;

        player.OnStartedFishing(GenerateSequence());
    }

    protected override void OnLocalPlayerEnteredRange(Player player)
    {
        SetColor(_withinRangeColor);
    }

    protected override void OnLocalPlayerExitedRange(Player player)
    {
        SetColor(_outOfRangeColor);
    }

    protected override void LateAwake()
    {
        currentState.random = PredictedRandom.Create((uint)Random.Range(uint.MinValue, uint.MaxValue));
    }

    private void SetColor(Color color)
    {
        if (_renderer == null) return;

        _renderer.material.color = color;
    }

    private FishingStep[] GenerateSequence()
    {
        FishingStep[] sequence = new FishingStep[_stepDefinitions.Count];

        for (int i = 0; i < sequence.Length; i++)
        {
            sequence[i] = _stepDefinitions[i].CreateStep(ref currentState.random);
        }

        return sequence;
    }

    public struct State : IPredictedData<State>
    {
        public PredictedRandom random;

        public void Dispose() { }
    }
}
