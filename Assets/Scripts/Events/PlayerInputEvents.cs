using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputEvents : MonoBehaviour
{
    public event Action<Vector2> Move = delegate { };
    public event Action<bool> SlidePressed = delegate { };
    public event Action<bool> JumpPressed = delegate { };

    public void OnMove(InputAction.CallbackContext context)
    {
        Move?.Invoke(context.ReadValue<Vector2>());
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

}
