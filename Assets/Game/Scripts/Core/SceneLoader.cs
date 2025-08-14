using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("Loading Screen")]
    public GameObject loadingScreen;
    public UnityEngine.UI.Slider progressBar;
    public TMPro.TextMeshProUGUI progressText;
    
    [Header("Scene Transitions")]
    public float minimumLoadTime = 1f;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private bool isLoading = false;
    
    private void Start()
    {
        if (loadingScreen != null)
            loadingScreen.SetActive(false);
    }
    
    public void LoadSceneAsync(string sceneName)
    {
        if (!isLoading)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName));
        }
    }
    
    public void LoadSceneAsync(int sceneIndex)
    {
        if (!isLoading)
        {
            StartCoroutine(LoadSceneCoroutine(sceneIndex));
        }
    }
    
    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        isLoading = true;
        
        // Show loading screen
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
            if (progressBar != null)
                progressBar.value = 0f;
            if (progressText != null)
                progressText.text = "Loading...";
        }
        
        // Notify scene loading
        EventBus.SceneLoading?.Invoke(sceneName);
        
        // Start loading the scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;
        
        float startTime = Time.time;
        float progress = 0f;
        
        // Update progress bar
        while (asyncLoad.progress < 0.9f)
        {
            progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            
            if (progressBar != null)
                progressBar.value = progress;
            if (progressText != null)
                progressText.text = $"Loading... {(progress * 100):F0}%";
                
            yield return null;
        }
        
        // Ensure minimum load time
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }
        
        // Complete loading
        if (progressBar != null)
            progressBar.value = 1f;
        if (progressText != null)
            progressText.text = "Ready!";
            
        yield return new WaitForSeconds(0.5f);
        
        // Allow scene activation
        asyncLoad.allowSceneActivation = true;
        
        // Wait for scene to fully load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        // Hide loading screen
        if (loadingScreen != null)
            loadingScreen.SetActive(false);
            
        // Notify scene loaded
        EventBus.SceneLoaded?.Invoke(sceneName);
        
        // Notify GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.OnSceneLoaded();
            
        isLoading = false;
    }
    
    private IEnumerator LoadSceneCoroutine(int sceneIndex)
    {
        isLoading = true;
        
        // Show loading screen
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
            if (progressBar != null)
                progressBar.value = 0f;
            if (progressText != null)
                progressText.text = "Loading...";
        }
        
        // Notify scene loading
        string sceneName = SceneManager.GetSceneByBuildIndex(sceneIndex).name;
        EventBus.SceneLoading?.Invoke(sceneName);
        
        // Start loading the scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
        asyncLoad.allowSceneActivation = false;
        
        float startTime = Time.time;
        float progress = 0f;
        
        // Update progress bar
        while (asyncLoad.progress < 0.9f)
        {
            progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            
            if (progressBar != null)
                progressBar.value = progress;
            if (progressText != null)
                progressText.text = $"Loading... {(progress * 100):F0}%";
                
            yield return null;
        }
        
        // Ensure minimum load time
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }
        
        // Complete loading
        if (progressBar != null)
            progressBar.value = 1f;
        if (progressText != null)
            progressText.text = "Ready!";
            
        yield return new WaitForSeconds(0.5f);
        
        // Allow scene activation
        asyncLoad.allowSceneActivation = true;
        
        // Wait for scene to fully load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        // Hide loading screen
        if (loadingScreen != null)
            loadingScreen.SetActive(false);
            
        // Notify scene loaded
        EventBus.SceneLoaded?.Invoke(sceneName);
        
        // Notify GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.OnSceneLoaded();
            
        isLoading = false;
    }
    
    public void ReloadCurrentScene()
    {
        LoadSceneAsync(SceneManager.GetActiveScene().name);
    }
    
    public void LoadMainMenu()
    {
        LoadSceneAsync("MainMenu");
    }
    
    public void LoadVillageHub()
    {
        LoadSceneAsync("VillageHub");
    }
    
    public void LoadRealm(string realmName)
    {
        LoadSceneAsync($"Realm_{realmName}");
    }
    
    public void LoadCredits()
    {
        LoadSceneAsync("Credits");
    }
} 