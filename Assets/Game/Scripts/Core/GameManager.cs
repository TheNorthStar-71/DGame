using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game State")]
    public string chosenRealm = "None";
    public bool isPaused = false;
    public bool isLoading = false;
    
    [Header("Systems")]
    public SaveSystem saveSystem;
    public SceneLoader sceneLoader;
    public InputManager inputManager;
    
    [Header("UI References")]
    public GameObject pauseMenu;
    public GameObject loadingScreen;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSystems();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Load saved game if exists, otherwise start new game
        if (saveSystem.HasSaveGame())
        {
            LoadGame();
        }
        else
        {
            StartNewGame();
        }
    }
    
    private void InitializeSystems()
    {
        // Initialize save system
        if (saveSystem == null)
            saveSystem = GetComponent<SaveSystem>();
            
        // Initialize scene loader
        if (sceneLoader == null)
            sceneLoader = GetComponent<SceneLoader>();
            
        // Initialize input manager
        if (inputManager == null)
            inputManager = GetComponent<InputManager>();
    }
    
    public void StartNewGame()
    {
        chosenRealm = "None";
        isLoading = true;
        sceneLoader.LoadSceneAsync("MainMenu");
    }
    
    public void LoadGame()
    {
        isLoading = true;
        SaveData saveData = saveSystem.LoadGame();
        if (saveData != null)
        {
            chosenRealm = saveData.chosenRealm;
            sceneLoader.LoadSceneAsync(saveData.currentScene);
        }
        else
        {
            StartNewGame();
        }
    }
    
    public void SaveGame()
    {
        saveSystem.SaveGame();
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pauseMenu != null)
            pauseMenu.SetActive(true);
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }
    
    public void QuitGame()
    {
        SaveGame();
        Application.Quit();
    }
    
    public void SetChosenRealm(string realm)
    {
        chosenRealm = realm;
        SaveGame();
        EventBus.RealmChosen?.Invoke(realm);
    }
    
    public void OnSceneLoaded()
    {
        isLoading = false;
        if (loadingScreen != null)
            loadingScreen.SetActive(false);
    }
} 