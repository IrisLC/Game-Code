using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "EditorSceneConfigurations", menuName = "Scriptable Objects/EditorSceneConfigurations")]
public class EditorSceneConfigurations : ScriptableObject
{
    [SerializeField] public Dictionary<GameManager.LevelTypes, SceneConfigurations> Configurations;
    [SerializeField] public SceneAsset AlwaysActive;
    [SerializeField] public SceneAsset OfficeIntro;
}
