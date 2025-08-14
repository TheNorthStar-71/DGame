using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DialogSystem : MonoBehaviour
{
    public static DialogSystem Instance { get; private set; }
    
    [Header("Dialog Data")]
    public TextAsset dialogJsonFile;
    public string dialogFilePath = "Assets/Game/Data/dialog_village.json";
    
    [Header("Dialog Settings")]
    public float typewriterSpeed = 0.05f;
    public bool useTypewriter = true;
    public float autoAdvanceDelay = 3f;
    
    // Private variables
    private Dictionary<string, DialogNode> dialogNodes = new Dictionary<string, DialogNode>();
    private DialogNode currentNode;
    private bool isDialogActive = false;
    private Coroutine typewriterCoroutine;
    private Coroutine autoAdvanceCoroutine;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadDialogs();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Subscribe to events
        EventBus.DialogStarted += OnDialogStarted;
        EventBus.DialogEnded += OnDialogEnded;
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        EventBus.DialogStarted -= OnDialogStarted;
        EventBus.DialogEnded -= OnDialogEnded;
    }
    
    private void LoadDialogs()
    {
        try
        {
            string jsonContent = "";
            
            // Try to load from TextAsset first
            if (dialogJsonFile != null)
            {
                jsonContent = dialogJsonFile.text;
            }
            else
            {
                // Try to load from file path
                if (File.Exists(dialogFilePath))
                {
                    jsonContent = File.ReadAllText(dialogFilePath);
                }
                else
                {
                    // Create default dialogs
                    CreateDefaultDialogs();
                    return;
                }
            }
            
            // Parse JSON
            DialogData dialogData = JsonUtility.FromJson<DialogData>(jsonContent);
            
            if (dialogData != null && dialogData.dialogs != null)
            {
                foreach (var dialogJson in dialogData.dialogs)
                {
                    DialogNode node = CreateDialogNodeFromJson(dialogJson);
                    if (node != null)
                    {
                        dialogNodes[node.id] = node;
                    }
                }
            }
            
            Debug.Log($"Loaded {dialogNodes.Count} dialog nodes");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load dialogs: {e.Message}");
            CreateDefaultDialogs();
        }
    }
    
    private void CreateDefaultDialogs()
    {
        // Create default dialog nodes
        CreateElderDialogs();
        CreateRealmNPCDialogs();
        CreateShrineDialogs();
        
        Debug.Log("Created default dialogs");
    }
    
    private void CreateElderDialogs()
    {
        // Elder intro dialog
        DialogNode elderIntro = new DialogNode
        {
            id = "elder_intro",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Elder", text = "Ah, Calder. The realms are stirring once again." },
                new DialogLine { speaker = "Calder", text = "What do you mean, Elder?" },
                new DialogLine { speaker = "Elder", text = "The four aspects - Ember, Tides, Zephyr, and Stone - call to those worthy." },
                new DialogLine { speaker = "Elder", text = "You must find your place among them." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I'm ready to find my aspect.", nextNode = "elder_task" },
                new DialogOption { text = "I need more time to prepare.", nextNode = "elder_wait" }
            }
        };
        
        // Elder task dialog
        DialogNode elderTask = new DialogNode
        {
            id = "elder_task",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Elder", text = "Good. Speak to the realm representatives in the village." },
                new DialogLine { speaker = "Elder", text = "Each will test your values and show you their way." },
                new DialogLine { speaker = "Elder", text = "Then make your choice at the shrine." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I understand.", nextNode = "elder_end" }
            },
            effects = new List<DialogEffect>
            {
                new DialogEffect { type = "startQuest", questId = "find_aspect" }
            }
        };
        
        // Elder wait dialog
        DialogNode elderWait = new DialogNode
        {
            id = "elder_wait",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Elder", text = "Take your time, young one." },
                new DialogLine { speaker = "Elder", text = "The choice of aspect is not to be rushed." },
                new DialogLine { speaker = "Elder", text = "Return when you are ready." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "Thank you, Elder.", nextNode = "elder_end" }
            }
        };
        
        // Elder end dialog
        DialogNode elderEnd = new DialogNode
        {
            id = "elder_end",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Elder", text = "May the realms guide you, Calder." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "Goodbye.", nextNode = "end" }
            }
        };
        
        dialogNodes["elder_intro"] = elderIntro;
        dialogNodes["elder_task"] = elderTask;
        dialogNodes["elder_wait"] = elderWait;
        dialogNodes["elder_end"] = elderEnd;
    }
    
    private void CreateRealmNPCDialogs()
    {
        // Ember NPC dialog
        DialogNode emberNPC = new DialogNode
        {
            id = "ember_npc",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Ember Guardian", text = "The flame calls to those with passion and determination." },
                new DialogLine { speaker = "Ember Guardian", text = "Do you have the fire within to face the trials ahead?" }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I am ready for any challenge.", nextNode = "ember_accept" },
                new DialogOption { text = "I prefer to think things through.", nextNode = "ember_reject" }
            }
        };
        
        // Tides NPC dialog
        DialogNode tidesNPC = new DialogNode
        {
            id = "tides_npc",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Tides Guardian", text = "The waters flow with wisdom and adaptability." },
                new DialogLine { speaker = "Tides Guardian", text = "Can you bend like the river, yet remain true to your course?" }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I adapt to any situation.", nextNode = "tides_accept" },
                new DialogOption { text = "I prefer solid ground.", nextNode = "tides_reject" }
            }
        };
        
        // Zephyr NPC dialog
        DialogNode zephyrNPC = new DialogNode
        {
            id = "zephyr_npc",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Zephyr Guardian", text = "The wind carries freedom and swift action." },
                new DialogLine { speaker = "Zephyr Guardian", text = "Do you seek the freedom to soar above all obstacles?" }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I value freedom above all.", nextNode = "zephyr_accept" },
                new DialogOption { text = "I prefer to stay grounded.", nextNode = "zephyr_reject" }
            }
        };
        
        // Stone NPC dialog
        DialogNode stoneNPC = new DialogNode
        {
            id = "stone_npc",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Stone Guardian", text = "The earth provides strength and unwavering resolve." },
                new DialogLine { speaker = "Stone Guardian", text = "Do you have the patience and strength to endure all trials?" }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "I am patient and strong.", nextNode = "stone_accept" },
                new DialogOption { text = "I prefer to move quickly.", nextNode = "stone_reject" }
            }
        };
        
        dialogNodes["ember_npc"] = emberNPC;
        dialogNodes["tides_npc"] = tidesNPC;
        dialogNodes["zephyr_npc"] = zephyrNPC;
        dialogNodes["stone_npc"] = stoneNPC;
    }
    
    private void CreateShrineDialogs()
    {
        // Shrine choice dialog
        DialogNode shrineChoice = new DialogNode
        {
            id = "shrine_choice",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Shrine", text = "The four aspects await your choice." },
                new DialogLine { speaker = "Shrine", text = "Which realm calls to your heart?" }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "Ember - The Flame", nextNode = "shrine_ember" },
                new DialogOption { text = "Tides - The Waters", nextNode = "shrine_tides" },
                new DialogOption { text = "Zephyr - The Wind", nextNode = "shrine_zephyr" },
                new DialogOption { text = "Stone - The Earth", nextNode = "shrine_stone" }
            }
        };
        
        // Ember choice
        DialogNode shrineEmber = new DialogNode
        {
            id = "shrine_ember",
            lines = new List<DialogLine>
            {
                new DialogLine { speaker = "Shrine", text = "You have chosen the path of Ember." },
                new DialogLine { speaker = "Shrine", text = "The Flame Dash ability is now yours." },
                new DialogLine { speaker = "Shrine", text = "Enter the portal to begin your trial." }
            },
            options = new List<DialogOption>
            {
                new DialogOption { text = "Enter the Ember Realm", nextNode = "end" }
            },
            effects = new List<DialogEffect>
            {
                new DialogEffect { type = "setRealm", realm = "Ember" },
                new DialogEffect { type = "unlockAbility", abilityId = "ember_dash" },
                new DialogEffect { type = "loadScene", sceneName = "Realm_Ember" }
            }
        };
        
        dialogNodes["shrine_choice"] = shrineChoice;
        dialogNodes["shrine_ember"] = shrineEmber;
    }
    
    private DialogNode CreateDialogNodeFromJson(DialogNodeJson dialogJson)
    {
        DialogNode node = new DialogNode
        {
            id = dialogJson.id,
            conditions = dialogJson.conditions ?? new List<string>()
        };
        
        // Create lines
        if (dialogJson.lines != null)
        {
            foreach (var lineJson in dialogJson.lines)
            {
                DialogLine line = new DialogLine
                {
                    speaker = lineJson.speaker,
                    text = lineJson.text,
                    audioClip = lineJson.audioClip
                };
                node.lines.Add(line);
            }
        }
        
        // Create options
        if (dialogJson.options != null)
        {
            foreach (var optionJson in dialogJson.options)
            {
                DialogOption option = new DialogOption
                {
                    text = optionJson.text,
                    nextNode = optionJson.nextNode,
                    conditions = optionJson.conditions ?? new List<string>()
                };
                node.options.Add(option);
            }
        }
        
        // Create effects
        if (dialogJson.effects != null)
        {
            foreach (var effectJson in dialogJson.effects)
            {
                DialogEffect effect = new DialogEffect
                {
                    type = effectJson.type,
                    questId = effectJson.questId,
                    realm = effectJson.realm,
                    abilityId = effectJson.abilityId,
                    sceneName = effectJson.sceneName
                };
                node.effects.Add(effect);
            }
        }
        
        return node;
    }
    
    // Public methods
    public void StartDialog(string dialogId)
    {
        if (!dialogNodes.ContainsKey(dialogId))
        {
            Debug.LogWarning($"Dialog {dialogId} not found");
            return;
        }
        
        currentNode = dialogNodes[dialogId];
        isDialogActive = true;
        
        // Check conditions
        if (!CheckDialogConditions(currentNode))
        {
            Debug.LogWarning($"Dialog {dialogId} conditions not met");
            return;
        }
        
        // Apply effects
        ApplyDialogEffects(currentNode);
        
        // Start dialog UI
        EventBus.DialogStarted?.Invoke(dialogId);
        
        Debug.Log($"Started dialog: {dialogId}");
    }
    
    public void SelectOption(int optionIndex)
    {
        if (!isDialogActive || currentNode == null)
            return;
            
        if (optionIndex < 0 || optionIndex >= currentNode.options.Count)
            return;
            
        DialogOption option = currentNode.options[optionIndex];
        
        // Check option conditions
        if (!CheckOptionConditions(option))
            return;
            
        // Navigate to next node
        if (option.nextNode == "end")
        {
            EndDialog();
        }
        else if (dialogNodes.ContainsKey(option.nextNode))
        {
            currentNode = dialogNodes[option.nextNode];
            
            // Check new node conditions
            if (!CheckDialogConditions(currentNode))
            {
                EndDialog();
                return;
            }
            
            // Apply effects
            ApplyDialogEffects(currentNode);
            
            // Update dialog UI
            EventBus.DialogStarted?.Invoke(currentNode.id);
        }
        else
        {
            Debug.LogWarning($"Dialog node {option.nextNode} not found");
            EndDialog();
        }
    }
    
    public void EndDialog()
    {
        isDialogActive = false;
        currentNode = null;
        
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = null;
        }
        
        if (autoAdvanceCoroutine != null)
        {
            StopCoroutine(autoAdvanceCoroutine);
            autoAdvanceCoroutine = null;
        }
        
        EventBus.DialogEnded?.Invoke();
        
        Debug.Log("Dialog ended");
    }
    
    public DialogNode GetCurrentNode()
    {
        return currentNode;
    }
    
    public bool IsDialogActive()
    {
        return isDialogActive;
    }
    
    // Private methods
    private bool CheckDialogConditions(DialogNode node)
    {
        if (node.conditions == null || node.conditions.Count == 0)
            return true;
            
        foreach (string condition in node.conditions)
        {
            if (!CheckCondition(condition))
                return false;
        }
        
        return true;
    }
    
    private bool CheckOptionConditions(DialogOption option)
    {
        if (option.conditions == null || option.conditions.Count == 0)
            return true;
            
        foreach (string condition in option.conditions)
        {
            if (!CheckCondition(condition))
                return false;
        }
        
        return true;
    }
    
    private bool CheckCondition(string condition)
    {
        if (string.IsNullOrEmpty(condition))
            return true;
            
        // Check realm condition
        if (condition.Contains("chosenRealm"))
        {
            string realm = GameManager.Instance?.chosenRealm ?? "None";
            return condition.Contains(realm);
        }
        
        // Check quest state condition
        if (condition.Contains("questState"))
        {
            string questId = condition.Split('=')[0].Replace("questState", "").Trim();
            QuestState questState = QuestManager.Instance?.GetQuestState(questId) ?? QuestState.NotStarted;
            return condition.Contains(questState.ToString());
        }
        
        return true;
    }
    
    private void ApplyDialogEffects(DialogNode node)
    {
        if (node.effects == null)
            return;
            
        foreach (DialogEffect effect in node.effects)
        {
            switch (effect.type)
            {
                case "startQuest":
                    if (!string.IsNullOrEmpty(effect.questId))
                        QuestManager.Instance?.StartQuest(effect.questId);
                    break;
                    
                case "setRealm":
                    if (!string.IsNullOrEmpty(effect.realm))
                        GameManager.Instance?.SetChosenRealm(effect.realm);
                    break;
                    
                case "unlockAbility":
                    if (!string.IsNullOrEmpty(effect.abilityId))
                        PlayerAbilityManager.Instance?.UnlockAbility(effect.abilityId);
                    break;
                    
                case "loadScene":
                    if (!string.IsNullOrEmpty(effect.sceneName))
                        GameManager.Instance?.sceneLoader?.LoadSceneAsync(effect.sceneName);
                    break;
            }
        }
    }
    
    // Event handlers
    private void OnDialogStarted(string dialogId)
    {
        // Handle dialog start
    }
    
    private void OnDialogEnded()
    {
        // Handle dialog end
    }
}

// Dialog data classes
[System.Serializable]
public class DialogNode
{
    public string id;
    public List<DialogLine> lines = new List<DialogLine>();
    public List<DialogOption> options = new List<DialogOption>();
    public List<string> conditions = new List<string>();
    public List<DialogEffect> effects = new List<DialogEffect>();
}

[System.Serializable]
public class DialogLine
{
    public string speaker;
    public string text;
    public string audioClip;
}

[System.Serializable]
public class DialogOption
{
    public string text;
    public string nextNode;
    public List<string> conditions = new List<string>();
}

[System.Serializable]
public class DialogEffect
{
    public string type;
    public string questId;
    public string realm;
    public string abilityId;
    public string sceneName;
}

// JSON serialization classes
[System.Serializable]
public class DialogData
{
    public List<DialogNodeJson> dialogs;
}

[System.Serializable]
public class DialogNodeJson
{
    public string id;
    public List<DialogLineJson> lines;
    public List<DialogOptionJson> options;
    public List<string> conditions;
    public List<DialogEffectJson> effects;
}

[System.Serializable]
public class DialogLineJson
{
    public string speaker;
    public string text;
    public string audioClip;
}

[System.Serializable]
public class DialogOptionJson
{
    public string text;
    public string nextNode;
    public List<string> conditions;
}

[System.Serializable]
public class DialogEffectJson
{
    public string type;
    public string questId;
    public string realm;
    public string abilityId;
    public string sceneName;
} 