using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brazier : Interactable, IIgnitable
{
    [Header("Brazier Settings")]
    public string brazierId;
    public bool isLit = false;
    public bool canBeExtinguished = false;
    public float lightIntensity = 2f;
    public float lightRange = 5f;
    public Color lightColor = new Color(1f, 0.5f, 0f, 1f); // Orange
    
    [Header("Visual Effects")]
    public GameObject unlitMesh;
    public GameObject litMesh;
    public ParticleSystem fireParticles;
    public Light brazierLight;
    public Material unlitMaterial;
    public Material litMaterial;
    
    [Header("Audio")]
    public AudioClip igniteSound;
    public AudioClip extinguishSound;
    public AudioClip ambientFireSound;
    
    [Header("Puzzle Integration")]
    public bool isPuzzleElement = false;
    public string puzzleId = "";
    public int puzzleValue = 1;
    
    // Private variables
    private Renderer meshRenderer;
    private AudioSource audioSource;
    private bool isInitialized = false;
    
    // Properties
    public bool IsIgnited => isLit;
    
    protected override void Awake()
    {
        base.Awake();
        
        // Set interaction prompt
        promptText = isLit ? "Extinguish Brazier" : "Light Brazier";
        
        // Get components
        meshRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // Generate ID if not set
        if (string.IsNullOrEmpty(brazierId))
        {
            brazierId = $"brazier_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
    
    protected override void Start()
    {
        base.Start();
        
        // Initialize brazier state
        SetBrazierState(isLit);
        isInitialized = true;
    }
    
    protected override void OnInteract(GameObject interactor)
    {
        if (isLit && canBeExtinguished)
        {
            Extinguish();
        }
        else if (!isLit)
        {
            Ignite();
        }
    }
    
    public void Ignite()
    {
        if (isLit)
            return;
            
        isLit = true;
        SetBrazierState(true);
        
        // Play ignite sound
        if (audioSource != null && igniteSound != null)
        {
            audioSource.PlayOneShot(igniteSound);
        }
        
        // Start ambient fire sound
        if (audioSource != null && ambientFireSound != null)
        {
            audioSource.clip = ambientFireSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        
        // Notify world events
        EventBus.BrazierLit?.Invoke(brazierId);
        
        // Update interaction prompt
        promptText = canBeExtinguished ? "Extinguish Brazier" : "Brazier (Lit)";
        
        Debug.Log($"Brazier {brazierId} ignited");
    }
    
    public void Extinguish()
    {
        if (!isLit || !canBeExtinguished)
            return;
            
        isLit = false;
        SetBrazierState(false);
        
        // Play extinguish sound
        if (audioSource != null && extinguishSound != null)
        {
            audioSource.PlayOneShot(extinguishSound);
        }
        
        // Stop ambient fire sound
        if (audioSource != null && audioSource.clip == ambientFireSound)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
        
        // Update interaction prompt
        promptText = "Light Brazier";
        
        Debug.Log($"Brazier {brazierId} extinguished");
    }
    
    private void SetBrazierState(bool lit)
    {
        // Update meshes
        if (unlitMesh != null)
            unlitMesh.SetActive(!lit);
        if (litMesh != null)
            litMesh.SetActive(lit);
            
        // Update material
        if (meshRenderer != null)
        {
            meshRenderer.material = lit ? litMaterial : unlitMaterial;
        }
        
        // Update light
        if (brazierLight != null)
        {
            brazierLight.enabled = lit;
            if (lit)
            {
                brazierLight.intensity = lightIntensity;
                brazierLight.range = lightRange;
                brazierLight.color = lightColor;
            }
        }
        
        // Update particles
        if (fireParticles != null)
        {
            if (lit)
                fireParticles.Play();
            else
                fireParticles.Stop();
        }
        
        // Update highlight color
        if (lit)
        {
            SetHighlightColor(Color.orange);
        }
        else
        {
            SetHighlightColor(highlightColor);
        }
    }
    
    public void SetPuzzleElement(bool isPuzzle, string puzzleId, int value)
    {
        isPuzzleElement = isPuzzle;
        this.puzzleId = puzzleId;
        puzzleValue = value;
    }
    
    public void ForceIgnite()
    {
        Ignite();
    }
    
    public void ForceExtinguish()
    {
        Extinguish();
    }
    
    public void SetCanBeExtinguished(bool canExtinguish)
    {
        canBeExtinguished = canExtinguish;
        promptText = isLit ? (canBeExtinguished ? "Extinguish Brazier" : "Brazier (Lit)") : "Light Brazier";
    }
    
    public void SetLightProperties(float intensity, float range, Color color)
    {
        lightIntensity = intensity;
        lightRange = range;
        lightColor = color;
        
        if (brazierLight != null && isLit)
        {
            brazierLight.intensity = intensity;
            brazierLight.range = range;
            brazierLight.color = color;
        }
    }
    
    // Save/Load support
    public void SetStateFromSave(bool savedIsLit)
    {
        if (isInitialized)
        {
            isLit = savedIsLit;
            SetBrazierState(savedIsLit);
        }
    }
    
    // Gizmos for debugging
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Draw light range when lit
        if (isLit)
        {
            Gizmos.color = lightColor;
            Gizmos.DrawWireSphere(transform.position, lightRange);
        }
        
        // Draw puzzle connection if applicable
        if (isPuzzleElement)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
        }
    }
} 