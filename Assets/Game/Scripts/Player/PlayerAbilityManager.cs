using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilityManager : MonoBehaviour
{
    public static PlayerAbilityManager Instance { get; private set; }
    
    [Header("Ability Components")]
    public AbilityEmberDash emberDash;
    
    [Header("Ability Settings")]
    public bool enableAbilities = true;
    public float globalCooldown = 0.1f;
    
    // Private variables
    private Dictionary<string, PlayerAbilityBase> abilities = new Dictionary<string, PlayerAbilityBase>();
    private List<string> unlockedAbilities = new List<string>();
    private float lastGlobalUseTime = -999f;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAbilities();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Subscribe to events
        EventBus.AbilityUnlocked += OnAbilityUnlocked;
        EventBus.RealmChosen += OnRealmChosen;
        
        // Load saved abilities
        LoadUnlockedAbilities();
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        EventBus.AbilityUnlocked -= OnAbilityUnlocked;
        EventBus.RealmChosen -= OnRealmChosen;
    }
    
    private void InitializeAbilities()
    {
        // Get ability components
        if (emberDash == null)
            emberDash = GetComponent<AbilityEmberDash>();
            
        // Register abilities
        if (emberDash != null)
        {
            abilities["ember_dash"] = emberDash;
        }
        
        // Initialize all abilities as locked
        foreach (var ability in abilities.Values)
        {
            ability.Lock();
        }
    }
    
    // Public methods
    public void UnlockAbility(string abilityId)
    {
        if (unlockedAbilities.Contains(abilityId))
            return;
            
        if (abilities.ContainsKey(abilityId))
        {
            PlayerAbilityBase ability = abilities[abilityId];
            ability.Unlock();
            unlockedAbilities.Add(abilityId);
            
            // Save to persistent data
            if (GameManager.Instance?.saveSystem != null)
            {
                GameManager.Instance.saveSystem.UnlockAbility(abilityId);
            }
            
            Debug.Log($"Unlocked ability: {abilityId}");
        }
        else
        {
            Debug.LogWarning($"Ability {abilityId} not found");
        }
    }
    
    public void LockAbility(string abilityId)
    {
        if (!unlockedAbilities.Contains(abilityId))
            return;
            
        if (abilities.ContainsKey(abilityId))
        {
            PlayerAbilityBase ability = abilities[abilityId];
            ability.Lock();
            unlockedAbilities.Remove(abilityId);
            
            Debug.Log($"Locked ability: {abilityId}");
        }
    }
    
    public bool IsAbilityUnlocked(string abilityId)
    {
        return unlockedAbilities.Contains(abilityId);
    }
    
    public bool CanUseAbility(string abilityId)
    {
        if (!enableAbilities)
            return false;
            
        if (!IsAbilityUnlocked(abilityId))
            return false;
            
        if (Time.time < lastGlobalUseTime + globalCooldown)
            return false;
            
        if (abilities.ContainsKey(abilityId))
        {
            return abilities[abilityId].CanUse;
        }
        
        return false;
    }
    
    public void UseAbility(string abilityId)
    {
        if (!CanUseAbility(abilityId))
            return;
            
        if (abilities.ContainsKey(abilityId))
        {
            abilities[abilityId].TryUse();
            lastGlobalUseTime = Time.time;
        }
    }
    
    public PlayerAbilityBase GetAbility(string abilityId)
    {
        if (abilities.ContainsKey(abilityId))
            return abilities[abilityId];
        return null;
    }
    
    public List<string> GetUnlockedAbilities()
    {
        return new List<string>(unlockedAbilities);
    }
    
    public List<PlayerAbilityBase> GetAllAbilities()
    {
        return new List<PlayerAbilityBase>(abilities.Values);
    }
    
    public void ResetAbilities()
    {
        foreach (var ability in abilities.Values)
        {
            ability.Lock();
        }
        unlockedAbilities.Clear();
    }
    
    public void SetAbilityEnabled(string abilityId, bool enabled)
    {
        if (abilities.ContainsKey(abilityId))
        {
            PlayerAbilityBase ability = abilities[abilityId];
            if (enabled)
            {
                if (IsAbilityUnlocked(abilityId))
                    ability.Unlock();
            }
            else
            {
                ability.Lock();
            }
        }
    }
    
    public void SetGlobalCooldown(float cooldown)
    {
        globalCooldown = cooldown;
    }
    
    public void SetAbilitiesEnabled(bool enabled)
    {
        enableAbilities = enabled;
        
        if (!enabled)
        {
            // Stop all ability effects
            foreach (var ability in abilities.Values)
            {
                ability.Lock();
            }
        }
    }
    
    // Private methods
    private void LoadUnlockedAbilities()
    {
        if (GameManager.Instance?.saveSystem != null)
        {
            SaveData saveData = GameManager.Instance.saveSystem.LoadGame();
            if (saveData != null && saveData.unlockedAbilities != null)
            {
                unlockedAbilities = new List<string>(saveData.unlockedAbilities);
                
                // Unlock saved abilities
                foreach (string abilityId in unlockedAbilities)
                {
                    if (abilities.ContainsKey(abilityId))
                    {
                        abilities[abilityId].Unlock();
                    }
                }
            }
        }
    }
    
    // Event handlers
    private void OnAbilityUnlocked(PlayerAbilityBase ability)
    {
        // Handle ability unlock event
        Debug.Log($"Ability unlocked: {ability.abilityId}");
    }
    
    private void OnRealmChosen(string realm)
    {
        // Unlock realm-specific abilities
        switch (realm)
        {
            case "Ember":
                UnlockAbility("ember_dash");
                break;
            case "Tides":
                // UnlockTidesAbility();
                break;
            case "Zephyr":
                // UnlockZephyrAbility();
                break;
            case "Stone":
                // UnlockStoneAbility();
                break;
        }
    }
    
    // Utility methods
    public float GetAbilityCooldown(string abilityId)
    {
        if (abilities.ContainsKey(abilityId))
        {
            return abilities[abilityId].CooldownRemaining;
        }
        return 0f;
    }
    
    public float GetAbilityCooldownProgress(string abilityId)
    {
        if (abilities.ContainsKey(abilityId))
        {
            return abilities[abilityId].CooldownProgress;
        }
        return 0f;
    }
    
    public bool IsAnyAbilityOnCooldown()
    {
        foreach (var ability in abilities.Values)
        {
            if (!ability.CanUse)
                return true;
        }
        return false;
    }
    
    public void ForceUseAbility(string abilityId)
    {
        if (abilities.ContainsKey(abilityId))
        {
            abilities[abilityId].TryUse();
        }
    }
} 