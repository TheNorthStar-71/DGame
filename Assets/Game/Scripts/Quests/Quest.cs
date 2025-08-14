using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Quest
{
    public string id;
    public string title;
    public string description;
    public QuestType type = QuestType.Main;
    public List<QuestStep> steps = new List<QuestStep>();
    public QuestReward reward;
    public bool isRepeatable = false;
    
    // Runtime state
    public QuestState state = QuestState.NotStarted;
    public int currentStepIndex = 0;
    public float startTime;
    public float completionTime;
    public Dictionary<string, object> variables = new Dictionary<string, object>();
    
    // Properties
    public QuestStep CurrentStep => currentStepIndex < steps.Count ? steps[currentStepIndex] : null;
    public bool IsCompleted => state == QuestState.Completed;
    public bool IsActive => state == QuestState.Active;
    public bool IsFailed => state == QuestState.Failed;
    public float Duration => completionTime - startTime;
    
    // Events
    public event Action<Quest> OnQuestStarted;
    public event Action<Quest, int> OnQuestAdvanced;
    public event Action<Quest> OnQuestCompleted;
    public event Action<Quest> OnQuestFailed;
    
    public Quest(string questId, string questTitle, string questDescription)
    {
        id = questId;
        title = questTitle;
        description = questDescription;
    }
    
    public void Start()
    {
        if (state != QuestState.NotStarted)
            return;
            
        state = QuestState.Active;
        currentStepIndex = 0;
        startTime = Time.time;
        
        // Start first step
        if (steps.Count > 0)
        {
            steps[0].Start();
        }
        
        OnQuestStarted?.Invoke(this);
        EventBus.QuestStarted?.Invoke(id);
    }
    
    public void Advance()
    {
        if (state != QuestState.Active)
            return;
            
        // Complete current step
        if (CurrentStep != null)
        {
            CurrentStep.Complete();
        }
        
        // Move to next step
        currentStepIndex++;
        
        if (currentStepIndex >= steps.Count)
        {
            Complete();
        }
        else
        {
            // Start next step
            CurrentStep.Start();
            OnQuestAdvanced?.Invoke(this, currentStepIndex);
            EventBus.QuestAdvanced?.Invoke(id, currentStepIndex);
        }
    }
    
    public void Complete()
    {
        if (state != QuestState.Active)
            return;
            
        state = QuestState.Completed;
        completionTime = Time.time;
        
        // Give reward
        if (reward != null)
        {
            reward.Grant();
        }
        
        OnQuestCompleted?.Invoke(this);
        EventBus.QuestCompleted?.Invoke(id);
    }
    
    public void Fail()
    {
        if (state != QuestState.Active)
            return;
            
        state = QuestState.Failed;
        completionTime = Time.time;
        
        OnQuestFailed?.Invoke(this);
    }
    
    public void Reset()
    {
        state = QuestState.NotStarted;
        currentStepIndex = 0;
        startTime = 0f;
        completionTime = 0f;
        variables.Clear();
        
        foreach (var step in steps)
        {
            step.Reset();
        }
    }
    
    public void SetVariable(string key, object value)
    {
        variables[key] = value;
    }
    
    public T GetVariable<T>(string key, T defaultValue = default(T))
    {
        if (variables.ContainsKey(key))
        {
            try
            {
                return (T)variables[key];
            }
            catch
            {
                return defaultValue;
            }
        }
        return defaultValue;
    }
    
    public bool CheckCondition(string condition)
    {
        // Simple condition checking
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
}

[Serializable]
public class QuestStep
{
    public string id;
    public string description;
    public string objective;
    public QuestStepType type = QuestStepType.Interact;
    public string targetId;
    public int requiredCount = 1;
    public float timeLimit = 0f;
    public List<string> conditions = new List<string>();
    
    // Runtime state
    public QuestStepState state = QuestStepState.NotStarted;
    public int currentCount = 0;
    public float startTime;
    public float completionTime;
    
    // Properties
    public bool IsCompleted => state == QuestStepState.Completed;
    public bool IsActive => state == QuestStepState.Active;
    public bool IsFailed => state == QuestStepState.Failed;
    public float Progress => requiredCount > 0 ? (float)currentCount / requiredCount : 0f;
    public float TimeRemaining => timeLimit > 0 ? timeLimit - (Time.time - startTime) : 0f;
    
    public void Start()
    {
        state = QuestStepState.Active;
        currentCount = 0;
        startTime = Time.time;
    }
    
    public void Advance(int amount = 1)
    {
        if (state != QuestStepState.Active)
            return;
            
        currentCount += amount;
        
        if (currentCount >= requiredCount)
        {
            Complete();
        }
    }
    
    public void Complete()
    {
        if (state != QuestStepState.Active)
            return;
            
        state = QuestStepState.Completed;
        completionTime = Time.time;
    }
    
    public void Fail()
    {
        if (state != QuestStepState.Active)
            return;
            
        state = QuestStepState.Failed;
        completionTime = Time.time;
    }
    
    public void Reset()
    {
        state = QuestStepState.NotStarted;
        currentCount = 0;
        startTime = 0f;
        completionTime = 0f;
    }
    
    public bool CheckConditions()
    {
        foreach (string condition in conditions)
        {
            if (!CheckCondition(condition))
                return false;
        }
        return true;
    }
    
    private bool CheckCondition(string condition)
    {
        // Simple condition checking - can be expanded
        if (string.IsNullOrEmpty(condition))
            return true;
            
        return true; // Default to true for now
    }
}

[Serializable]
public class QuestReward
{
    public string itemId;
    public int experiencePoints;
    public string abilityId;
    public string cosmeticId;
    
    public void Grant()
    {
        // Grant experience
        if (experiencePoints > 0)
        {
            // TODO: Add experience system
        }
        
        // Grant ability
        if (!string.IsNullOrEmpty(abilityId))
        {
            PlayerAbilityManager.Instance?.UnlockAbility(abilityId);
        }
        
        // Grant item
        if (!string.IsNullOrEmpty(itemId))
        {
            // TODO: Add inventory system
        }
        
        // Grant cosmetic
        if (!string.IsNullOrEmpty(cosmeticId))
        {
            // TODO: Add cosmetic system
        }
    }
}

public enum QuestType
{
    Main,
    Side,
    Daily,
    Achievement
}

public enum QuestState
{
    NotStarted,
    Active,
    Completed,
    Failed
}

public enum QuestStepType
{
    Interact,
    Collect,
    Defeat,
    Reach,
    Craft,
    Custom
}

public enum QuestStepState
{
    NotStarted,
    Active,
    Completed,
    Failed
} 