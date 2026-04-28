using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputEvents : MonoBehaviour
{
    public event Action<Vector2> Move = delegate { };
    public event Action<Vector2> Look = delegate { };
    public event Action<bool> SlidePressed = delegate { };
    public event Action<bool> JumpPressed = delegate { };
    public event Action<bool> RotateCameraPressed = delegate { };
    public event Action<bool> ThrowSnowballPressed = delegate { };
    public event Action Interact = delegate { };
    public event Action Return = delegate { };

    public void OnMove(InputAction.CallbackContext context)
    {
        Move?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        Look?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSlide(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                SlidePressed?.Invoke(true);
                break;
            case InputActionPhase.Canceled:
                SlidePressed?.Invoke(false);
                break;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                JumpPressed?.Invoke(true);
                break;
            case InputActionPhase.Canceled:
                JumpPressed?.Invoke(false);
                break;
        }
    }

    public void OnRotateCamera(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                RotateCameraPressed?.Invoke(true);
                break;
            case InputActionPhase.Canceled:
                RotateCameraPressed?.Invoke(false);
                break;
        }
    }

    public void OnThrowSnowball(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                ThrowSnowballPressed?.Invoke(true);
                break;
            case InputActionPhase.Canceled:
                ThrowSnowballPressed?.Invoke(false);
                break;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Canceled:
                Interact?.Invoke();
                break;
        }
    }

    public void OnReturn(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Canceled:
                Return?.Invoke();
                break;
        }
    }
}
