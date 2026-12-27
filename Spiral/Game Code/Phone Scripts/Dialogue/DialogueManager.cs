using Ink.Runtime;
using Ink.UnityIntegration;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    // this script does a lot so I'm going to go section by section for it

    static DialogueManager instance;

    // Basic UI stuff 

    [SerializeField] public GameObject messagePrefabLeft;
    [SerializeField] public GameObject messagePrefabRight;
    [SerializeField] Transform messagesContainer;
    public float DelayPerCharacter = 0.1f;

    [SerializeField] ChatHistory chatHistory;
    [SerializeField] InkFile mainInk;
    static InkFile MainInkFile;


    private GameObject[] choices;

    [SerializeField] GameObject choice1background;

    [SerializeField] GameObject choice2background;

    [SerializeField] GameObject choice3background;

    TextMeshProUGUI[] choicesText;

    public bool dialogueIsPlaying { get; private set; }

    public delegate void DialoguePlayingState();
    public static event DialoguePlayingState DialogueStarted;
    public static event DialoguePlayingState DialogueStopped;


    #region Tag Variables
    const string SPEAKER_TAG = "speaker";
    const int SPEAKER_TAG_INDEX = 0;
    const string DAY_END_TAG = "DAY_END";
    const int DAY_END_TAG_INDEX = 1;
    const string GAME_END_TAG = "GAME_END";
    const int GAME_END_TAG_INDEX = 2;
    const string END_TAG_OUTPUT = "End";
    #endregion

    public static DialogueVariables dialogueVariables;
    /// <summary>
    /// A set of all dialogue players
    /// </summary>
    static HashSet<DialoguePlayer> dialoguePlayers = new();
    /// <summary>
    /// The DialoguePlayer that is actively needing a choice to be made
    /// </summary>
    DialoguePlayer currentChoicePlayer;

    /// <summary>
    /// Set that keeps which contacts have had their conversations finished for the day
    /// </summary>
    public static HashSet<DialogueVariables.PossibleSpeakers> CompletedDialoguesToday = new();
    /// <summary>
    /// Set that keeps which contacts have had their conversations finished for the rest of the game
    /// </summary>
    public static HashSet<DialogueVariables.PossibleSpeakers> FullyFinishedConversations = new();

    public static Story story { get; private set; }
    const string RelativeDirectoryPath = "DialogueSaves";
    const string SaveFile = "SavedStory.json";
    public static string DirectoryFilePath { get => System.IO.Path.Combine(Application.persistentDataPath, RelativeDirectoryPath); }
    public static string SaveFilePath { get => System.IO.Path.Combine(DirectoryFilePath, SaveFile); }


#if UNITY_EDITOR
    /// <summary>
    /// If Debug.Log commands should be called, modified with DebugCommands
    /// </summary>
    internal static bool isDebugging;
#endif

    // one dialogue holder and telling ink to be used
    void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue manager");
            Destroy(this);
        }
        instance = this;
        ServiceLocator<DialogueManager>.ProvideService(this);
        OfficeManager.OnDayStart += ClearDayFinish;
        if (mainInk != null)
        {
            MainInkFile = mainInk;
        }

        if (story == null)
        {
            CreateStory();
        }

        if (dialogueVariables == null)
        {
            dialogueVariables = new DialogueVariables();
        }
        dialogueVariables.StartListening();

        if (GameSaveManager.ShouldLoadHome && GameSaveManager.ShouldLoadOffice)
        {
            StorySaveManager.LoadStory();
        }
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    // Helps tell the choices what they should be
    void Start()
    {
        choices = GORegistry.GetObjects(GORegistry.KnownKeys.Choices).ToArray();
        choicesText = new TextMeshProUGUI[choices.Length];

        for (int i = 0; i < choices.Length; i++)
        {
            choicesText[i] = choices[i].GetComponentInChildren<TextMeshProUGUI>();
            choices[i].GetComponent<Choice>().choiceNum = i;
            choices[i].transform.SetAsLastSibling();
        }

        if (GameManager.isEnteringOfficeFromSpiral)
        {
            foreach (DialoguePlayer player in dialoguePlayers)
            {
                if (player.HaltedEarly)
                {
                    EnterDialogueMode(player.GetContact());
                }
            }
        }
    }

    // enter the dialogue to spawn text by calling the story and then getting what text needs to get spawned in what order

    public DialoguePlayer EnterDialogueMode(DialogueVariables.PossibleSpeakers Speaker)
    {
        Transform holder;

        if (Speaker == DialogueVariables.PossibleSpeakers.Mom)
        {
            holder = GORegistry.GetObject(GORegistry.KnownKeys.Mom).transform;
        }
        else if (Speaker == DialogueVariables.PossibleSpeakers.Hope)
        {
            holder = GORegistry.GetObject(GORegistry.KnownKeys.Friend).transform;
        }
        else
        {
            Debug.LogWarning("Unexpected dialogueID found");
            return null;
        }

        DialoguePlayer player = GetOrAddPlayer(Speaker);
        player.EnterDialogueMode(holder);

        dialogueIsPlaying = true;
        DialogueStarted?.Invoke();

        return player;
    }

    public void ExitDialogueMode()
    {
        dialogueIsPlaying = false;
        DialogueStopped?.Invoke();
    }

    public void PlayEnding()
    {
#if DEMO_BUILD
        DialoguePlayer player = GetOrAddPlayer(DialogueVariables.PossibleSpeakers.Boss);
#else
        DialoguePlayer player = GetOrAddPlayer(DialogueVariables.PossibleSpeakers.Hope);
#endif
        player.EnterEndingDialogue(GORegistry.GetObject(GORegistry.KnownKeys.Friend).transform);
    }

    /// <summary>
    /// Force stops all dialogue players
    /// </summary>
    void StopDialoguePlayers()
    {
        foreach (DialoguePlayer player in dialoguePlayers)
        {
            player.ExitDialogueMode(false);
        }
    }


    #region Choices
    // shows choices if needed and sets text
    public void DisplayChoices(DialoguePlayer player)
    {
        currentChoicePlayer = player;
        if (!story.aliveFlowNames.Contains(player.GetContact().ToString()))
        {
            return;
        }
        for (int i = 0; i < choices.Length; i++)
        {
            choices[i].SetActive(false);
        }

        for (int i = 0; i < story.currentChoices.Count && i < choices.Length; i++)
        {
            choices[i].SetActive(true);
            choicesText[i].text = story.currentChoices[i].text;
        }
        if (story.currentChoices.Count == 1)
        {
            choice1background.SetActive(true);
        }
        if (story.currentChoices.Count == 2)
        {
            choice2background.SetActive(true);
        }
        if (story.currentChoices.Count == 3)
        {
            choice3background.SetActive(true);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(messagesContainer as RectTransform);

        Canvas.ForceUpdateCanvases();
    }

    // gives each choice an index 

    public void MakeChoice(int choiceIndex)
    {
        story.SwitchFlow(currentChoicePlayer.GetContact().ToString());
        if (choiceIndex >= story.currentChoices.Count)
        {
            Debug.LogError($"Choice {choiceIndex} out of range (max {story.currentChoices.Count - 1})");
            return;
        }

        story.ChooseChoiceIndex(choiceIndex);
        LayoutRebuilder.ForceRebuildLayoutImmediate(currentChoicePlayer.MessagesContainer as RectTransform);

        Canvas.ForceUpdateCanvases();
        HideChoices();
        currentChoicePlayer.ContinueStory();
        //currentChoicePlayer = null;
    }

    public void HideChoices()
    {
        for (int i = 0; i < choices.Length; i++)
        {
            if (choices[i])
            {
                choices[i].SetActive(false);
            }
        }

        if (choice1background)
        {
            choice1background.SetActive(false);
        }
        if (choice2background)
        {
            choice2background.SetActive(false);
        }
        if (choice3background)
        {
            choice3background.SetActive(false);
        }
        Canvas.ForceUpdateCanvases();
    }
    #endregion


    #region Tags
    /// <summary>
    /// Takes the tags returned by story.currentTags, parses them, and returns the speaker
    /// </summary>
    /// <param name="currentTags">An array of tags that have not been parsed</param>
    /// <returns>the speaker tagged for the line</returns>
    public static string GetSpeaker(List<string> currentTags)
    {
        return ParseTags(currentTags)[SPEAKER_TAG_INDEX];
    }

    /// <summary>
    /// Gets the speaker from an array of parsed tags
    /// </summary>
    /// <param name="parsedTags">An array of tags returned by ParseTags()</param>
    /// <returns>the speaker tagged for the line</returns>
    public static string GetSpeaker(string[] parsedTags)
    {
        return parsedTags[SPEAKER_TAG_INDEX];
    }

    /// <summary>
    /// Gets whether or not the day's conversation is over from an array of parsed tags
    /// </summary>
    /// <param name="parsedTags">An array of tags returned by ParseTags()</param>
    /// <returns>true iff the day's conversations is over</returns>
    public static bool IsDayEnd(string[] parsedTags)
    {
        return parsedTags[DAY_END_TAG_INDEX] == END_TAG_OUTPUT;
    }

    /// <summary>
    /// Gets whether or not the conversation with a contact is done for the rest of the game 
    ///     from an array of parsed tags
    /// </summary>
    /// <param name="parsedTags">An array of tags returned by ParseTags()</param>
    /// <returns>true iff the conversation with a contact is fully finished</returns>
    public static bool IsGameEnd(string[] parsedTags)
    {
        return parsedTags[GAME_END_TAG_INDEX] == END_TAG_OUTPUT;
    }

    /// <summary>
    /// Parses the ink tags on a line of text
    /// </summary>
    /// <returns>An array of parsed tags, grouped as [speaker, dayEnd, gameEnd]</returns>
    public static string[] ParseTags(List<string> currentTags)
    {
        string[] tags = { "", "", "" };
        foreach (string tag in currentTags)
        {
            string[] splitTag = tag.Split(':');
            string tagValue = "";

            if (splitTag.Length == 2)
            {
                tagValue = splitTag[1].Trim();
            }

            string tagKey = splitTag[0].Trim();

            switch (tagKey)
            {
                case SPEAKER_TAG:
                    tags[SPEAKER_TAG_INDEX] = tagValue;
                    break;
                case DAY_END_TAG:
                    tags[DAY_END_TAG_INDEX] = END_TAG_OUTPUT;
                    break;
                case GAME_END_TAG:
                    tags[GAME_END_TAG_INDEX] = END_TAG_OUTPUT;
                    break;
            }
        }

        return tags;
    }
    #endregion


    #region  DialogueVariables
    public Ink.Runtime.Object GetVariableState(string variableName)
    {
        Ink.Runtime.Object variableValue = null;
        dialogueVariables.variables.TryGetValue(variableName, out variableValue);
        if (variableValue == null)
        {
            Debug.LogWarning("Ink Variables was found to be null: " + variableName);

        }
        return variableValue;
    }

    public static void DialogueVariableStartListening()
    {
        if (dialogueVariables == null)
        {
            TextAsset json = Resources.Load<TextAsset>("DialogueJSONS/load_globals");
            Assert.IsNotNull(json);
            dialogueVariables = new DialogueVariables();
            Assert.IsNotNull(dialogueVariables, "No Asset found at path");
        }

        dialogueVariables.StartListening();
    }

    public static void DialogueVariableStopListening()
    {
        Assert.IsNotNull(dialogueVariables, "No Assigned Dialogue Variable");

        dialogueVariables.StopListening();
    }
    #endregion
    /// <summary>
    /// Gets the dialogue player corresponding to a given contact, and if none exist, creates a new one
    /// </summary>
    /// <param name="contact">the contact whose player we are trying to get</param>
    /// <returns>the dialogue player corresponding to the given contact</returns>
    DialoguePlayer GetOrAddPlayer(DialogueVariables.PossibleSpeakers contact)
    {
        foreach (DialoguePlayer player in dialoguePlayers)
        {
            if (player.GetContact() == contact)
            {
                return player;
            }
        }

        DialoguePlayer newPlayer = new DialoguePlayer(contact);
        dialoguePlayers.Add(newPlayer);
        return newPlayer;
    }

    public static DialoguePlayer TryGetPlayer(DialogueVariables.PossibleSpeakers contact)
    {
        foreach (DialoguePlayer player in dialoguePlayers)
        {
            if (player.GetContact() == contact)
            {
                return player;
            }
        }
        return null;
    }

    public static ChatHistory GetChatHistory()
    {
        return instance.chatHistory;
    }

    public static void ClearDayFinish()
    {
        CompletedDialoguesToday.Clear();
    }



    public static void CreateStory()
    {
        story = new Story(MainInkFile.storyJson);
    }

    public static void ClearDialogueData()
    {
        CompletedDialoguesToday.Clear();
        FullyFinishedConversations.Clear();
        dialoguePlayers.Clear();
        MainInkFile = null;
        dialogueVariables = null;
        StorySaveManager.EraseStory();
        story = null;
        DialoguePlayer.ResetData();
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
            StopDialoguePlayers();
        }
    }
}

