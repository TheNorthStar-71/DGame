using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : Interactable
{
    [Header("Portal Settings")]
    public string targetSceneName = "";
    public string targetPortalId = "";
    public Vector3 targetPosition = Vector3.zero;
    public bool useTargetPosition = false;
    public bool isActive = true;
    public bool requiresRealm = false;
    public string requiredRealm = "";
    
    [Header("Visual Effects")]
    public GameObject portalMesh;
    public Material activeMaterial;
    public Material inactiveMaterial;
    public ParticleSystem portalParticles;
    public Light portalLight;
    public Color portalColor = Color.blue;
    
    [Header("Audio")]
    public AudioClip portalActivateSound;
    public AudioClip portalTravelSound;
    public AudioClip portalDeniedSound;
    
    [Header("Transition Effects")]
    public float transitionTime = 1f;
    public bool useFadeEffect = true;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    // Private variables
    private Renderer portalRenderer;
    private AudioSource audioSource;
    private bool isTransitioning = false;
    
    protected override void Awake()
    {
        base.Awake();
        
        // Set interaction prompt
        UpdatePrompt();
        
        // Get components
        portalRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // Set up portal visuals
        SetupPortalVisuals();
    }
    
    protected override void Start()
    {
        base.Start();
        
        // Check if portal should be active
        CheckPortalRequirements();
    }
    
    protected override void OnInteract(GameObject interactor)
    {
        if (!isActive || isTransitioning)
            return;
            
        if (!CheckPortalRequirements())
        {
            // Play denied sound
            if (audioSource != null && portalDeniedSound != null)
            {
                audioSource.PlayOneShot(portalDeniedSound);
            }
            return;
        }
        
        StartCoroutine(ActivatePortal(interactor));
    }
    
    private IEnumerator ActivatePortal(GameObject interactor)
    {
        isTransitioning = true;
        
        // Play activate sound
        if (audioSource != null && portalActivateSound != null)
        {
            audioSource.PlayOneShot(portalActivateSound);
        }
        
        // Start portal effects
        if (portalParticles != null)
            portalParticles.Play();
            
        // Notify portal activation
        EventBus.PortalActivated?.Invoke(targetSceneName);
        
        // Wait a moment for effects
        yield return new WaitForSeconds(0.5f);
        
        // Play travel sound
        if (audioSource != null && portalTravelSound != null)
        {
            audioSource.PlayOneShot(portalTravelSound);
        }
        
        // Handle scene transition
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            // Load target scene
            if (GameManager.Instance?.sceneLoader != null)
            {
                GameManager.Instance.sceneLoader.LoadSceneAsync(targetSceneName);
            }
        }
        else if (useTargetPosition)
        {
            // Teleport to target position
            if (interactor != null)
            {
                PlayerController player = interactor.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.SetPosition(targetPosition);
                }
                else
                {
                    interactor.transform.position = targetPosition;
                }
            }
        }
        
        // Wait for transition to complete
        yield return new WaitForSeconds(transitionTime);
        
        isTransitioning = false;
    }
    
    private bool CheckPortalRequirements()
    {
        if (!isActive)
            return false;
            
        if (requiresRealm && !string.IsNullOrEmpty(requiredRealm))
        {
            string currentRealm = GameManager.Instance?.chosenRealm ?? "None";
            if (currentRealm != requiredRealm)
            {
                return false;
            }
        }
        
        return true;
    }
    
    private void SetupPortalVisuals()
    {
        // Set material based on active state
        if (portalRenderer != null)
        {
            portalRenderer.material = isActive ? activeMaterial : inactiveMaterial;
        }
        
        // Set light properties
        if (portalLight != null)
        {
            portalLight.enabled = isActive;
            portalLight.color = portalColor;
        }
        
        // Set particle properties
        if (portalParticles != null)
        {
            var main = portalParticles.main;
            main.startColor = portalColor;
        }
    }
    
    private void UpdatePrompt()
    {
        if (!isActive)
        {
            promptText = "Portal (Inactive)";
        }
        else if (requiresRealm && !string.IsNullOrEmpty(requiredRealm))
        {
            promptText = $"Portal to {targetSceneName} (Requires {requiredRealm})";
        }
        else if (!string.IsNullOrEmpty(targetSceneName))
        {
            promptText = $"Enter {targetSceneName}";
        }
        else if (useTargetPosition)
        {
            promptText = "Teleport";
        }
        else
        {
            promptText = "Portal";
        }
    }
    
    // Public methods
    public void SetActive(bool active)
    {
        isActive = active;
        SetupPortalVisuals();
        UpdatePrompt();
    }
    
    public void SetTargetScene(string sceneName)
    {
        targetSceneName = sceneName;
        UpdatePrompt();
    }
    
    public void SetTargetPosition(Vector3 position)
    {
        targetPosition = position;
        useTargetPosition = true;
        UpdatePrompt();
    }
    
    public void SetRequiredRealm(string realm)
    {
        requiredRealm = realm;
        requiresRealm = !string.IsNullOrEmpty(realm);
        UpdatePrompt();
    }
    
    public void SetPortalColor(Color color)
    {
        portalColor = color;
        SetupPortalVisuals();
    }
    
    public void SetTransitionTime(float time)
    {
        transitionTime = time;
    }
    
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
    
    public string GetTargetScene()
    {
        return targetSceneName;
    }
    
    public Vector3 GetTargetPosition()
    {
        return targetPosition;
    }
    
    // Event handlers
    private void OnRealmChosen(string realm)
    {
        CheckPortalRequirements();
        UpdatePrompt();
    }
    
    // Gizmos for debugging
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Draw portal connection
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            Gizmos.color = portalColor;
            Gizmos.DrawWireSphere(transform.position, 1f);
            
            // Draw arrow to indicate direction
            Vector3 direction = transform.forward;
            Gizmos.DrawRay(transform.position, direction * 2f);
            
            // Draw target position if specified
            if (useTargetPosition)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(targetPosition, 0.5f);
                Gizmos.DrawLine(transform.position, targetPosition);
            }
        }
        
        // Draw realm requirement
        if (requiresRealm)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 1.2f);
        }
    }
} 