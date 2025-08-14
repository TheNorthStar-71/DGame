using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour, IInteractable
{
    [Header("Interaction Settings")]
    public string promptText = "Interact";
    public float interactionRange = 3f;
    public LayerMask interactorMask = 1;
    public bool requiresLineOfSight = true;
    public bool oneTimeUse = false;
    
    [Header("Visual Feedback")]
    public bool showHighlight = true;
    public Material highlightMaterial;
    public Color highlightColor = Color.yellow;
    public float highlightIntensity = 1f;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip interactSound;
    public AudioClip enterSound;
    public AudioClip exitSound;
    
    // Protected variables
    protected bool hasBeenUsed = false;
    protected bool isHighlighted = false;
    protected Material originalMaterial;
    protected Renderer objectRenderer;
    protected List<GameObject> currentInteractors = new List<GameObject>();
    
    // Properties
    public virtual string Prompt => promptText;
    
    protected virtual void Awake()
    {
        // Get renderer for highlighting
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null && highlightMaterial != null)
        {
            originalMaterial = objectRenderer.material;
        }
        
        // Get audio source
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    
    protected virtual void Start()
    {
        // Subscribe to events
        EventBus.InteractableEntered += OnInteractableEntered;
        EventBus.InteractableExited += OnInteractableExited;
    }
    
    protected virtual void OnDestroy()
    {
        // Unsubscribe from events
        EventBus.InteractableEntered -= OnInteractableEntered;
        EventBus.InteractableExited -= OnInteractableExited;
    }
    
    public virtual bool CanInteract(GameObject interactor)
    {
        // Check if already used (for one-time use objects)
        if (oneTimeUse && hasBeenUsed)
            return false;
            
        // Check if interactor is in the correct layer
        if (((1 << interactor.layer) & interactorMask) == 0)
            return false;
            
        // Check line of sight if required
        if (requiresLineOfSight)
        {
            Vector3 direction = (interactor.transform.position - transform.position).normalized;
            float distance = Vector3.Distance(interactor.transform.position, transform.position);
            
            RaycastHit hit;
            if (Physics.Raycast(transform.position, direction, out hit, distance, LayerMask.GetMask("Default")))
            {
                if (hit.collider.gameObject != interactor)
                    return false;
            }
        }
        
        return true;
    }
    
    public virtual void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor))
            return;
            
        // Mark as used if one-time use
        if (oneTimeUse)
            hasBeenUsed = true;
            
        // Play interaction sound
        if (audioSource != null && interactSound != null)
        {
            audioSource.PlayOneShot(interactSound);
        }
        
        // Call derived class implementation
        OnInteract(interactor);
    }
    
    public virtual void OnInteractEnter(GameObject interactor)
    {
        if (!currentInteractors.Contains(interactor))
        {
            currentInteractors.Add(interactor);
            
            // Play enter sound
            if (audioSource != null && enterSound != null)
            {
                audioSource.PlayOneShot(enterSound);
            }
            
            // Show highlight
            if (showHighlight && !isHighlighted)
            {
                ShowHighlight();
            }
            
            // Call derived class implementation
            OnEnter(interactor);
        }
    }
    
    public virtual void OnInteractExit(GameObject interactor)
    {
        if (currentInteractors.Contains(interactor))
        {
            currentInteractors.Remove(interactor);
            
            // Play exit sound
            if (audioSource != null && exitSound != null)
            {
                audioSource.PlayOneShot(exitSound);
            }
            
            // Hide highlight if no interactors
            if (showHighlight && currentInteractors.Count == 0)
            {
                HideHighlight();
            }
            
            // Call derived class implementation
            OnExit(interactor);
        }
    }
    
    // Event handlers
    private void OnInteractableEntered(IInteractable interactable)
    {
        if (interactable == this)
        {
            OnInteractEnter(PlayerController.Instance.gameObject);
        }
    }
    
    private void OnInteractableExited(IInteractable interactable)
    {
        if (interactable == this)
        {
            OnInteractExit(PlayerController.Instance.gameObject);
        }
    }
    
    // Highlight methods
    protected virtual void ShowHighlight()
    {
        if (objectRenderer != null && highlightMaterial != null)
        {
            isHighlighted = true;
            objectRenderer.material = highlightMaterial;
            highlightMaterial.SetColor("_EmissionColor", highlightColor * highlightIntensity);
        }
    }
    
    protected virtual void HideHighlight()
    {
        if (objectRenderer != null && originalMaterial != null)
        {
            isHighlighted = false;
            objectRenderer.material = originalMaterial;
        }
    }
    
    // Abstract methods for derived classes
    protected abstract void OnInteract(GameObject interactor);
    protected virtual void OnEnter(GameObject interactor) { }
    protected virtual void OnExit(GameObject interactor) { }
    
    // Public methods
    public virtual void ResetInteractable()
    {
        hasBeenUsed = false;
        currentInteractors.Clear();
        HideHighlight();
    }
    
    public virtual void SetPrompt(string newPrompt)
    {
        promptText = newPrompt;
    }
    
    public virtual void SetHighlightColor(Color color)
    {
        highlightColor = color;
        if (isHighlighted && highlightMaterial != null)
        {
            highlightMaterial.SetColor("_EmissionColor", highlightColor * highlightIntensity);
        }
    }
    
    // Gizmos for debugging
    protected virtual void OnDrawGizmosSelected()
    {
        // Draw interaction range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        // Draw line of sight if required
        if (requiresLineOfSight)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, transform.forward * interactionRange);
        }
    }
} 