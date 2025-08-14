using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Quest UI")]
    public GameObject questPanel;
    public TextMeshProUGUI questTitleText;
    public TextMeshProUGUI questDescriptionText;
    public TextMeshProUGUI questObjectiveText;
    public Slider questProgressBar;
    
    [Header("Interaction UI")]
    public GameObject interactPanel;
    public TextMeshProUGUI interactPromptText;
    public Image interactIcon;
    
    [Header("Ability UI")]
    public GameObject abilityPanel;
    public Image abilityIcon;
    public Slider abilityCooldownSlider;
    public TextMeshProUGUI abilityNameText;
    public TextMeshProUGUI abilityDescriptionText;
    
    [Header("Health/Status UI")]
    public GameObject healthPanel;
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    
    [Header("Settings")]
    public bool showQuestUI = true;
    public bool showInteractionUI = true;
    public bool showAbilityUI = true;
    public bool showHealthUI = true;
    public float uiFadeTime = 0.3f;
    
    // Private variables
    private CanvasGroup questCanvasGroup;
    private CanvasGroup interactCanvasGroup;
    private CanvasGroup abilityCanvasGroup;
    private CanvasGroup healthCanvasGroup;
    
    private void Awake()
    {
        // Get canvas groups for fading
        questCanvasGroup = questPanel?.GetComponent<CanvasGroup>();
        interactCanvasGroup = interactPanel?.GetComponent<CanvasGroup>();
        abilityCanvasGroup = abilityPanel?.GetComponent<CanvasGroup>();
        healthCanvasGroup = healthPanel?.GetComponent<CanvasGroup>();
        
        // Initialize UI state
        SetQuestUIVisible(false);
        SetInteractUIVisible(false);
        SetAbilityUIVisible(false);
    }
    
    private void Start()
    {
        // Subscribe to events
        EventBus.QuestStarted += OnQuestStarted;
        EventBus.QuestAdvanced += OnQuestAdvanced;
        EventBus.QuestCompleted += OnQuestCompleted;
        EventBus.ShowPrompt += OnShowPrompt;
        EventBus.HidePrompt += OnHidePrompt;
        EventBus.AbilityUnlocked += OnAbilityUnlocked;
        EventBus.AbilityUsed += OnAbilityUsed;
        
        // Initialize UI
        UpdateQuestUI();
        UpdateAbilityUI();
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        EventBus.QuestStarted -= OnQuestStarted;
        EventBus.QuestAdvanced -= OnQuestAdvanced;
        EventBus.QuestCompleted -= OnQuestCompleted;
        EventBus.ShowPrompt -= OnShowPrompt;
        EventBus.HidePrompt -= OnHidePrompt;
        EventBus.AbilityUnlocked -= OnAbilityUnlocked;
        EventBus.AbilityUsed -= OnAbilityUsed;
    }
    
    private void Update()
    {
        // Update ability cooldown
        UpdateAbilityCooldown();
    }
    
    // Quest UI methods
    private void OnQuestStarted(string questId)
    {
        UpdateQuestUI();
        if (showQuestUI)
        {
            SetQuestUIVisible(true);
        }
    }
    
    private void OnQuestAdvanced(string questId, int step)
    {
        UpdateQuestUI();
    }
    
    private void OnQuestCompleted(string questId)
    {
        UpdateQuestUI();
        if (QuestManager.Instance?.GetActiveQuests().Count == 0)
        {
            SetQuestUIVisible(false);
        }
    }
    
    private void UpdateQuestUI()
    {
        if (questPanel == null)
            return;
            
        Quest currentQuest = null;
        var activeQuests = QuestManager.Instance?.GetActiveQuests();
        
        if (activeQuests != null && activeQuests.Count > 0)
        {
            // Show the first active quest (usually the main quest)
            currentQuest = activeQuests[0];
        }
        
        if (currentQuest != null)
        {
            // Update quest title and description
            if (questTitleText != null)
                questTitleText.text = currentQuest.title;
                
            if (questDescriptionText != null)
                questDescriptionText.text = currentQuest.description;
                
            // Update current step
            if (currentQuest.CurrentStep != null)
            {
                if (questObjectiveText != null)
                    questObjectiveText.text = currentQuest.CurrentStep.objective;
                    
                if (questProgressBar != null)
                    questProgressBar.value = currentQuest.CurrentStep.Progress;
            }
        }
        else
        {
            // No active quests
            if (questTitleText != null)
                questTitleText.text = "No Active Quest";
                
            if (questDescriptionText != null)
                questDescriptionText.text = "";
                
            if (questObjectiveText != null)
                questObjectiveText.text = "";
                
            if (questProgressBar != null)
                questProgressBar.value = 0f;
        }
    }
    
    // Interaction UI methods
    private void OnShowPrompt(string prompt)
    {
        if (interactPromptText != null)
            interactPromptText.text = prompt;
            
        if (showInteractionUI)
        {
            SetInteractUIVisible(true);
        }
    }
    
    private void OnHidePrompt()
    {
        SetInteractUIVisible(false);
    }
    
    // Ability UI methods
    private void OnAbilityUnlocked(PlayerAbilityBase ability)
    {
        UpdateAbilityUI();
        if (showAbilityUI)
        {
            SetAbilityUIVisible(true);
        }
    }
    
    private void OnAbilityUsed(string abilityId)
    {
        UpdateAbilityCooldown();
    }
    
    private void UpdateAbilityUI()
    {
        if (abilityPanel == null)
            return;
            
        // Get the first unlocked ability (for now, just show Ember Dash if unlocked)
        if (PlayerAbilityManager.Instance?.IsAbilityUnlocked("ember_dash") == true)
        {
            PlayerAbilityBase ability = PlayerAbilityManager.Instance.GetAbility("ember_dash");
            
            if (ability != null)
            {
                if (abilityNameText != null)
                    abilityNameText.text = ability.displayName;
                    
                if (abilityDescriptionText != null)
                    abilityDescriptionText.text = ability.description;
                    
                if (abilityIcon != null && ability.abilityIcon != null)
                    abilityIcon.sprite = ability.abilityIcon;
            }
        }
        else
        {
            if (abilityNameText != null)
                abilityNameText.text = "No Ability";
                
            if (abilityDescriptionText != null)
                abilityDescriptionText.text = "Choose your realm to unlock abilities";
        }
    }
    
    private void UpdateAbilityCooldown()
    {
        if (abilityCooldownSlider == null)
            return;
            
        if (PlayerAbilityManager.Instance?.IsAbilityUnlocked("ember_dash") == true)
        {
            float cooldownProgress = PlayerAbilityManager.Instance.GetAbilityCooldownProgress("ember_dash");
            abilityCooldownSlider.value = cooldownProgress;
        }
        else
        {
            abilityCooldownSlider.value = 0f;
        }
    }
    
    // UI visibility methods
    private void SetQuestUIVisible(bool visible)
    {
        if (questPanel != null)
        {
            questPanel.SetActive(visible);
            if (questCanvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(questCanvasGroup, visible ? 1f : 0f, uiFadeTime));
            }
        }
    }
    
    private void SetInteractUIVisible(bool visible)
    {
        if (interactPanel != null)
        {
            interactPanel.SetActive(visible);
            if (interactCanvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(interactCanvasGroup, visible ? 1f : 0f, uiFadeTime));
            }
        }
    }
    
    private void SetAbilityUIVisible(bool visible)
    {
        if (abilityPanel != null)
        {
            abilityPanel.SetActive(visible);
            if (abilityCanvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(abilityCanvasGroup, visible ? 1f : 0f, uiFadeTime));
            }
        }
    }
    
    private void SetHealthUIVisible(bool visible)
    {
        if (healthPanel != null)
        {
            healthPanel.SetActive(visible);
            if (healthCanvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(healthCanvasGroup, visible ? 1f : 0f, uiFadeTime));
            }
        }
    }
    
    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            yield return null;
        }
        
        canvasGroup.alpha = targetAlpha;
    }
    
    // Public methods
    public void SetQuestUIVisible(bool visible, bool animate = true)
    {
        showQuestUI = visible;
        if (animate)
        {
            SetQuestUIVisible(visible);
        }
        else
        {
            if (questPanel != null)
                questPanel.SetActive(visible);
        }
    }
    
    public void SetInteractUIVisible(bool visible, bool animate = true)
    {
        showInteractionUI = visible;
        if (animate)
        {
            SetInteractUIVisible(visible);
        }
        else
        {
            if (interactPanel != null)
                interactPanel.SetActive(visible);
        }
    }
    
    public void SetAbilityUIVisible(bool visible, bool animate = true)
    {
        showAbilityUI = visible;
        if (animate)
        {
            SetAbilityUIVisible(visible);
        }
        else
        {
            if (abilityPanel != null)
                abilityPanel.SetActive(visible);
        }
    }
    
    public void SetHealthUIVisible(bool visible, bool animate = true)
    {
        showHealthUI = visible;
        if (animate)
        {
            SetHealthUIVisible(visible);
        }
        else
        {
            if (healthPanel != null)
                healthPanel.SetActive(visible);
        }
    }
    
    public void ShowNotification(string message, float duration = 3f)
    {
        StartCoroutine(ShowNotificationCoroutine(message, duration));
    }
    
    private IEnumerator ShowNotificationCoroutine(string message, float duration)
    {
        // TODO: Implement notification system
        Debug.Log($"[HUD] {message}");
        yield return new WaitForSeconds(duration);
    }
} 