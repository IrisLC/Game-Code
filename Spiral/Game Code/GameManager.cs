using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    /// <summary>
    /// The active gameManager instance, exists for singleton
    /// </summary>
    static GameManager Instance;
    /// <summary>
    /// The OfficeManager instance the game is working with
    /// </summary>
    public static OfficeManager officeManager;

    public bool hasFinishedTutorial;

    //Scenes
    #region 
    /// <summary>
    /// The possible levels that could be active
    /// </summary>
    public enum LevelTypes { Null, MainMenu, Office, Spiral, Home, Tutorial, Credits }
    /// <summary>
    /// The level we are currently in
    /// </summary>
    public static LevelTypes CurrentLevelType = LevelTypes.MainMenu;



    [SerializeField] SingleSceneReferences singleSceneReferences;
    static SingleSceneReferences SingleSceneReference;
    [SerializeField] List<SceneConfigurations> configurationsList = new();
    static Dictionary<LevelTypes, SceneConfigurations> Configurations = new();

    /// <summary>
    /// The modifiers for each day in the office
    /// </summary>
    [SerializeField] List<DayModifierObject> dayModifiers;
    /// <summary>
    /// If the pause screen should be accessible in the current level
    /// </summary>
    bool ShouldHavePauseScreen;
    static bool isEnteringOfficeFromSpiral;
    /// <summary>
    /// The name of the scene in the current level that should be set to be the active scene type
    /// </summary>
    static string ActiveScene;
    /// <summary>
    /// Should we play the office intro sequence
    /// </summary>
    static bool shouldPlayTutorial;
    /// <summary>
    /// The AsyncOperations generated when loading a batch of scenes asynchronously. Used to control when scenes load in relation to one another.
    /// </summary>
    static LinkedList<AsyncOperation> AsyncScenesBeingLoaded = new();
    /// <summary>
    /// The coroutine running WaitForAsyncScenesToLoad()
    /// </summary>
    static Coroutine AsyncLoadWait;
    /// <summary>
    /// The names of the scenes being loaded in an async batch.
    /// </summary>
    static HashSet<string> SceneNamesBeingLoaded = new();
    #endregion
    /// <summary>
    /// Whether or not the player made it to the goal of the maze they were in
    /// </summary>
    public bool SucceededMaze;
    // Inputs
    #region 
    /// <summary>
    /// If the playerInput variable has been successfully created
    /// </summary>
    public static bool PlayerInputInitialized { get; private set; }
    /// <summary>
    /// The PlayerInput object for the game
    /// </summary>
    static PlayerInput playerInput;
    /// <summary>
    /// The OfficePlayerActions found in playerInput 
    /// </summary>
    public static PlayerInput.OfficePlayerActions OfficeInputs { get; private set; }
    /// <summary>
    /// The AnxietyPLayerActions found in playerInput 
    /// </summary>
    public static PlayerInput.AnxietyPlayerActions AnxietyInputs { get; private set; }
    #endregion

    public enum Days { Null = 0, Monday = 1, Tuesday = 2, Wednesday = 3, Thursday = 4, Friday = 5 }
    public static Days CurrentDay { get; private set; } = Days.Monday;

    /// <summary>
    /// The day of the week to start the game in
    /// </summary>
    [Header("Testing Data")]
    [SerializeField] Days StartingDay;
    /// <summary>
    /// The level type to start the game as
    /// </summary>
    [SerializeField] LevelTypes StartingLevelType;
    [SerializeField] int TotalNumberOfDays = 2;
    /// <summary>
    /// Should we make sure the office intro sequence plays
    /// </summary>
    [SerializeField] bool testPlayTutorial;
    /// <summary>
    /// If we are starting the game with a test configuration
    /// </summary>
    static bool isTestLoading;

#if UNITY_EDITOR
    /// <summary>
    /// If Debug.Log commands should be called, modified with DebugCommands
    /// </summary>
    internal static bool isDebugging;
#endif

    void Awake()
    {
        //Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ServiceLocator<GameManager>.ProvideService(this);

        SceneManager.sceneLoaded += OnSceneLoad;
        SingleSceneReference = singleSceneReferences;
        Assert.IsTrue(SceneManager.GetSceneByBuildIndex(0).name == SingleSceneReference.AlwaysActive,
            "The scene Always Active must be at build index 0");

        SetupScenes();
        LoadLevelType(CurrentLevelType);
        SetupInputs();
    }

    void SetupScenes()
    {
        foreach (SceneConfigurations configuration in configurationsList)
        {
            Configurations.Add(configuration.SceneType, configuration);
        }

#if UNITY_EDITOR
        // So in testing we can set base values and start at different scenes and on different days
        if (StartingLevelType != LevelTypes.Null)
        {
            CurrentLevelType = StartingLevelType;
            isTestLoading = true;
        }

        if (StartingDay != Days.Null)
        {
            CurrentDay = StartingDay;
            isTestLoading = true;
        }

        shouldPlayTutorial = testPlayTutorial;
#endif
    }

    public static void SetupInputs()
    {
        if (!PlayerInputInitialized)
        {
            // Set up PlayerInputs
            playerInput = new PlayerInput();
            OfficeInputs = playerInput.OfficePlayer;
            AnxietyInputs = playerInput.AnxietyPlayer;
            PlayerInputInitialized = true;
        }
    }

    void OnEnable()
    {
        OfficeInputs.Enable();
        AnxietyInputs.Enable();
    }

    /// <summary>
    /// Handles loading all the scenes that are part of a given level type based on the Scene Configurations
    /// </summary>
    /// <param name="levelType"></param>
    public static void LoadLevelType(LevelTypes levelType)
    {
        // If this is called telling us to go to the same level type as we are already in, don't do anything
        if ((levelType == LevelTypes.Null || (CurrentLevelType == levelType && levelType != LevelTypes.MainMenu))
                && !isTestLoading)
        {
            return;
        }
        isTestLoading = false;
        // the levelType we came from
        LevelTypes oldLevelType = CurrentLevelType;
        CurrentLevelType = levelType;

        switch (levelType)
        {
            case LevelTypes.MainMenu:
                // Other stuff may need to be done when we implement a "return to main menu" button
                if (oldLevelType == LevelTypes.Credits)
                {
                    ResetData();
                    UnloadAllScenes(true);
                    LoadScene(SingleSceneReference.AlwaysActive);
                    return; // When AlwaysActive loads a new GameManager will be created, and it will load the main menu
                }
                LoadSingleScene(SingleSceneReference.MainMenu);

                return;

            case LevelTypes.Tutorial:
                LoadSingleScene(SingleSceneReference.Elevator);
                return;

            case LevelTypes.Credits:
                LoadSingleScene(SingleSceneReference.Credits);
                return;

            case LevelTypes.Office:
                if (oldLevelType == LevelTypes.Tutorial)
                {
                    shouldPlayTutorial = true;
                }

                isEnteringOfficeFromSpiral = oldLevelType == LevelTypes.Spiral;

                if (CurrentDay == Days.Friday || (int)CurrentDay == Instance.TotalNumberOfDays)
                {
                    UnloadAllScenes();
                    LoadScene(SingleSceneReference.Credits);
                    return;
                }
                goto case LevelTypes.Home; // C# refuses to allow fall through if preceding block has code
            case LevelTypes.Home:
            case LevelTypes.Spiral:
                LoadConfiguration(Configurations[levelType]);
                return;

        }
    }

    /// <summary>
    /// Load a series of scene based off of a provided level configuration
    /// </summary>
    static void LoadConfiguration(SceneConfigurations configuration)
    {
        HashSet<string> ActiveScenes = new();

        // Unload all scenes no longer needed
        for (int i = 0; i < SceneManager.sceneCount; ++i)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (scene.name != SingleSceneReference.AlwaysActive && !configuration.SceneNames.Contains(scene.name))
            {
                SceneManager.UnloadSceneAsync(scene.name);
            }
            else
            {
                ActiveScenes.Add(scene.name);
            }
        }

        List<string> ScenesToLoad = new();

        // Load all scenes not currently loaded
        foreach (string scene in configuration.SceneNames)
        {
            if (!ActiveScenes.Contains(scene) && scene != "")
            {
                ScenesToLoad.Add(scene);
            }
        }

        if (configuration.SceneType == LevelTypes.Office && shouldPlayTutorial)
        {
            ScenesToLoad.Add(SingleSceneReference.OfficeIntro);
        }

        LoadSceneBatchAsync(ScenesToLoad);
        ActiveScene = configuration.ActiveScene;
    }

    /// <summary>
    /// Loads a scene based off of the given parameters.
    /// </summary>
    /// <param name="name">The name of the scene to load</param>
    /// <param name="mode">whether to load the scene with LoadSceneMode.Single or as LoadSceneMode.Additive. 
    ///     Default is Single.</param>
    /// <param name="isAsync">Whether or not to load the scene asynchronously. Default is false.</param>
    /// <returns>The AsyncOperation generated by loading a scene asynchronously. 
    ///     If the scene is not loaded asynchronously will return null.</returns>
    static AsyncOperation LoadScene(string name, LoadSceneMode mode = LoadSceneMode.Single, bool isAsync = false)
    {

        if (isAsync)
        {
            return SceneManager.LoadSceneAsync(name, mode);
        }
        else
        {
            SceneManager.LoadScene(name, mode);
            return null;
        }
    }

    /// <summary>
    /// Loads a batch of scenes asynchronously and readies them to load as soon to one another as possible, 
    ///     and for all Start functions in the scene to be called together.
    /// </summary>
    /// <param name="scenes">The names of the scenes to load</param>
    static void LoadSceneBatchAsync(List<string> scenes)
    {
        // TODO: Add Loading Screen
        foreach (string scene in scenes)
        {
            if (scene == "")
            {
                continue;
            }
            AsyncOperation op = LoadScene(scene, LoadSceneMode.Additive, true);
            op.allowSceneActivation = false; // Scene load will stop at 90%
            AsyncScenesBeingLoaded.AddFirst(op);
            SceneNamesBeingLoaded.Add(scene);
        }

        // If we are already 
        if (AsyncLoadWait != null)
        {
            Debug.LogWarning("Trying to load a batch of scenes before an old batch has finished processing");
            Instance.StopCoroutine(AsyncLoadWait);
        }

        AsyncLoadWait = Instance.StartCoroutine(WaitForAsyncScenesToLoad());
    }

    /// <summary>
    /// Loads the batch of scenes in AsyncScenesBeingLoaded together. 
    ///     Does not let any of the scenes finish loading until all of them are near at 90% done. 
    ///     Additionally, once all scenes are finished loading, will enable all the root objects 
    ///     so that no scripts in the scenes being loaded will have their start called until 
    ///     after every script's Awake has been called.
    /// </summary>
    static IEnumerator WaitForAsyncScenesToLoad()
    {
        bool isDone = false;

        // wait for all scenes to reach 90% load completion
        while (!isDone)
        {
            isDone = true;

            foreach (AsyncOperation op in AsyncScenesBeingLoaded)
            {
                if (op.progress < 0.9f)
                {
                    isDone = false;
                    break;
                }
            }
            yield return null;
        }
        // Allow all scenes to finish loading
        foreach (AsyncOperation op in AsyncScenesBeingLoaded)
        {
            op.allowSceneActivation = true;
        }

        isDone = false;

        // Wait for all scenes to finish loading
        while (!isDone)
        {
            isDone = true;

            foreach (AsyncOperation op in AsyncScenesBeingLoaded.Reverse())
            {
                if (op.isDone)
                {
                    AsyncScenesBeingLoaded.Remove(op);
                }
                else
                {
                    isDone = false;
                    break;
                }
            }
            yield return null;
        }

        AsyncLoadWait = null;

        foreach (string sceneName in SceneNamesBeingLoaded.Reverse())
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            foreach (GameObject rootObject in scene.GetRootGameObjects())
            {
                rootObject.SetActive(true);
            }
            SceneNamesBeingLoaded.Remove(sceneName);
        }

        if (CurrentLevelType == LevelTypes.Office)
        {
            Instance.OnEnteringOffice();
        }

        // TODO: Takeaway loading screen

    }

    /// <summary>
    /// Loads a level that should consist of the AlwaysActive scene and one additional scene.
    /// </summary>
    /// <param name="sceneName">The scene to be loaded in addition to AlwaysActive</param>
    static void LoadSingleScene(string sceneName)
    {
        UnloadAllScenes();
        ActiveScene = sceneName;
        LoadScene(sceneName, LoadSceneMode.Additive);
    }

    /// <summary>
    /// Unloads all currently loaded scenes.
    /// </summary>
    /// <param name="shouldUnloadAlwaysActive">true iff we should also unload the AlwaysActive scene. 
    ///     Should only be true when restarting the game.</param>
    static void UnloadAllScenes(bool shouldUnloadAlwaysActive = false)
    {
        AsyncScenesBeingLoaded.Clear();
        for (int i = 0; i < SceneManager.sceneCount; ++i)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (shouldUnloadAlwaysActive || scene.name != SingleSceneReference.AlwaysActive)
            {
                SceneManager.UnloadSceneAsync(scene.name);
            }
        }
    }

    /// <summary>
    /// Called when a new scene is loaded
    /// </summary>
    /// <param name="scene">The scene that was just loaded</param>
    /// <param name="mode">Whether the load was additive or a solo scene</param>
    void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == ActiveScene)
        {
            SceneManager.SetActiveScene(scene);
        }

        // If this scene is being loaded as part of an async batch then disable all the root objects so Start is not called yet.
        if (mode == LoadSceneMode.Additive && SceneNamesBeingLoaded.Contains(scene.name)
            && scene.name != SingleSceneReference.AlwaysActive)
        {
            foreach (GameObject rootObject in scene.GetRootGameObjects())
            {
                rootObject.SetActive(false);
            }
        }

    }

    /// <summary>
    /// Handles how to enter an office scene depending on if we came from a maze scene, are just starting the game, or neither.
    /// </summary>
    void OnEnteringOffice()
    {
        // If we came from the maze, resume the office day, otherwise start a new day
        if (isEnteringOfficeFromSpiral)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;

            if (officeManager)
            {
                officeManager.enabled = true;
                officeManager.ResumeDay();
            }

        }
        else
        {
            if (officeManager == null)
            {
                officeManager = ServiceLocator<OfficeManager>.GetService();
                officeManager.gameObject.SetActive(true);
            }
            else
            {
                CurrentDay++;
                officeManager.StartDay();
            }

            GORegistry.GetObject(GORegistry.KnownKeys.DayText)
                .GetComponent<TextMeshProUGUI>().SetText(CurrentDay.ToString());
            Canvas.ForceUpdateCanvases();
            shouldPlayTutorial = false;
        }
    }

    public void SetDailyModifiers()
    {
        DailyModifiers modifiers = ServiceLocator<DailyModifiers>.GetService();
        modifiers.ModifiersSO = dayModifiers[(int)CurrentDay - 1];
        modifiers.SetupModifiers();
    }

    void OnDestroy()
    {
        // Resets static variables
        if (Instance == this)
        {
            Instance = null;
            officeManager = null;
            OfficeInputs.Disable();
            AnxietyInputs.Disable();
            PlayerInputInitialized = false;
            CurrentDay = Days.Null;
            OfficeIntro.ResetIntroStatus();
#if UNITY_EDITOR
            // If we are working in the unity editor, erase the saved story file so that save data is not carried over between play sessions
            DialogueManager.EraseSavedStory();
#endif
        }
    }

    /// <summary>
    /// Starts a new game
    /// </summary>
    public static void StartGame()
    {
#if UNITY_EDITOR
        if (isDebugging) Debug.Log("Start Game");
#endif
        LoadLevelType(LevelTypes.Tutorial);
    }

    /// <summary>
    /// Destroys all DontDestroyOnLoad objects and loads the Main menu
    /// </summary>
    public static void ResetGame()
    {
        LoadLevelType(LevelTypes.MainMenu);
    }

    public static void ResetData()
    {
        foreach (GameObject go in Instance.gameObject.scene.GetRootGameObjects().Reverse())
        {
            Destroy(go);
        }
        PercentNotifyReceiver<IncomingEmailData>.ResetData();
        PercentNotifyReceiver<CoworkerSpawnData>.ResetData();
        DialogueManager.EraseSavedStory();
    }

    /// <summary>
    /// Exits the game
    /// </summary>
    public static void QuitGame()
    {
#if UNITY_EDITOR
        if (isDebugging) Debug.Log("Exit");
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
