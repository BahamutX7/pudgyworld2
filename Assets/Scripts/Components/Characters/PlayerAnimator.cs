using BlueMuffinGames.Extensions;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnimator : MonoBehaviour
{
    public const string THROW_TRIGGER = "throw";

    private const string IDLE_TRIGGER = "idle";
    private const string WALK_TRIGGER = "walk";
    private const string SLIDE_TRIGGER = "slide";
    private const string JUMP_TRIGGER = "jump";

    [SerializeField] private Animator _animator;
    [SerializeField] private float _movingThreshold = 1f;
    
    private PlayerMovement _playerMovement;

    private bool _jumpedAndInAir = false;
    private string _lastTrigger = string.Empty;
    
    private string _overrideTrigger = string.Empty;
    private Coroutine _currentOverrideTimer;

    public void SetOverrideTrigger(string trigger, float duration)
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

    private void Awake()
    {
        _playerMovement = GetComponent<PlayerMovement>();

        _playerMovement.Jumped += HandleJumped;
        _playerMovement.Landed += HandleLanded;
    }

    private void OnDestroy()
    {
        if (_playerMovement == null) return;

        _playerMovement.Jumped -= HandleJumped;
        _playerMovement.Landed -= HandleLanded;
    }

    private void FixedUpdate()
    {
        PlayGroundedAnimation();
    }

    private void SetAnimationTrigger(string trigger)
    {
        if (_animator == null) return;
        if (_lastTrigger == trigger) return;

        if (string.IsNullOrEmpty(_overrideTrigger)) _animator.SetTrigger(trigger);
        _lastTrigger = trigger;
    }

    private void PlayGroundedAnimation()
    {
        if (_animator == null) return;
        if (_jumpedAndInAir) return;
        if (!_playerMovement.verifiedState.HasValue) return;

        var state = _playerMovement.verifiedState.Value;
        if (!state.isGrounded) return;


        if (state.currentHorizontalVelocity.magnitude < _movingThreshold)
        {
            // idle
            SetAnimationTrigger(IDLE_TRIGGER);
        }
        else 
        {
            if (state.isSliding)
            {
                // sliding
                SetAnimationTrigger(SLIDE_TRIGGER);
            }
            else
            {
                // walking
                SetAnimationTrigger(WALK_TRIGGER);
            }
        }
    }

    private void HandleLanded()
    {
        _jumpedAndInAir = false;
        PlayGroundedAnimation();
    }

    private void HandleJumped()
    {
        _jumpedAndInAir = true;
        SetAnimationTrigger(JUMP_TRIGGER);
    }
}
