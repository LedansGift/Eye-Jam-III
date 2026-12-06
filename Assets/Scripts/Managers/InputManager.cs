using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, Controls.IPlayerActions
{
    private static bool disableInputs = false;

    public static InputManager Instance { get; private set; }
    private Controls controls;

    public Vector2 MousePosition { get; private set; }

    public event Action OnAdvanceAction;
    public event Action OnMouseReleaseAction;

    public event Action OnPauseAction;
    public event Action OnSkipStartAction;
    public event Action OnSkipEndAction;

    private void Awake()
    {
        if (Instance != null)
        {
            //Debug.LogError("There's more than one InputManager! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;

        controls = new Controls();
        controls.Player.SetCallbacks(this);
        controls.Player.Enable();

        disableInputs = false;
    }

    private void OnEnable()
    {
        PauseManager.OnPauseGame += ToggleDisableInputs;
    }

    private void OnDisable()
    {
        PauseManager.OnPauseGame -= ToggleDisableInputs;
    }

    public void OnMousePosition(InputAction.CallbackContext context)
    {
        if (disableInputs)
        {
            MousePosition = Vector2.zero;
            return;
        }

        MousePosition = context.ReadValue<Vector2>();
    }

    public void OnAdvance(InputAction.CallbackContext context)
    {
        if (disableInputs)
        {
            return;
        }

        if (context.performed)
        {
            OnAdvanceAction?.Invoke();
        }
        else if (context.canceled)
        {
            OnMouseReleaseAction?.Invoke();
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnPauseAction?.Invoke();
        }
    }

    public void OnSkip(InputAction.CallbackContext context)
    {
        if (disableInputs)
        {
            return;
        }

        if (context.performed)
        {
            OnSkipStartAction?.Invoke();
        }
        else if (context.canceled)
        {
            OnSkipEndAction?.Invoke();
        }
    }

    private void ToggleDisableInputs(object sender, bool toggle)
    {
        disableInputs = toggle;
    }
}
