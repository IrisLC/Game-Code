using System.Collections.Generic;
using UnityEngine;


#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "SceneConfigurations", menuName = "Scriptable Objects/SceneConfigurations")]
public class SceneConfigurations : ScriptableObject, ISerializationCallbackReceiver
{
    public GameManager.LevelTypes SceneType;
    [HideInInspector] public List<string> SceneNames;
    [HideInInspector] public string ActiveScene = "";
#if UNITY_EDITOR
    [SerializeField] internal List<SceneAsset> scenes;
    [SerializeField] internal SceneAsset activeScene;
#endif

    // void OnValidate()
    // {
    //     foreach (string name in SceneNames)
    //     {
    //         //Debug.Log(name);
    //     }
    // }

    public void OnAfterDeserialize()
    {
    }

    public void OnBeforeSerialize()
    {
#if UNITY_EDITOR
        SceneNames.Clear();
        if (activeScene != null)
        {
            if (!scenes.Contains(activeScene))
            {
                scenes.Add(activeScene);
            }

            ActiveScene = activeScene.name;
        }

        foreach (SceneAsset scene in scenes)
        {
            if (scene != null && scene.name != "")
            {
                SceneNames.Add(scene.name);
            }
        }
#endif
    }
}
