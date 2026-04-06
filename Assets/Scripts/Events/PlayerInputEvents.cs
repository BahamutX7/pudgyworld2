using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputEvents : MonoBehaviour
{
    public event Action<Vector2> Move = delegate { };
    public event Action SlidePressed = delegate { };
    public event Action SlideReleased = delegate { };
    public event Action Jump = delegate { };

    public void OnMove(InputAction.CallbackContext context)
    {
        Move?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSlide(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                SlidePressed?.Invoke();
                break;
            case InputActionPhase.Canceled:
                SlideReleased?.Invoke();
                break;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                Jump?.Invoke();
                break;
        }
    }

}
