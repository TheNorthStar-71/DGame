using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionReference moveAction;
    public InputActionReference lookAction;
    public InputActionReference jumpAction;
    public InputActionReference sprintAction;
    public InputActionReference interactAction;
    public InputActionReference abilityAction;
    public InputActionReference pauseAction;
    
    [Header("Input Values")]
    public Vector2 moveInput;
    public Vector2 lookInput;
    public bool jumpPressed;
    public bool sprintPressed;
    public bool interactPressed;
    public bool abilityPressed;
    public bool pausePressed;
    
    [Header("Settings")]
    public float mouseSensitivity = 1f;
    public float gamepadSensitivity = 1f;
    
    // Events
    public static event Action<Vector2> OnMove;
    public static event Action<Vector2> OnLook;
    public static event Action OnJump;
    public static event Action OnSprint;
    public static event Action OnInteract;
    public static event Action OnAbility;
    public static event Action OnPause;
    
    private void Awake()
    {
        // Create default input actions if not assigned
        if (moveAction == null)
            moveAction = new InputActionReference();
        if (lookAction == null)
            lookAction = new InputActionReference();
        if (jumpAction == null)
            jumpAction = new InputActionReference();
        if (sprintAction == null)
            sprintAction = new InputActionReference();
        if (interactAction == null)
            interactAction = new InputActionReference();
        if (abilityAction == null)
            abilityAction = new InputActionReference();
        if (pauseAction == null)
            pauseAction = new InputActionReference();
    }
    
    private void OnEnable()
    {
        // Subscribe to input events
        if (moveAction?.action != null)
            moveAction.action.performed += OnMovePerformed;
        if (lookAction?.action != null)
            lookAction.action.performed += OnLookPerformed;
        if (jumpAction?.action != null)
            jumpAction.action.performed += OnJumpPerformed;
        if (sprintAction?.action != null)
            sprintAction.action.performed += OnSprintPerformed;
        if (interactAction?.action != null)
            interactAction.action.performed += OnInteractPerformed;
        if (abilityAction?.action != null)
            abilityAction.action.performed += OnAbilityPerformed;
        if (pauseAction?.action != null)
            pauseAction.action.performed += OnPausePerformed;
            
        // Enable actions
        moveAction?.action?.Enable();
        lookAction?.action?.Enable();
        jumpAction?.action?.Enable();
        sprintAction?.action?.Enable();
        interactAction?.action?.Enable();
        abilityAction?.action?.Enable();
        pauseAction?.action?.Enable();
    }
    
    private void OnDisable()
    {
        // Unsubscribe from input events
        if (moveAction?.action != null)
            moveAction.action.performed -= OnMovePerformed;
        if (lookAction?.action != null)
            lookAction.action.performed -= OnLookPerformed;
        if (jumpAction?.action != null)
            jumpAction.action.performed -= OnJumpPerformed;
        if (sprintAction?.action != null)
            sprintAction.action.performed -= OnSprintPerformed;
        if (interactAction?.action != null)
            interactAction.action.performed -= OnInteractPerformed;
        if (abilityAction?.action != null)
            abilityAction.action.performed -= OnAbilityPerformed;
        if (pauseAction?.action != null)
            pauseAction.action.performed -= OnPausePerformed;
            
        // Disable actions
        moveAction?.action?.Disable();
        lookAction?.action?.Disable();
        jumpAction?.action?.Disable();
        sprintAction?.action?.Disable();
        interactAction?.action?.Disable();
        abilityAction?.action?.Disable();
        pauseAction?.action?.Disable();
    }
    
    private void Update()
    {
        // Update input values
        if (moveAction?.action != null)
            moveInput = moveAction.action.ReadValue<Vector2>();
        if (lookAction?.action != null)
            lookInput = lookAction.action.ReadValue<Vector2>();
        if (jumpAction?.action != null)
            jumpPressed = jumpAction.action.IsPressed();
        if (sprintAction?.action != null)
            sprintPressed = sprintAction.action.IsPressed();
        if (interactAction?.action != null)
            interactPressed = interactAction.action.IsPressed();
        if (abilityAction?.action != null)
            abilityPressed = abilityAction.action.IsPressed();
        if (pauseAction?.action != null)
            pausePressed = pauseAction.action.IsPressed();
    }
    
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        OnMove?.Invoke(moveInput);
    }
    
    private void OnLookPerformed(InputAction.CallbackContext context)
    {
        Vector2 rawLook = context.ReadValue<Vector2>();
        
        // Apply sensitivity based on input device
        if (context.control.device is Mouse)
        {
            lookInput = rawLook * mouseSensitivity;
        }
        else
        {
            lookInput = rawLook * gamepadSensitivity;
        }
        
        OnLook?.Invoke(lookInput);
    }
    
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpPressed = true;
            OnJump?.Invoke();
        }
        else if (context.canceled)
        {
            jumpPressed = false;
        }
    }
    
    private void OnSprintPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            sprintPressed = true;
            OnSprint?.Invoke();
        }
        else if (context.canceled)
        {
            sprintPressed = false;
        }
    }
    
    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactPressed = true;
            OnInteract?.Invoke();
        }
        else if (context.canceled)
        {
            interactPressed = false;
        }
    }
    
    private void OnAbilityPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            abilityPressed = true;
            OnAbility?.Invoke();
        }
        else if (context.canceled)
        {
            abilityPressed = false;
        }
    }
    
    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            pausePressed = true;
            OnPause?.Invoke();
        }
        else if (context.canceled)
        {
            pausePressed = false;
        }
    }
    
    public void SetMouseSensitivity(float sensitivity)
    {
        mouseSensitivity = sensitivity;
    }
    
    public void SetGamepadSensitivity(float sensitivity)
    {
        gamepadSensitivity = sensitivity;
    }
    
    public bool IsGamepadConnected()
    {
        return Gamepad.current != null;
    }
    
    public string GetCurrentControlScheme()
    {
        if (IsGamepadConnected())
            return "Gamepad";
        else
            return "Keyboard&Mouse";
    }
} 