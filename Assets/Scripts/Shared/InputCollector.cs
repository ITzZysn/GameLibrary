using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputCollector : MonoBehaviour
{
    public static InputCollector Instance = new InputCollector();

    public Action<Vector2> ActionReceivedInputDelta2;

    public Action ActionReceivedInputPress;

    [Header("Phone Input System")]
    private InputAction touchPressAction;
    private InputAction touchPositionAction;

    private Vector2 swipeStartPosition;
    private bool isSwiping;
    private bool swipeProcessed;

    private float minSwipeDistance = 50f;

    [Header("Keyboard Input System")]
    private float keyboardInitialDelay = 0.2f;
    private float keyboardRepeatDelay = 0.1f;

    private float keyboardHoldTime = 0f;
    private float nextKeyboardInputTime = 0f;

    private InputAction keyboardAction;

    private Vector2 swipeDelta;
    private Vector2 keyDelta;

    private InputAction PressAction;
    private InputSystem_Actions inputActions;

    private void Awake()
    {
        this.OnDisable();

        this.inputActions = new InputSystem_Actions();

        this.touchPressAction = inputActions.Controls.TouchPress;
        this.touchPositionAction = inputActions.Controls.TouchPosition;
        this.keyboardAction = inputActions.Controls.KeyboardControl;
        this.PressAction = inputActions.Controls.Flap;

        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
        this.PressAction?.Enable();
    }

    private void OnEnable()
    {
        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
        this.PressAction?.Enable();

        this.PressAction.performed += DetectPress;
    }

    private void OnDisable()
    {
        this.touchPressAction?.Disable();
        this.touchPositionAction?.Disable();
        this.keyboardAction?.Disable();
        this.PressAction?.Disable();

        this.inputActions?.Dispose();
    }

    private void Update()
    {
        this.DetectSwipe();
        this.DetectKeyStrokes();
    }

    private void DetectPress(InputAction.CallbackContext context)
    {
        InputCollector.Instance.ActionReceivedInputPress?.Invoke();
    }

    private void DetectSwipe()
    {
        bool pressed = this.touchPressAction.IsPressed();
        Vector2 currentPosition = this.touchPositionAction.ReadValue<Vector2>();

        if (!pressed)
        {
            this.isSwiping = false;
            this.swipeProcessed = false;
            return;
        }

        if (!this.isSwiping)
        {
            this.isSwiping = true;
            this.swipeProcessed = false;
            this.swipeStartPosition = currentPosition;
            return;
        }

        if (this.swipeProcessed)
            return;

        this.swipeDelta = currentPosition - this.swipeStartPosition;

        if (this.swipeDelta.magnitude < this.minSwipeDistance)
            return;

        this.swipeProcessed = true;

        InputCollector.Instance.ActionReceivedInputDelta2?.Invoke(this.swipeDelta);
    }

    private void DetectKeyStrokes()
    {
        this.keyDelta = this.keyboardAction.ReadValue<Vector2>();

        if (this.keyDelta == Vector2.zero)
        {
            this.keyboardHoldTime = 0f;
            return;
        }

        if (this.keyboardHoldTime == 0f)
        {
            this.keyboardHoldTime = Time.time;

            InputCollector.Instance.ActionReceivedInputDelta2?.Invoke(this.keyDelta);
            this.nextKeyboardInputTime = Time.time + this.keyboardInitialDelay;

            return;
        }

        if (Time.time < this.nextKeyboardInputTime)
            return;

        this.nextKeyboardInputTime = Time.time + this.keyboardRepeatDelay;

        InputCollector.Instance.ActionReceivedInputDelta2?.Invoke(this.keyDelta);
    }   
}
