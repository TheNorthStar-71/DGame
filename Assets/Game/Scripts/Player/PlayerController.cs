using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundMask = 1;
    
    [Header("Camera")]
    public Transform cameraTarget;
    public OrbitCamera orbitCamera;
    
    [Header("Interaction")]
    public float interactionRange = 3f;
    public LayerMask interactableMask = 1;
    public Transform interactionPoint;
    
    [Header("Audio")]
    public AudioSource footstepAudio;
    public AudioClip[] footstepSounds;
    public float footstepInterval = 0.5f;
    
    // Private variables
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;
    private float lastFootstepTime;
    
    // Interaction
    private IInteractable currentInteractable;
    private Collider[] interactableColliders = new Collider[10];
    
    // Input
    private Vector2 moveInput;
    private bool jumpPressed;
    private bool sprintPressed;
    private bool interactPressed;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        controller = GetComponent<CharacterController>();
        
        // Create camera target if not assigned
        if (cameraTarget == null)
        {
            GameObject target = new GameObject("CameraTarget");
            target.transform.SetParent(transform);
            target.transform.localPosition = Vector3.up * 1.6f;
            cameraTarget = target.transform;
        }
        
        // Create interaction point if not assigned
        if (interactionPoint == null)
        {
            GameObject point = new GameObject("InteractionPoint");
            point.transform.SetParent(transform);
            point.transform.localPosition = Vector3.forward * 0.5f + Vector3.up * 1f;
            interactionPoint = point.transform;
        }
    }
    
    private void Start()
    {
        // Subscribe to input events
        InputManager.OnMove += OnMoveInput;
        InputManager.OnJump += OnJumpInput;
        InputManager.OnSprint += OnSprintInput;
        InputManager.OnInteract += OnInteractInput;
        
        // Set initial speed
        currentSpeed = walkSpeed;
        
        // Load saved position if available
        if (GameManager.Instance != null && GameManager.Instance.saveSystem != null)
        {
            SaveData saveData = GameManager.Instance.saveSystem.LoadGame();
            if (saveData != null && saveData.playerPosition != null)
            {
                transform.position = saveData.playerPosition.ToVector3();
            }
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from input events
        InputManager.OnMove -= OnMoveInput;
        InputManager.OnJump -= OnJumpInput;
        InputManager.OnSprint -= OnSprintInput;
        InputManager.OnInteract -= OnInteractInput;
    }
    
    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
            return;
            
        HandleMovement();
        HandleInteraction();
        HandleFootsteps();
    }
    
    private void HandleMovement()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(transform.position, groundCheckDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Calculate movement direction
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        
        // Apply movement
        controller.Move(move * currentSpeed * Time.deltaTime);
        
        // Handle jumping
        if (jumpPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            EventBus.PlaySFX?.Invoke("jump");
        }
        
        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        
        // Update camera target position
        if (cameraTarget != null)
        {
            cameraTarget.position = transform.position + Vector3.up * 1.6f;
        }
    }
    
    private void HandleInteraction()
    {
        // Clear previous interactable
        if (currentInteractable != null)
        {
            EventBus.InteractableExited?.Invoke(currentInteractable);
            currentInteractable = null;
        }
        
        // Find interactables in range
        int hitCount = Physics.OverlapSphereNonAlloc(interactionPoint.position, interactionRange, interactableColliders, interactableMask);
        
        float closestDistance = float.MaxValue;
        IInteractable closestInteractable = null;
        
        for (int i = 0; i < hitCount; i++)
        {
            IInteractable interactable = interactableColliders[i].GetComponent<IInteractable>();
            if (interactable != null)
            {
                float distance = Vector3.Distance(interactionPoint.position, interactableColliders[i].transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }
        
        // Set current interactable
        if (closestInteractable != null)
        {
            currentInteractable = closestInteractable;
            EventBus.InteractableEntered?.Invoke(currentInteractable);
            EventBus.ShowPrompt?.Invoke(currentInteractable.Prompt);
        }
        else
        {
            EventBus.HidePrompt?.Invoke();
        }
        
        // Handle interaction input
        if (interactPressed && currentInteractable != null)
        {
            currentInteractable.Interact(gameObject);
            EventBus.Interacted?.Invoke(currentInteractable);
        }
    }
    
    private void HandleFootsteps()
    {
        if (footstepAudio == null || footstepSounds == null || footstepSounds.Length == 0)
            return;
            
        if (isGrounded && moveInput.magnitude > 0.1f)
        {
            if (Time.time - lastFootstepTime > footstepInterval)
            {
                AudioClip footstep = footstepSounds[Random.Range(0, footstepSounds.Length)];
                footstepAudio.PlayOneShot(footstep);
                lastFootstepTime = Time.time;
            }
        }
    }
    
    // Input handlers
    private void OnMoveInput(Vector2 input)
    {
        moveInput = input;
    }
    
    private void OnJumpInput()
    {
        jumpPressed = true;
        StartCoroutine(ResetJumpInput());
    }
    
    private void OnSprintInput()
    {
        sprintPressed = !sprintPressed;
        currentSpeed = sprintPressed ? sprintSpeed : walkSpeed;
    }
    
    private void OnInteractInput()
    {
        interactPressed = true;
        StartCoroutine(ResetInteractInput());
    }
    
    private IEnumerator ResetJumpInput()
    {
        yield return new WaitForEndOfFrame();
        jumpPressed = false;
    }
    
    private IEnumerator ResetInteractInput()
    {
        yield return new WaitForEndOfFrame();
        interactPressed = false;
    }
    
    // Public methods
    public void SetPosition(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    
    public bool IsGrounded()
    {
        return isGrounded;
    }
    
    public void SetSpeed(float speed)
    {
        currentSpeed = speed;
    }
    
    public void ResetSpeed()
    {
        currentSpeed = sprintPressed ? sprintSpeed : walkSpeed;
    }
    
    // Gizmos for debugging
    private void OnDrawGizmosSelected()
    {
        // Ground check sphere
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, groundCheckDistance);
        
        // Interaction range
        if (interactionPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(interactionPoint.position, interactionRange);
        }
    }
} 