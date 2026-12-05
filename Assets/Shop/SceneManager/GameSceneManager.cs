using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : SerializedMonoBehaviour
{
    public enum gameScenes {
        MainMenu,
        BossOne,
        BossTwo,
        BossThree,
        DeathScreen,
        ResultsScreen,
        Shop
    }

    //singleton code
    public static GameSceneManager Instance { get; private set; }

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


    [OdinSerialize] Dictionary<gameScenes, SceneInfo> sceneList;



    public void LoadScene(gameScenes sceneType) 
    {
        if (sceneList.TryGetValue(sceneType, out SceneInfo scene))
        {
            SceneManager.LoadScene(scene.SceneName);
        }
        else
        {
            Debug.LogError("Scene not found!");
        }
    }

    /// <summary>
    /// Restarts the current scene
    /// </summary>
    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
