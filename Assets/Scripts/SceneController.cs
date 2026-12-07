using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void NextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        if (sceneCount == 0)
        {
            Debug.LogError("No scenes have been added to the Build Settings.");
            return;
        }

        int nextIndex = currentIndex + 1;

        // If this is the final scene, return to the first scene.
        if (nextIndex >= sceneCount)
        {
            nextIndex = 0;
        }

        Debug.Log("Loading scene with build index: " + nextIndex);

        SceneManager.LoadSceneAsync(nextIndex);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }
}