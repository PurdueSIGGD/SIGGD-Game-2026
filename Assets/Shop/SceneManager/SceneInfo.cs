using UnityEngine;

[CreateAssetMenu(fileName = "SceneInfo", menuName = "Scriptable Objects/SceneInfo")]
public class SceneInfo : ScriptableObject
{
    [SerializeField] private Object sceneAsset;
    [SerializeField] private string sceneName = "";
    public string SceneName => sceneName;
    private void OnValidate()
    {
    #if UNITY_EDITOR
            if (sceneAsset is UnityEditor.SceneAsset)
            {
                sceneName = sceneAsset.name;
            }
    #endif
    }
}

