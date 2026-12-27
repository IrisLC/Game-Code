using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;


public class OfficeManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance
    /// </summary>
    static OfficeManager Instance;
    static GameManager gameManager;

    public TaskManager TaskManager { get => taskManager; }
    [SerializeReference] public TaskManager taskManager;
    public StressManager StressManager { get => stressManager; }
    [SerializeReference] StressManager stressManager;

    /// <summary>
    /// If the office level is the level being actively played
    /// </summary>
    public static bool IsOfficePlaying { get; private set; }

    public static List<IncomingEmailData> ReceivedEmails = new();

    [Header("Time")]
    /// <summary>
    /// How far through the office day we currently are, 0-100%
    /// </summary>
    public float percentageDone;
    /// <summary>
    /// The timer that dictates the length of the day in the office. 
    /// Starts at max and goes down to 0, at which point the day ends.
    /// </summary>
    public static CountdownTimer TimeLeftInDay;

    /// <summary>
    /// The set of values that, when percentageDone hits those values, a notify event will be fired.
    ///     Only includes those that have not been hit yet.
    /// </summary>
    static SortedSet<float> percentNotifiesList = new();
    public delegate void PercentNotifyType(float percent);
    /// <summary>
    /// The event fired when percentageDone hits a requested value, also sends the value that was requested.
    /// </summary>
    public static event PercentNotifyType PercentNotify;

    /*Day Phase Events*/

    /// <summary>
    /// Event called when starting a day in the office
    /// </summary>
    public static event Action OnDayStart;
    /// <summary>
    /// Event called when about to enter an Anxiety Scene from the office
    /// </summary>
    public static event Action OnDayPaused;

    /// <summary>
    /// Event called when returning from Anxiety Scene for methods that need to know if the player succeeded.
    /// 
    /// Bool is true iff the player succeeded the maze.
    /// </summary>
    public static event Action<bool> OnDayResumeWithCompleted;
    /// <summary>
    /// Event called when returning from Anxiety Scene for methods that don't care about success.
    /// </summary>
    public static event Action OnDayResume;
    /// <summary>
    /// Event called when starting a day in the office
    /// </summary>
    public static event Action OnDayEnd;

    /// <summary>
    /// Stops entering the spiral
    /// </summary>
    public static bool BlockSpiralEnter;
    public static bool SpiralWasBlocked;

    public static bool IsInIntro;
    public GameObject buttonPrefab;
    bool justCreated = true;

    public DayModifierObject dayMod;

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
        // Assign this as the OfficeManager that all other scripts will reference
        ServiceLocator<OfficeManager>.ProvideService(this);

        if (taskManager == null)
        {
            taskManager = new TaskManager(this);
        }
        if (stressManager == null)
        {
            stressManager = new StressManager(this);
        }
        if (dayMod != null)
        {
            ServiceLocator<DailyModifiers>.GetService().ModifiersSO = dayMod;
        }

        ReceivedEmails = new();
        GameSaveManager.LoadInboxData(true);
        IncomingEmailSender.EmailSent += OnReceiveEmail;
    }

    void OnEnable()
    {
        ATask.OnTaskFinish += OnTaskComplete;
        // Ensures we aren't assigning an event call before we create the timer
        if (TimeLeftInDay != null)
        {
            TimeLeftInDay.OnTimerStop += EndDay;
        }

        if (justCreated)
        {
            justCreated = false;
            if (!(GameManager.IsLoadingGame && GameManager.CurrentLevelType == GameManager.LevelTypes.Home))
            {
                gameObject.SetActive(false);
            }
        }
    }

    void Start()
    {
        gameManager = ServiceLocator<GameManager>.GetService();
        gameManager.SetDailyModifiers();

        // Only once per game will we not have the timer instantiated,
        if (TimeLeftInDay == null)
        {
            // Timer must be created in start, otherwise risk OfficeRefs.dailyModifiers not being created yet
            TimeLeftInDay = new CountdownTimer(GameManager.GameModifiers.LengthOfDay);
            TimeLeftInDay.OnTimerStop += EndDay;
        }

        if (GameManager.IsLoadingGame && GameManager.CurrentLevelType == GameManager.LevelTypes.Home)
        {
            gameManager.SetDailyModifiers();
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            DailyModifiers modifiers = ServiceLocator<DailyModifiers>.GetService();
            taskManager.DaySetup();
            IsOfficePlaying = false;
            return;
        }

        if (!IsOfficePlaying && !IsInIntro)
        {
            StartDay();
        }
        else if (IsInIntro)
        {
            TimeLeftInDay.Time = TimeLeftInDay.InitialTime;
            helperTime();
        }
    }

    void Update()
    {
        // if we aren't playing in the office then we don't need the any further calls.
        if (!IsOfficePlaying) return;

        // progress the timer.
        TimeLeftInDay.Tick(Time.deltaTime);
        helperTime();

        // If we have completed every available task then end the day as the player has nothing to do
        // if (taskManager.CheckTasks())
        // {
        //     EndDay();
        // }

        if (StressManager.isStressMaxed) StressMaxed();
    }

    void FixedUpdate()
    {
        if (IsOfficePlaying)
        {
            // Passive stress gain
            stressManager.PassiveStressUpdate(TimeLeftInDay.Speed);
        }
    }

    // Unsubscribe from Events
    void OnDisable()
    {
        if (TimeLeftInDay != null)
        {
            TimeLeftInDay.OnTimerStop -= EndDay;
        }

        ATask.OnTaskFinish -= OnTaskComplete;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        // Allows a new singleton to be made
        Instance = null;
        IncomingEmailSender.EmailSent -= OnReceiveEmail;

        ReceivedEmails.Clear();
        TimeLeftInDay = null;
        percentNotifiesList.Clear();

        taskManager.Dispose();
        stressManager.Dispose();

        BlockSpiralEnter = false;
        SpiralWasBlocked = false;
        IsInIntro = false;
    }

    /* Enter and leave office scene methods */

    /// <summary>
    /// Starts a new office day
    /// </summary>
    public void StartDay()
    {
        gameManager.SetDailyModifiers();
        IsInIntro = false;
        IsOfficePlaying = true;
        DailyModifiers modifiers = ServiceLocator<DailyModifiers>.GetService();

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        if (TimeLeftInDay != null)
        {
            TimeLeftInDay.Reset(GameManager.GameModifiers.LengthOfDay);
        }
        else
        {
            TimeLeftInDay = new CountdownTimer(GameManager.GameModifiers.LengthOfDay);
            TimeLeftInDay.OnTimerStop += EndDay;
        }

        OnDayStart?.Invoke();

        // Set up the tutorial if we are in the first level
        if (modifiers.GetIsTutorial())
        {
            TutorialPrep(ServiceLocator<messageNotification>.GetService(),
                ServiceLocator<OfficeCamera>.GetService());
        }

        GameObject phone = ServiceLocator<PhoneOnOff>.GetService().gameObject;
        if (phone != null)
        {
            phone.GetComponent<ClockCalc>().enabled = true;
            phone.GetComponent<HomeClockCalc>().enabled = false;
        }

        GameObject smallTime = GORegistry.GetObject(GORegistry.KnownKeys.SmallTime);
        if (smallTime != null)
        {
            smallTime.GetComponent<ClockCalc>().enabled = true;
            smallTime.GetComponent<HomeClockCalc>().enabled = false;
        }

        GameObject LargeTime = GORegistry.GetObject(GORegistry.KnownKeys.LargeTime);
        if (LargeTime != null)
        {
            LargeTime.GetComponent<ClockCalc>().enabled = true;
            LargeTime.GetComponent<HomeClockCalc>().enabled = false;
        }

        GameObject MainTime = GORegistry.GetObject(GORegistry.KnownKeys.MainTime);
        if (MainTime != null)
        {
            MainTime.GetComponent<ClockCalc>().enabled = true;
            MainTime.GetComponent<HomeClockCalc>().enabled = false;
        }

        GORegistry.GetObject(GORegistry.KnownKeys.PrintTab).SetActive(true);

        // Begin the timer
        TimeLeftInDay.Start();
    }

    /// <summary>
    /// Pauses a day in the office, used for going into Anxiety Scenes
    /// </summary>
    void PauseDay()
    {
        IsOfficePlaying = false;

        OnDayPaused?.Invoke();

        // Close the computer and pause the time
        ServiceLocator<ComputerScript>.GetService().ExitComputer();
        TimeLeftInDay.Pause();

        // Start the blur animation
        GORegistry.GetObject(GORegistry.KnownKeys.CameraBlur).GetComponent<Animator>().SetTrigger("Blur");

    }

    /// <summary>
    /// Returns to office following Anxiety Scene sections
    /// </summary>
    public void ResumeDay()
    {
        IsOfficePlaying = true;
        GORegistry.GetObject(GORegistry.KnownKeys.DayText).GetComponent<TextMeshProUGUI>().SetText(GameManager.CurrentDay.ToString());
        // Fire the events
        OnDayResume?.Invoke();
        OnDayResumeWithCompleted?.Invoke(gameManager.SucceededMaze);

        // Skip forward in the day depending on performance in Maze
        TimeLeftInDay.Time -= GameManager.GameModifiers.GetMazeTimeLost(gameManager.SucceededMaze);
        TimeLeftInDay.Resume();

    }

    /// <summary>
    /// Finishes a day in the office
    /// </summary>
    void EndDay()
    {
        IsOfficePlaying = false;
        ServiceLocator<DialogueManager>.GetService().ExitDialogueMode();
        ServiceLocator<PhoneOnOff>.GetService().TurnPhoneOff();
        OnDayEnd?.Invoke();

        // Goes to the current Home Scene
        GameManager.LoadLevelType(GameManager.LevelTypes.Home);
    }

    /* Helper Methods */

    ///<summary>
    /// Sets up popups to teach the player the game
    /// </summary>
    void TutorialPrep(messageNotification messageNotification, OfficeCamera officeCamera)
    {
        messageNotification.isFirstTime = true;
        officeCamera.IsFirstTime = true;
    }

    /// <summary>
    /// Series of calls for when the Stress level hits it's cap, transitions into Anxiety Scene
    /// </summary>
    void StressMaxed()
    {
        if (!IsOfficePlaying) return;

        EnterSpiral();
    }

    public void EnterSpiral()
    {
        if (BlockSpiralEnter)
        {
            SpiralWasBlocked = true;
            return;
        }

        PauseDay();

        GameManager.LoadLevelType(GameManager.LevelTypes.Spiral);
    }

    /// <summary>
    /// Passes along method call for when a task is complete and changes the stress level based on said completion
    /// </summary>
    void OnTaskComplete(ATask Task, bool Correct, int Weight)
    {
        StressManager.UpdateStress(GameManager.GameModifiers.GetTaskStressModValue(Correct) * Weight);
    }

    /// <summary>
    /// To be used when leaving anxiety world
    /// </summary>
    /// <param name="timeToRemove"></param>
    public static void RemoveTime(float timeToRemove)
    {
        TimeLeftInDay.Time -= timeToRemove;
    }

    /// <summary>
    /// Converts from the desending timer to the percentage value
    /// </summary>
    void helperTime()
    {
        // Converts GetTimeAscending from 0-InitialTime to 0-100 and assigns 
        percentageDone = TimeLeftInDay.GetTimeAscending().Remap(0, TimeLeftInDay.InitialTime, 0, 100);
        CheckPercentNotify();
    }

    public static OfficeManager GetOfficeManager() => Instance;

    /// <summary>
    /// Adds a new percentage that, when percentageDone exceeds the given value, will fire a PercentNotify event
    /// </summary>
    /// <param name="percentage">The desired percent to be notified at</param>
    public static void AddPercentNotify(float percentage)
    {
        percentNotifiesList.Add(percentage);
    }

    /// <summary>
    /// Checks to see if any requested percentage notify value has been hit in the past frame, 
    ///     and if so fires a PercentNotify event
    /// </summary>
    static void CheckPercentNotify()
    {
        if (percentNotifiesList.Count == 0)
        {
            return;
        }

        float percent = percentNotifiesList.Min;
        if (Instance.percentageDone >= percent)
        {
            if (PercentNotify != null)
            {
                percentNotifiesList.Remove(percent);
                PercentNotify.Invoke(percent);
            }

        }
    }

    void OnReceiveEmail(IncomingEmailData data, GameObject email)
    {
        ReceivedEmails.Add(data);
    }


#if UNITY_INCLUDE_TESTS
    // For Tests
    internal static void TEST_CallStartDay() => OnDayStart?.Invoke();
    internal static void TEST_CallResumeDay() => OnDayResume?.Invoke();
    internal static void TEST_CallResumeDayParam(bool complete) => OnDayResumeWithCompleted?.Invoke(complete);
    internal static void TEST_CallPauseDay() => OnDayPaused?.Invoke();
    internal static void TEST_CallEndDay() => OnDayEnd?.Invoke();
    internal static void TEST_ClearEvents()
    {
        OnDayStart = null;
        OnDayResume = null;
        OnDayResumeWithCompleted = null;
        OnDayPaused = null;
        OnDayEnd = null;
    }
#endif
}
