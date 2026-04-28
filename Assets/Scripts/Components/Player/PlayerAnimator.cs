using BlueMuffinGames.Extensions;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private Player _player;

    private string _lastTrigger = string.Empty;
    
    private string _overrideTrigger = string.Empty;
    private Coroutine _currentOverrideTimer;

    private void Awake()
    {
        _player = GetComponent<Player>();

        _player.AnimationTriggerRequested += HandleAnimationTriggerRequested;
        _player.OverrideAnimationTriggerRequested += HandleOverrideAnimationTriggerRequested;
    }

    private void OnDestroy()
    {
        if (_player == null) return;

        _player.AnimationTriggerRequested -= HandleAnimationTriggerRequested;
        _player.OverrideAnimationTriggerRequested -= HandleOverrideAnimationTriggerRequested;
    }

    private void HandleAnimationTriggerRequested(string trigger)
    {
        if (_animator == null) return;
        if (_lastTrigger == trigger) return;

        if (string.IsNullOrEmpty(_overrideTrigger)) _animator.SetTrigger(trigger);
        _lastTrigger = trigger;
    }

    private void HandleOverrideAnimationTriggerRequested(string trigger, float duration)
    {
        _overrideTrigger = trigger;
        _animator.SetTrigger(trigger);

        if (_currentOverrideTimer != null) StopCoroutine(_currentOverrideTimer);
        _currentOverrideTimer = this.StartTimer(duration, onTimeout: () =>
        {
            _overrideTrigger = string.Empty;

            // restore last trigger
            if (!string.IsNullOrEmpty(_lastTrigger)) _animator.SetTrigger(_lastTrigger);
        });
    }
    
}
