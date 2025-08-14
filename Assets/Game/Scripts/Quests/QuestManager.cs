using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    
    [Header("Quest Data")]
    public TextAsset questsJsonFile;
    public string questsFilePath = "Assets/Game/Data/quests.json";
    
    [Header("Quest Tracking")]
    public bool showQuestNotifications = true;
    public float notificationDuration = 3f;
    
    // Private variables
    private Dictionary<string, Quest> allQuests = new Dictionary<string, Quest>();
    private Dictionary<string, Quest> activeQuests = new Dictionary<string, Quest>();
    private Dictionary<string, Quest> completedQuests = new Dictionary<string, Quest>();
    private Quest currentMainQuest;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadQuests();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Subscribe to events
        EventBus.Interacted += OnInteracted;
        EventBus.BrazierLit += OnBrazierLit;
        EventBus.BrambleBurned += OnBrambleBurned;
        EventBus.RealmChosen += OnRealmChosen;
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        EventBus.Interacted -= OnInteracted;
        EventBus.BrazierLit -= OnBrazierLit;
        EventBus.BrambleBurned -= OnBrambleBurned;
        EventBus.RealmChosen -= OnRealmChosen;
    }
    
    private void LoadQuests()
    {
        try
        {
            string jsonContent = "";
            
            // Try to load from TextAsset first
            if (questsJsonFile != null)
            {
                jsonContent = questsJsonFile.text;
            }
            else
            {
                // Try to load from file path
                if (File.Exists(questsFilePath))
                {
                    jsonContent = File.ReadAllText(questsFilePath);
                }
                else
                {
                    // Create default quests
                    CreateDefaultQuests();
                    return;
                }
            }
            
            // Parse JSON
            QuestData questData = JsonUtility.FromJson<QuestData>(jsonContent);
            
            if (questData != null && questData.quests != null)
            {
                foreach (var questJson in questData.quests)
                {
                    Quest quest = CreateQuestFromJson(questJson);
                    if (quest != null)
                    {
                        allQuests[quest.id] = quest;
                    }
                }
            }
            
            Debug.Log($"Loaded {allQuests.Count} quests");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load quests: {e.Message}");
            CreateDefaultQuests();
        }
    }
    
    private void CreateDefaultQuests()
    {
        // Create default quests for the game
        CreateFindAspectQuest();
        CreateEmberRealmQuest();
        CreateSideQuest();
        
        Debug.Log("Created default quests");
    }
    
    private void CreateFindAspectQuest()
    {
        Quest quest = new Quest("find_aspect", "Find Your Aspect", "Speak to the Elder and choose your realm aspect.");
        
        // Step 1: Talk to Elder
        QuestStep step1 = new QuestStep
        {
            id = "talk_to_elder",
            description = "Speak with the village Elder",
            objective = "Talk to Elder",
            type = QuestStepType.Interact,
            targetId = "elder"
        };
        
        // Step 2: Choose realm
        QuestStep step2 = new QuestStep
        {
            id = "choose_realm",
            description = "Choose your realm aspect at the shrine",
            objective = "Choose your realm",
            type = QuestStepType.Interact,
            targetId = "shrine"
        };
        
        quest.steps.Add(step1);
        quest.steps.Add(step2);
        quest.type = QuestType.Main;
        
        allQuests[quest.id] = quest;
    }
    
    private void CreateEmberRealmQuest()
    {
        Quest quest = new Quest("ember_realm", "Ember's Trial", "Complete the trials of the Ember realm.");
        
        // Step 1: Light braziers
        QuestStep step1 = new QuestStep
        {
            id = "light_braziers",
            description = "Light the three braziers using your Flame Dash",
            objective = "Light 3 braziers",
            type = QuestStepType.Collect,
            targetId = "brazier",
            requiredCount = 3
        };
        
        // Step 2: Solve bridge puzzle
        QuestStep step2 = new QuestStep
        {
            id = "solve_bridge",
            description = "Activate the rotating bridge mechanism",
            objective = "Activate bridge",
            type = QuestStepType.Interact,
            targetId = "bridge_switch"
        };
        
        // Step 3: Reach Heartforge
        QuestStep step3 = new QuestStep
        {
            id = "reach_heartforge",
            description = "Navigate the collapsing platforms to reach the Heartforge",
            objective = "Reach Heartforge",
            type = QuestStepType.Reach,
            targetId = "heartforge"
        };
        
        quest.steps.Add(step1);
        quest.steps.Add(step2);
        quest.steps.Add(step3);
        quest.type = QuestType.Main;
        
        // Add reward
        quest.reward = new QuestReward
        {
            experiencePoints = 100,
            abilityId = "ember_dash"
        };
        
        allQuests[quest.id] = quest;
    }
    
    private void CreateSideQuest()
    {
        Quest quest = new Quest("ember_charm", "Lost Ember Charm", "Find the lost ember charm in the cave.");
        
        QuestStep step1 = new QuestStep
        {
            id = "find_charm",
            description = "Search the cave for the lost ember charm",
            objective = "Find ember charm",
            type = QuestStepType.Collect,
            targetId = "ember_charm",
            requiredCount = 1
        };
        
        quest.steps.Add(step1);
        quest.type = QuestType.Side;
        
        // Add cosmetic reward
        quest.reward = new QuestReward
        {
            cosmeticId = "ember_cloak_tint"
        };
        
        allQuests[quest.id] = quest;
    }
    
    private Quest CreateQuestFromJson(QuestJson questJson)
    {
        Quest quest = new Quest(questJson.id, questJson.title, questJson.description);
        quest.type = questJson.type;
        quest.isRepeatable = questJson.isRepeatable;
        
        // Create steps
        if (questJson.steps != null)
        {
            foreach (var stepJson in questJson.steps)
            {
                QuestStep step = new QuestStep
                {
                    id = stepJson.id,
                    description = stepJson.description,
                    objective = stepJson.objective,
                    type = stepJson.type,
                    targetId = stepJson.targetId,
                    requiredCount = stepJson.requiredCount,
                    timeLimit = stepJson.timeLimit
                };
                
                if (stepJson.conditions != null)
                {
                    step.conditions.AddRange(stepJson.conditions);
                }
                
                quest.steps.Add(step);
            }
        }
        
        // Create reward
        if (questJson.reward != null)
        {
            quest.reward = new QuestReward
            {
                itemId = questJson.reward.itemId,
                experiencePoints = questJson.reward.experiencePoints,
                abilityId = questJson.reward.abilityId,
                cosmeticId = questJson.reward.cosmeticId
            };
        }
        
        return quest;
    }
    
    // Public methods
    public void StartQuest(string questId)
    {
        if (!allQuests.ContainsKey(questId))
        {
            Debug.LogWarning($"Quest {questId} not found");
            return;
        }
        
        Quest quest = allQuests[questId];
        
        if (quest.state != QuestState.NotStarted)
        {
            Debug.LogWarning($"Quest {questId} cannot be started (state: {quest.state})");
            return;
        }
        
        quest.Start();
        activeQuests[questId] = quest;
        
        if (quest.type == QuestType.Main)
        {
            currentMainQuest = quest;
        }
        
        if (showQuestNotifications)
        {
            ShowQuestNotification($"Quest Started: {quest.title}");
        }
        
        Debug.Log($"Started quest: {quest.title}");
    }
    
    public void AdvanceQuest(string questId, int amount = 1)
    {
        if (!activeQuests.ContainsKey(questId))
            return;
            
        Quest quest = activeQuests[questId];
        
        if (quest.CurrentStep != null)
        {
            quest.CurrentStep.Advance(amount);
            
            if (quest.CurrentStep.IsCompleted)
            {
                quest.Advance();
                
                if (quest.IsCompleted)
                {
                    CompleteQuest(questId);
                }
                else if (showQuestNotifications)
                {
                    ShowQuestNotification($"Quest Updated: {quest.CurrentStep.description}");
                }
            }
        }
    }
    
    public void CompleteQuest(string questId)
    {
        if (!activeQuests.ContainsKey(questId))
            return;
            
        Quest quest = activeQuests[questId];
        quest.Complete();
        
        activeQuests.Remove(questId);
        completedQuests[questId] = quest;
        
        if (quest == currentMainQuest)
        {
            currentMainQuest = null;
        }
        
        if (showQuestNotifications)
        {
            ShowQuestNotification($"Quest Completed: {quest.title}");
        }
        
        Debug.Log($"Completed quest: {quest.title}");
    }
    
    public void FailQuest(string questId)
    {
        if (!activeQuests.ContainsKey(questId))
            return;
            
        Quest quest = activeQuests[questId];
        quest.Fail();
        
        activeQuests.Remove(questId);
        
        if (showQuestNotifications)
        {
            ShowQuestNotification($"Quest Failed: {quest.title}");
        }
        
        Debug.Log($"Failed quest: {quest.title}");
    }
    
    public Quest GetQuest(string questId)
    {
        if (allQuests.ContainsKey(questId))
            return allQuests[questId];
        return null;
    }
    
    public QuestState GetQuestState(string questId)
    {
        Quest quest = GetQuest(questId);
        return quest?.state ?? QuestState.NotStarted;
    }
    
    public string GetActiveQuestId()
    {
        return currentMainQuest?.id ?? "";
    }
    
    public Dictionary<string, int> GetQuestSteps()
    {
        Dictionary<string, int> steps = new Dictionary<string, int>();
        
        foreach (var kvp in activeQuests)
        {
            steps[kvp.Key] = kvp.Value.currentStepIndex;
        }
        
        return steps;
    }
    
    public List<string> GetCompletedQuests()
    {
        return new List<string>(completedQuests.Keys);
    }
    
    public List<Quest> GetActiveQuests()
    {
        return new List<Quest>(activeQuests.Values);
    }
    
    public List<Quest> GetQuestsByType(QuestType type)
    {
        List<Quest> quests = new List<Quest>();
        
        foreach (var quest in allQuests.Values)
        {
            if (quest.type == type)
            {
                quests.Add(quest);
            }
        }
        
        return quests;
    }
    
    // Event handlers
    private void OnInteracted(IInteractable interactable)
    {
        // Check if interaction advances any quests
        foreach (var quest in activeQuests.Values)
        {
            if (quest.CurrentStep != null && quest.CurrentStep.type == QuestStepType.Interact)
            {
                if (interactable.GetType().Name.ToLower().Contains(quest.CurrentStep.targetId.ToLower()) ||
                    interactable.Prompt.ToLower().Contains(quest.CurrentStep.targetId.ToLower()))
                {
                    AdvanceQuest(quest.id);
                }
            }
        }
    }
    
    private void OnBrazierLit(string brazierId)
    {
        // Check if this advances the ember realm quest
        foreach (var quest in activeQuests.Values)
        {
            if (quest.CurrentStep != null && quest.CurrentStep.targetId == "brazier")
            {
                AdvanceQuest(quest.id);
            }
        }
    }
    
    private void OnBrambleBurned(string brambleId)
    {
        // Handle bramble burning if needed
    }
    
    private void OnRealmChosen(string realm)
    {
        // Start realm-specific quests
        if (realm == "Ember")
        {
            StartQuest("ember_realm");
        }
    }
    
    private void ShowQuestNotification(string message)
    {
        // TODO: Implement UI notification system
        Debug.Log($"[Quest] {message}");
    }
}

// JSON serialization classes
[System.Serializable]
public class QuestData
{
    public List<QuestJson> quests;
}

[System.Serializable]
public class QuestJson
{
    public string id;
    public string title;
    public string description;
    public QuestType type;
    public bool isRepeatable;
    public List<QuestStepJson> steps;
    public QuestRewardJson reward;
}

[System.Serializable]
public class QuestStepJson
{
    public string id;
    public string description;
    public string objective;
    public QuestStepType type;
    public string targetId;
    public int requiredCount;
    public float timeLimit;
    public List<string> conditions;
}

[System.Serializable]
public class QuestRewardJson
{
    public string itemId;
    public int experiencePoints;
    public string abilityId;
    public string cosmeticId;
} 