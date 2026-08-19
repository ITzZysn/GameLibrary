using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputCollector : MonoBehaviour
{
    public static InputCollector Instance;

    public Action<Vector2> ActionReceivedInput; 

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

    private bool isProcessingInput;

    private InputAction keyboardAction;

    private Vector2 swipeDelta;
    private Vector2 keyDelta;

    private void Awake()
    {
        this.OnDisable();

        InputSystem_Actions inputActions = new InputSystem_Actions();

        this.touchPressAction = inputActions.Controls.TouchPress;
        this.touchPositionAction = inputActions.Controls.TouchPosition;
        this.keyboardAction = inputActions.Controls.KeyboardControl;

        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
    }

    private void OnEnable()
    {
        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
    }

    private void OnDisable()
    {
        this.touchPressAction?.Disable();
        this.touchPositionAction?.Disable();
        this.keyboardAction?.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.DetectSwipe();
        this.DetectKeyStrokes();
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

        Vector2 delta = currentPosition - this.swipeStartPosition;

        if (delta.magnitude < this.minSwipeDistance)
            return;

        this.swipeProcessed = true;

        this.ActionReceivedInput.Invoke(delta);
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

            this.ActionReceivedInput.Invoke(this.keyDelta);
            this.nextKeyboardInputTime = Time.time + this.keyboardInitialDelay;

            return;
        }

        if (Time.time < this.nextKeyboardInputTime)
            return;

        this.nextKeyboardInputTime = Time.time + this.keyboardRepeatDelay;

        this.ActionReceivedInput.Invoke(this.keyDelta);
    }   
}
