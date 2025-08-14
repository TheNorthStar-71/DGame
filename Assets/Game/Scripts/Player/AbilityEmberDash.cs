using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityEmberDash : PlayerAbilityBase
{
    [Header("Dash Settings")]
    public float dashDistance = 6f;
    public float dashTime = 0.15f;
    public float dashSpeed = 20f;
    public AnimationCurve dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Ignition Settings")]
    public float ignitionRadius = 2f;
    public LayerMask ignitionMask = 1;
    public float ignitionForce = 5f;
    
    [Header("Effects")]
    public GameObject dashTrailPrefab;
    public GameObject ignitionVFXPrefab;
    public AudioClip dashSound;
    public AudioClip ignitionSound;
    public ParticleSystem dashParticles;
    
    // Private variables
    private bool isDashing = false;
    private Vector3 dashStartPosition;
    private Vector3 dashEndPosition;
    private float dashStartTime;
    private CharacterController characterController;
    private List<GameObject> ignitedObjects = new List<GameObject>();
    
    protected override void Awake()
    {
        base.Awake();
        
        // Set ability properties
        abilityId = "ember_dash";
        displayName = "Flame Dash";
        description = "Dash forward with fiery speed, igniting braziers and clearing brambles.";
        cooldown = 2f;
        abilityColor = new Color(1f, 0.5f, 0f, 1f); // Orange
        
        characterController = GetComponent<CharacterController>();
    }
    
    protected override void Use()
    {
        if (isDashing)
            return;
            
        StartCoroutine(DashCoroutine());
    }
    
    private IEnumerator DashCoroutine()
    {
        OnAbilityStart();
        isDashing = true;
        
        // Store start position and calculate end position
        dashStartPosition = GetPlayerPosition();
        dashEndPosition = dashStartPosition + GetPlayerForward() * dashDistance;
        
        // Disable character controller temporarily
        if (characterController != null)
            characterController.enabled = false;
            
        // Start dash timer
        dashStartTime = Time.time;
        
        // Spawn dash trail
        if (dashTrailPrefab != null)
        {
            GameObject trail = Instantiate(dashTrailPrefab, transform.position, transform.rotation);
            trail.transform.SetParent(transform);
            Destroy(trail, dashTime);
        }
        
        // Play dash particles
        if (dashParticles != null)
            dashParticles.Play();
            
        // Play dash sound
        PlaySound(dashSound);
        
        // Dash movement
        while (Time.time - dashStartTime < dashTime)
        {
            float progress = (Time.time - dashStartTime) / dashTime;
            float curveValue = dashCurve.Evaluate(progress);
            
            Vector3 newPosition = Vector3.Lerp(dashStartPosition, dashEndPosition, curveValue);
            transform.position = newPosition;
            
            // Check for ignition during dash
            CheckForIgnition();
            
            yield return null;
        }
        
        // Ensure we reach the end position
        transform.position = dashEndPosition;
        
        // Re-enable character controller
        if (characterController != null)
            characterController.enabled = true;
            
        // Final ignition check
        CheckForIgnition();
        
        // Stop dash particles
        if (dashParticles != null)
            dashParticles.Stop();
            
        isDashing = false;
        OnAbilityEnd();
    }
    
    private void CheckForIgnition()
    {
        Vector3 checkPosition = GetPlayerPosition();
        Collider[] colliders = Physics.OverlapSphere(checkPosition, ignitionRadius, ignitionMask);
        
        foreach (Collider collider in colliders)
        {
            GameObject obj = collider.gameObject;
            
            // Check if we haven't already ignited this object
            if (!ignitedObjects.Contains(obj))
            {
                // Try to ignite the object
                IIgnitable ignitable = obj.GetComponent<IIgnitable>();
                if (ignitable != null)
                {
                    ignitable.Ignite();
                    ignitedObjects.Add(obj);
                    
                    // Spawn ignition VFX
                    if (ignitionVFXPrefab != null)
                    {
                        GameObject vfx = Instantiate(ignitionVFXPrefab, obj.transform.position, Quaternion.identity);
                        Destroy(vfx, 3f);
                    }
                    
                    // Play ignition sound
                    PlaySound(ignitionSound);
                    
                    // Apply force if the object has a rigidbody
                    Rigidbody rb = obj.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        Vector3 forceDirection = (obj.transform.position - checkPosition).normalized;
                        rb.AddForce(forceDirection * ignitionForce, ForceMode.Impulse);
                    }
                    
                    // Notify world events
                    EventBus.BrazierLit?.Invoke(obj.name);
                    EventBus.BrambleBurned?.Invoke(obj.name);
                }
            }
        }
    }
    
    protected override void UpdateAbility()
    {
        // Clear ignited objects list periodically
        if (Time.time - lastUseTime > cooldown)
        {
            ignitedObjects.Clear();
        }
    }
    
    // Override to prevent movement during dash
    public override void TryUse()
    {
        if (isDashing)
            return;
            
        base.TryUse();
    }
    
    // Public methods
    public void SetDashDistance(float distance)
    {
        dashDistance = distance;
    }
    
    public void SetIgnitionRadius(float radius)
    {
        ignitionRadius = radius;
    }
    
    // Gizmos for debugging
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Draw dash path
        Gizmos.color = Color.red;
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * dashDistance;
        Gizmos.DrawLine(start, end);
        
        // Draw ignition radius
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, ignitionRadius);
        
        // Draw dash end position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(end, 0.5f);
    }
}

// Interface for objects that can be ignited
public interface IIgnitable
{
    void Ignite();
    bool IsIgnited { get; }
} 