using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerAbilityBase : MonoBehaviour
{
    [Header("Ability Settings")]
    public string abilityId;
    public string displayName;
    public string description;
    public float cooldown = 2f;
    public float manaCost = 0f;
    public bool requiresTarget = false;
    
    [Header("Visual Effects")]
    public GameObject vfxPrefab;
    public AudioClip abilitySound;
    public ParticleSystem chargeEffect;
    public ParticleSystem useEffect;
    
    [Header("UI")]
    public Sprite abilityIcon;
    public Color abilityColor = Color.white;
    
    // Protected variables
    protected float lastUseTime = -999f;
    protected bool isCharging = false;
    protected bool isUsing = false;
    protected PlayerController playerController;
    protected AudioSource audioSource;
    
    // Properties
    public bool CanUse => Time.time >= lastUseTime + cooldown && !isUsing;
    public float CooldownRemaining => Mathf.Max(0, (lastUseTime + cooldown) - Time.time);
    public float CooldownProgress => 1f - (CooldownRemaining / cooldown);
    
    protected virtual void Awake()
    {
        playerController = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    protected virtual void Start()
    {
        // Subscribe to input events
        InputManager.OnAbility += OnAbilityInput;
    }
    
    protected virtual void OnDestroy()
    {
        // Unsubscribe from input events
        InputManager.OnAbility -= OnAbilityInput;
    }
    
    protected virtual void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
            return;
            
        UpdateAbility();
    }
    
    // Input handler
    private void OnAbilityInput()
    {
        if (CanUse)
        {
            TryUse();
        }
    }
    
    // Public methods
    public virtual void TryUse()
    {
        if (!CanUse)
            return;
            
        if (requiresTarget && !HasValidTarget())
            return;
            
        if (manaCost > 0 && !HasEnoughMana())
            return;
            
        Use();
        lastUseTime = Time.time;
        
        // Notify ability used
        EventBus.AbilityUsed?.Invoke(abilityId);
    }
    
    public virtual void Unlock()
    {
        // Notify ability unlocked
        EventBus.AbilityUnlocked?.Invoke(this);
        
        // Play unlock effect
        if (chargeEffect != null)
            chargeEffect.Play();
            
        if (audioSource != null && abilitySound != null)
            audioSource.PlayOneShot(abilitySound);
    }
    
    public virtual void Lock()
    {
        // Stop any ongoing effects
        if (chargeEffect != null)
            chargeEffect.Stop();
            
        if (useEffect != null)
            useEffect.Stop();
    }
    
    // Abstract methods for derived classes
    protected abstract void Use();
    protected virtual void UpdateAbility() { }
    
    // Virtual methods that can be overridden
    protected virtual bool HasValidTarget()
    {
        return true;
    }
    
    protected virtual bool HasEnoughMana()
    {
        return true; // Override in derived classes if mana system is implemented
    }
    
    protected virtual void OnAbilityStart()
    {
        isUsing = true;
        
        // Play start effects
        if (useEffect != null)
            useEffect.Play();
            
        if (audioSource != null && abilitySound != null)
            audioSource.PlayOneShot(abilitySound);
    }
    
    protected virtual void OnAbilityEnd()
    {
        isUsing = false;
        
        // Stop effects
        if (useEffect != null)
            useEffect.Stop();
    }
    
    protected virtual void SpawnVFX(Vector3 position, Quaternion rotation)
    {
        if (vfxPrefab != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, position, rotation);
            Destroy(vfx, 5f); // Clean up after 5 seconds
        }
    }
    
    protected virtual void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    // Utility methods
    protected virtual Vector3 GetPlayerForward()
    {
        if (playerController != null)
        {
            return playerController.transform.forward;
        }
        return transform.forward;
    }
    
    protected virtual Vector3 GetPlayerPosition()
    {
        if (playerController != null)
        {
            return playerController.transform.position;
        }
        return transform.position;
    }
    
    protected virtual bool IsPlayerGrounded()
    {
        if (playerController != null)
        {
            return playerController.IsGrounded();
        }
        return true;
    }
    
    // Gizmos for debugging
    protected virtual void OnDrawGizmosSelected()
    {
        // Draw ability range if applicable
        Gizmos.color = abilityColor;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
} 