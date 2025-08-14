using System;

public static class EventBus
{
    // Quest Events
    public static Action<string> QuestStarted;
    public static Action<string, int> QuestAdvanced;
    public static Action<string> QuestCompleted;
    
    // Realm Events
    public static Action<string> RealmChosen;
    public static Action<string> RealmEntered;
    
    // Player Events
    public static Action<PlayerAbilityBase> AbilityUnlocked;
    public static Action<string> AbilityUsed;
    
    // Interaction Events
    public static Action<IInteractable> InteractableEntered;
    public static Action<IInteractable> InteractableExited;
    public static Action<IInteractable> Interacted;
    
    // World Events
    public static Action<string> BrazierLit;
    public static Action<string> BrambleBurned;
    public static Action<string> PortalActivated;
    
    // UI Events
    public static Action<string> DialogStarted;
    public static Action DialogEnded;
    public static Action<string> ShowPrompt;
    public static Action HidePrompt;
    
    // Save Events
    public static Action GameSaved;
    public static Action GameLoaded;
    
    // Scene Events
    public static Action<string> SceneLoading;
    public static Action<string> SceneLoaded;
    
    // Audio Events
    public static Action<string> PlaySFX;
    public static Action<string> PlayMusic;
    public static Action StopMusic;
    
    // Utility method to clear all events (useful for scene transitions)
    public static void ClearAllEvents()
    {
        QuestStarted = null;
        QuestAdvanced = null;
        QuestCompleted = null;
        RealmChosen = null;
        RealmEntered = null;
        AbilityUnlocked = null;
        AbilityUsed = null;
        InteractableEntered = null;
        InteractableExited = null;
        Interacted = null;
        BrazierLit = null;
        BrambleBurned = null;
        PortalActivated = null;
        DialogStarted = null;
        DialogEnded = null;
        ShowPrompt = null;
        HidePrompt = null;
        GameSaved = null;
        GameLoaded = null;
        SceneLoading = null;
        SceneLoaded = null;
        PlaySFX = null;
        PlayMusic = null;
        StopMusic = null;
    }
} 