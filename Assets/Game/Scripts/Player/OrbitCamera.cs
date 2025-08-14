using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 2, -5);
    
    [Header("Orbit Settings")]
    public float orbitSpeed = 2f;
    public float minDistance = 2f;
    public float maxDistance = 10f;
    public float currentDistance = 5f;
    
    [Header("Pitch Settings")]
    public float pitchSpeed = 2f;
    public float minPitch = -30f;
    public float maxPitch = 60f;
    public float currentPitch = 20f;
    
    [Header("Smoothness")]
    public float positionSmoothTime = 0.1f;
    public float rotationSmoothTime = 0.1f;
    
    [Header("Collision")]
    public LayerMask collisionMask = 1;
    public float collisionRadius = 0.2f;
    public float collisionOffset = 0.1f;
    
    [Header("Input")]
    public bool invertY = false;
    public float mouseSensitivity = 1f;
    public float gamepadSensitivity = 1f;
    
    // Private variables
    private Vector3 currentVelocity;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float currentYaw = 0f;
    
    // Input
    private Vector2 lookInput;
    private bool inputReceived = false;
    
    private void Start()
    {
        // Subscribe to input events
        InputManager.OnLook += OnLookInput;
        
        // Set initial rotation
        if (target != null)
        {
            currentYaw = transform.eulerAngles.y;
            transform.position = CalculateCameraPosition();
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from input events
        InputManager.OnLook -= OnLookInput;
    }
    
    private void LateUpdate()
    {
        if (target == null)
            return;
            
        HandleInput();
        UpdateCameraPosition();
    }
    
    private void HandleInput()
    {
        if (lookInput.magnitude > 0.1f)
        {
            inputReceived = true;
            
            // Apply sensitivity based on input device
            float sensitivity = InputManager.Instance != null && InputManager.Instance.IsGamepadConnected() 
                ? gamepadSensitivity : mouseSensitivity;
            
            // Update yaw (horizontal rotation)
            currentYaw += lookInput.x * orbitSpeed * sensitivity * Time.deltaTime;
            
            // Update pitch (vertical rotation)
            float pitchDelta = lookInput.y * pitchSpeed * sensitivity * Time.deltaTime;
            if (invertY)
                pitchDelta = -pitchDelta;
                
            currentPitch = Mathf.Clamp(currentPitch - pitchDelta, minPitch, maxPitch);
        }
    }
    
    private void UpdateCameraPosition()
    {
        // Calculate target position and rotation
        targetPosition = CalculateCameraPosition();
        targetRotation = CalculateCameraRotation();
        
        // Apply collision detection
        targetPosition = HandleCollision(targetPosition);
        
        // Smooth movement
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, positionSmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1f - Mathf.Exp(-rotationSmoothTime * Time.deltaTime * 10f));
    }
    
    private Vector3 CalculateCameraPosition()
    {
        // Calculate rotation
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        
        // Calculate position based on offset and distance
        Vector3 direction = rotation * Vector3.back;
        Vector3 position = target.position + offset + direction * currentDistance;
        
        return position;
    }
    
    private Quaternion CalculateCameraRotation()
    {
        Vector3 direction = (target.position + offset - transform.position).normalized;
        return Quaternion.LookRotation(direction);
    }
    
    private Vector3 HandleCollision(Vector3 desiredPosition)
    {
        Vector3 direction = (desiredPosition - target.position).normalized;
        float distance = Vector3.Distance(target.position, desiredPosition);
        
        // Cast ray from target to camera position
        RaycastHit hit;
        if (Physics.SphereCast(target.position, collisionRadius, direction, out hit, distance, collisionMask))
        {
            // Move camera closer to avoid collision
            float newDistance = hit.distance - collisionOffset;
            newDistance = Mathf.Max(newDistance, minDistance);
            
            Vector3 newPosition = target.position + direction * newDistance;
            return newPosition;
        }
        
        return desiredPosition;
    }
    
    private void OnLookInput(Vector2 input)
    {
        lookInput = input;
    }
    
    // Public methods
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    
    public void SetDistance(float distance)
    {
        currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
    }
    
    public void SetPitch(float pitch)
    {
        currentPitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }
    
    public void SetYaw(float yaw)
    {
        currentYaw = yaw;
    }
    
    public void ResetCamera()
    {
        if (target != null)
        {
            currentYaw = target.eulerAngles.y;
            currentPitch = 20f;
            currentDistance = 5f;
        }
    }
    
    public void SetSensitivity(float mouseSens, float gamepadSens)
    {
        mouseSensitivity = mouseSens;
        gamepadSensitivity = gamepadSens;
    }
    
    public Vector3 GetCameraDirection()
    {
        return transform.forward;
    }
    
    public Vector3 GetCameraRight()
    {
        return transform.right;
    }
    
    // Gizmos for debugging
    private void OnDrawGizmosSelected()
    {
        if (target == null)
            return;
            
        // Draw camera target
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(target.position + offset, 0.1f);
        
        // Draw camera position
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
        
        // Draw line to target
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(target.position + offset, transform.position);
        
        // Draw collision sphere
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(target.position, collisionRadius);
    }
} 