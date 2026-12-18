using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : SerializedMonoBehaviour
{
    public enum GameScenes {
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


    [OdinSerialize] Dictionary<GameScenes, SceneInfo> sceneList;



    public void LoadScene(GameScenes sceneType) 
    {
        if (sceneList.TryGetValue(sceneType, out SceneInfo scene))
        {
            SceneManager.LoadScene(scene.SceneName);
            PlaySceneMusic(sceneType);
        }
        else
        {
            Debug.LogError("Scene not found!");
        }
    }

    // Boss scenes start their own track from GenericBoss (BossData.BossSoundTrack).
    private void PlaySceneMusic(GameScenes sceneType)
    {
        switch (sceneType)
        {
            case GameScenes.MainMenu:
                AudioManager.PlayTrack(AudioEvents.Music.Misc_Music.MainMenu_Music);
                break;
            case GameScenes.Shop:
                AudioManager.PlayTrack(AudioEvents.Music.Misc_Music.Shop_Music);
                break;
        }
    }
}
