using BlueMuffinGames.Utility;
using PurrNet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelLoader : NetworkBehaviour
{
    [SerializeField] private List<GameObject> _steps = new();
    [SerializeField] private bool _logSteps = false;
    [SerializeField] private bool _logProgress = false;

    public ProgressTracker ProgressTracker = new();
    private List<Step> _registeredSteps = new();
    private List<ProgressTracker> _subproccesses = new();

    private int _currentStepIndex = 0;

    protected override void OnEarlySpawn()
    {
        base.OnEarlySpawn();
        ProgressTracker.ProgressChanged += HandleProgressChanged;

        foreach (var gameObject in _steps)
        {
            if (!gameObject.TryGetComponent(out ILoadStep loadStep)) return;

            var subprocessTracker = new ProgressTracker();
            _registeredSteps.Add(new Step(loadStep, subprocessTracker));
            
            loadStep.Initialize(isServer, subprocessTracker);
            _subproccesses.Add(subprocessTracker);
        }

        ProgressTracker.TrackSubprocesses(_subproccesses);
        ProgressTracker.Completed += HandleCompleted;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        ProgressTracker.ProgressChanged -= HandleProgressChanged;
    }

    protected override void OnSpawned()
    {
        RunCurrentStep();
    }

    private async void RunCurrentStep()
    {
        if (_currentStepIndex < 0 || _currentStepIndex >= _registeredSteps.Count) return;
        var currentStep = _registeredSteps[_currentStepIndex];

        currentStep.progressTracker.Completed += HandleStepCompleted;
        if (_logProgress) currentStep.progressTracker.ProgressChanged += progress => Debug.Log($"(LevelLoader) Step {_currentStepIndex}: {progress.ToString("N2")}");

        if (_logSteps) Debug.Log($"(LevelLoader) Starting Step {_currentStepIndex}: {currentStep.loadStep.LoadingHint}");
        await currentStep.loadStep.RunAsync(isServer, currentStep.progressTracker);
    }

    private void HandleStepCompleted()
    {
        if (_logSteps) Debug.Log($"(LevelLoader) Finished Step {_currentStepIndex}.");

        _currentStepIndex++;
        RunCurrentStep();
    }

    private void HandleProgressChanged(float progress)
    {
        if (EventManager.Instance == null) return;
        EventManager.LoadingEvents.OnProgressChanged(progress);
    }

    private void HandleCompleted()
    {
        if (EventManager.Instance == null) return;

        EventManager.LoadingEvents.OnLoadingComplete();
        Debug.Log("(LevelLoader) Loading complete!");
    }

    private class Step
    {
        public readonly ILoadStep loadStep;
        public readonly ProgressTracker progressTracker;

        public Step(ILoadStep loadStep, ProgressTracker progressTracker)
        {
            this.loadStep = loadStep;
            this.progressTracker = progressTracker;
        }
    }
}
