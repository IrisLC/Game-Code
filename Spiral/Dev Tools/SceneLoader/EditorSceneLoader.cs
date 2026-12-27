using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EditorSceneLoader : EditorWindow
{
    [MenuItem("Tools/Scene Loader")]
    public static void GetWindow()
    {
        GetWindow<EditorSceneLoader>();
    }

    const string PathToSceneConfigs = "Assets/Editor/EditorWindows/SceneLoader/EditorSceneConfigurations.asset";
    EditorSceneConfigurations sceneConfigs;
    GameManager.LevelTypes ChosenLevelType = GameManager.LevelTypes.Office;
    bool AddTutorial = false;
    GameManager.Days StartingDay = GameManager.Days.Monday;
    Vector2 ScrollView;

    void OnEnable()
    {
        sceneConfigs = AssetDatabase.LoadAssetAtPath<EditorSceneConfigurations>(PathToSceneConfigs);
    }

    void OnGUI()
    {
        if (Application.isPlaying)
        {
            GUILayout.Label("Cannot access while in play mode.");
            return;
        }
        ScrollView = EditorGUILayout.BeginScrollView(ScrollView);
        if (position.height > 200)
        {
            EditorGUILayout.Space(30);
        }
        ChosenLevelType = (GameManager.LevelTypes)EditorGUILayout.EnumPopup("Level to load", ChosenLevelType);
        EditorGUILayout.Space(10);
        AddTutorial = GUILayout.Toggle(AddTutorial, "Add Office Intro?");
        StartingDay = (GameManager.Days)EditorGUILayout.EnumPopup("Day to Start on", StartingDay);
        EditorGUILayout.Space(20);
        if (ChosenLevelType != GameManager.LevelTypes.Null)
        {
            if (GUILayout.Button("Load level"))
            {
                LoadLevel();
            }

            if (GUILayout.Button("Ready Start Game From Level"))
            {
                ReadyStart(ChosenLevelType, AddTutorial, StartingDay);
            }
        }


        if (GUILayout.Button("Ready Start Game"))
        {
            ReadyStart();
        }

        EditorGUILayout.EndScrollView();
    }

    void LoadLevel()
    {
        for (int i = SceneManager.loadedSceneCount - 1; i > 0; i--)
        {
            EditorSceneManager.CloseScene(SceneManager.GetSceneAt(i), true);
        }
        SceneConfigurations config = sceneConfigs.Configurations[ChosenLevelType];
        HashSet<Scene> openedScenes = new();
        foreach (SceneAsset scene in config.scenes)
        {
            openedScenes.Add(EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(scene), OpenSceneMode.Additive));
        }

        if (!openedScenes.Contains(SceneManager.GetSceneAt(0)))
        {
            EditorSceneManager.CloseScene(SceneManager.GetSceneAt(0), true);
        }

        if (ChosenLevelType == GameManager.LevelTypes.Office && AddTutorial)
        {
            EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(sceneConfigs.OfficeIntro), OpenSceneMode.Additive);
        }
    }

    void ReadyStart(GameManager.LevelTypes chosenLevelType = GameManager.LevelTypes.MainMenu,
            bool addTutorial = false, GameManager.Days startingDay = GameManager.Days.Monday)
    {
        EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(sceneConfigs.AlwaysActive), OpenSceneMode.Single);
        SetValues(chosenLevelType, addTutorial, startingDay);
        Debug.Log("Ready to Start");
    }

    void SetValues(GameManager.LevelTypes chosenLevelType = GameManager.LevelTypes.MainMenu,
            bool addTutorial = false, GameManager.Days startingDay = GameManager.Days.Monday)
    {
        GameManager gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        SerializedObject SerializedGameManager = new(gameManager);
        SerializedGameManager.FindProperty("StartingLevelType").enumValueIndex = (int)chosenLevelType;
        SerializedGameManager.FindProperty("testPlayTutorial").boolValue = addTutorial;
        SerializedGameManager.FindProperty("StartingDay").enumValueIndex = (int)startingDay;
        SerializedGameManager.ApplyModifiedProperties();
    }
}
