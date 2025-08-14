using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : Interactable
{
    [Header("NPC Settings")]
    public string npcId;
    public string npcName;
    public string realm = "None";
    public string dialogId = "";
    public bool isQuestGiver = false;
    public string questId = "";
    
    [Header("Visual")]
    public GameObject npcMesh;
    public Material[] realmMaterials;
    public ParticleSystem realmEffect;
    public Light npcLight;
    
    [Header("Animation")]
    public Animator animator;
    public string idleAnimation = "Idle";
    public string talkAnimation = "Talk";
    public string waveAnimation = "Wave";
    
    [Header("Audio")]
    public AudioClip greetingSound;
    public AudioClip farewellSound;
    public AudioClip[] voiceLines;
    
    // Private variables
    private Renderer npcRenderer;
    private AudioSource audioSource;
    private bool isInDialog = false;
    private Coroutine animationCoroutine;
    
    protected override void Awake()
    {
        base.Awake();
        
        // Set interaction prompt
        promptText = $"Talk to {npcName}";
        
        // Get components
        npcRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // Generate ID if not set
        if (string.IsNullOrEmpty(npcId))
        {
            npcId = $"npc_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
    
    protected override void Start()
    {
        base.Start();
        
        // Set up realm-specific visuals
        SetupRealmVisuals();
        
        // Start idle animation
        if (animator != null)
        {
            animator.Play(idleAnimation);
        }
    }
    
    protected override void OnInteract(GameObject interactor)
    {
        if (isInDialog)
            return;
            
        StartDialog();
    }
    
    private void StartDialog()
    {
        isInDialog = true;
        
        // Play greeting sound
        if (audioSource != null && greetingSound != null)
        {
            audioSource.PlayOneShot(greetingSound);
        }
        
        // Start talk animation
        if (animator != null)
        {
            animator.Play(talkAnimation);
        }
        
        // Start dialog
        if (!string.IsNullOrEmpty(dialogId))
        {
            DialogSystem.Instance?.StartDialog(dialogId);
        }
        else
        {
            // Fallback dialog
            StartFallbackDialog();
        }
        
        // Subscribe to dialog end
        EventBus.DialogEnded += OnDialogEnded;
    }
    
    private void StartFallbackDialog()
    {
        // Create a simple fallback dialog
        DialogNode fallbackDialog = new DialogNode
        {
            id = $"npc_{npcId}_fallback",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = npcName, text = $"Hello, I am {npcName}." },
                new DialogLine { speaker = npcName, text = "I have nothing specific to say right now." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "Goodbye.", nextNode = "end" }
            }
        };
        
        // Add to dialog system temporarily
        DialogSystem.Instance?.StartDialog(fallbackDialog.id);
    }
    
    private void OnDialogEnded()
    {
        isInDialog = false;
        
        // Play farewell sound
        if (audioSource != null && farewellSound != null)
        {
            audioSource.PlayOneShot(farewellSound);
        }
        
        // Return to idle animation
        if (animator != null)
        {
            animator.Play(idleAnimation);
        }
        
        // Unsubscribe from dialog end
        EventBus.DialogEnded -= OnDialogEnded;
    }
    
    private void SetupRealmVisuals()
    {
        if (npcRenderer == null || realmMaterials == null || realmMaterials.Length == 0)
            return;
            
        // Set material based on realm
        switch (realm.ToLower())
        {
            case "ember":
                if (realmMaterials.Length > 0)
                    npcRenderer.material = realmMaterials[0];
                if (npcLight != null)
                    npcLight.color = Color.red;
                break;
            case "tides":
                if (realmMaterials.Length > 1)
                    npcRenderer.material = realmMaterials[1];
                if (npcLight != null)
                    npcLight.color = Color.blue;
                break;
            case "zephyr":
                if (realmMaterials.Length > 2)
                    npcRenderer.material = realmMaterials[2];
                if (npcLight != null)
                    npcLight.color = Color.white;
                break;
            case "stone":
                if (realmMaterials.Length > 3)
                    npcRenderer.material = realmMaterials[3];
                if (npcLight != null)
                    npcLight.color = Color.green;
                break;
            default:
                // Use default material
                break;
        }
        
        // Set realm effect color
        if (realmEffect != null)
        {
            var main = realmEffect.main;
            switch (realm.ToLower())
            {
                case "ember":
                    main.startColor = Color.red;
                    break;
                case "tides":
                    main.startColor = Color.blue;
                    break;
                case "zephyr":
                    main.startColor = Color.white;
                    break;
                case "stone":
                    main.startColor = Color.green;
                    break;
            }
        }
    }
    
    // Public methods
    public void SetDialog(string newDialogId)
    {
        dialogId = newDialogId;
    }
    
    public void SetRealm(string newRealm)
    {
        realm = newRealm;
        SetupRealmVisuals();
    }
    
    public void SetQuest(string newQuestId)
    {
        questId = newQuestId;
        isQuestGiver = !string.IsNullOrEmpty(questId);
    }
    
    public void PlayVoiceLine(int index)
    {
        if (audioSource != null && voiceLines != null && index < voiceLines.Length)
        {
            audioSource.PlayOneShot(voiceLines[index]);
        }
    }
    
    public void PlayAnimation(string animationName)
    {
        if (animator != null)
        {
            animator.Play(animationName);
        }
    }
    
    public void Wave()
    {
        if (animator != null)
        {
            animator.Play(waveAnimation);
        }
    }
    
    public void SetHighlightColor(Color color)
    {
        base.SetHighlightColor(color);
    }
    
    // Event handlers
    private void OnRealmChosen(string chosenRealm)
    {
        // Update dialog or behavior based on chosen realm
        if (chosenRealm == realm)
        {
            // NPC is from the chosen realm
            SetHighlightColor(Color.yellow);
        }
        else
        {
            // NPC is from a different realm
            SetHighlightColor(highlightColor);
        }
    }
    
    // Gizmos for debugging
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Draw realm indicator
        Color realmColor = Color.gray;
        switch (realm.ToLower())
        {
            case "ember":
                realmColor = Color.red;
                break;
            case "tides":
                realmColor = Color.blue;
                break;
            case "zephyr":
                realmColor = Color.white;
                break;
            case "stone":
                realmColor = Color.green;
                break;
        }
        
        Gizmos.color = realmColor;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
        
        // Draw quest giver indicator
        if (isQuestGiver)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2.5f, Vector3.one * 0.2f);
        }
    }
} 