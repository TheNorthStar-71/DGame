using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

[Serializable]
public class SaveData
{
    public string chosenRealm = "None";
    public string activeQuestId = "";
    public Dictionary<string, int> questSteps = new Dictionary<string, int>();
    public Vector3Serializable playerPosition = new Vector3Serializable();
    public string currentScene = "MainMenu";
    public List<string> unlockedAbilities = new List<string>();
    public List<string> completedQuests = new List<string>();
    public Dictionary<string, bool> collectibles = new Dictionary<string, bool>();
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public float mouseSensitivity = 1f;
}

[Serializable]
public class Vector3Serializable
{
    public float x, y, z;
    
    public Vector3Serializable() { }
    
    public Vector3Serializable(Vector3 vector)
    {
        x = vector.x;
        y = vector.y;
        z = vector.z;
    }
    
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}

public class SaveSystem : MonoBehaviour
{
    private string savePath;
    private SaveData currentSaveData;
    
    private void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        currentSaveData = new SaveData();
    }
    
    public void SaveGame()
    {
        try
        {
            // Update save data with current game state
            UpdateSaveData();
            
            // Serialize to JSON
            string json = JsonUtility.ToJson(currentSaveData, true);
            
            // Write to file
            File.WriteAllText(savePath, json);
            
            Debug.Log($"Game saved to: {savePath}");
            EventBus.GameSaved?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save game: {e.Message}");
        }
    }
    
    public SaveData LoadGame()
    {
        try
        {
            if (!File.Exists(savePath))
            {
                Debug.Log("No save file found");
                return null;
            }
            
            string json = File.ReadAllText(savePath);
            currentSaveData = JsonUtility.FromJson<SaveData>(json);
            
            Debug.Log($"Game loaded from: {savePath}");
            EventBus.GameLoaded?.Invoke();
            
            return currentSaveData;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load game: {e.Message}");
            return null;
        }
    }
    
    public bool HasSaveGame()
    {
        return File.Exists(savePath);
    }
    
    public void DeleteSaveGame()
    {
        try
        {
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Debug.Log("Save game deleted");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to delete save game: {e.Message}");
        }
    }
    
    private void UpdateSaveData()
    {
        // Update from GameManager
        if (GameManager.Instance != null)
        {
            currentSaveData.chosenRealm = GameManager.Instance.chosenRealm;
            currentSaveData.currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        }
        
        // Update from QuestManager
        if (QuestManager.Instance != null)
        {
            currentSaveData.activeQuestId = QuestManager.Instance.GetActiveQuestId();
            currentSaveData.questSteps = QuestManager.Instance.GetQuestSteps();
            currentSaveData.completedQuests = QuestManager.Instance.GetCompletedQuests();
        }
        
        // Update from PlayerController
        if (PlayerController.Instance != null)
        {
            currentSaveData.playerPosition = new Vector3Serializable(PlayerController.Instance.transform.position);
        }
        
        // Update from PlayerAbilityManager
        if (PlayerAbilityManager.Instance != null)
        {
            currentSaveData.unlockedAbilities = PlayerAbilityManager.Instance.GetUnlockedAbilities();
        }
    }
    
    public void SetQuestStep(string questId, int step)
    {
        currentSaveData.questSteps[questId] = step;
    }
    
    public void CompleteQuest(string questId)
    {
        if (!currentSaveData.completedQuests.Contains(questId))
        {
            currentSaveData.completedQuests.Add(questId);
        }
    }
    
    public void UnlockAbility(string abilityId)
    {
        if (!currentSaveData.unlockedAbilities.Contains(abilityId))
        {
            currentSaveData.unlockedAbilities.Add(abilityId);
        }
    }
    
    public void SetCollectible(string collectibleId, bool collected)
    {
        currentSaveData.collectibles[collectibleId] = collected;
    }
    
    public bool IsCollectibleCollected(string collectibleId)
    {
        return currentSaveData.collectibles.ContainsKey(collectibleId) && currentSaveData.collectibles[collectibleId];
    }
    
    public void SetAudioSettings(float musicVolume, float sfxVolume)
    {
        currentSaveData.musicVolume = musicVolume;
        currentSaveData.sfxVolume = sfxVolume;
    }
    
    public void SetMouseSensitivity(float sensitivity)
    {
        currentSaveData.mouseSensitivity = sensitivity;
    }
} 