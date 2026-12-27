using Ink.Runtime;
using Ink.UnityIntegration;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{

    static DialogueManager instance;

    // Basic UI stuff 

    [SerializeField] public GameObject messagePrefabLeft;
    [SerializeField] public GameObject messagePrefabRight;
    [SerializeField] Transform messagesContainer;
    public float DelayPerCharacter = 0.1f;

    [SerializeField] ChatHistory chatHistory;
    [SerializeField] InkFile mainInk;
    static InkFile MainInkFile;

    // ink tags and related

    private GameObject[] choices;

    [SerializeField] GameObject choice1background;

    [SerializeField] GameObject choice2background;

    [SerializeField] GameObject choice3background;

    TextMeshProUGUI[] choicesText;

    public bool dialogueIsPlaying { get; private set; }

    public delegate void DialoguePlayingState();
    public static event DialoguePlayingState DialogueStarted;
    public static event DialoguePlayingState DialogueStopped;

    const string SPEAKER_TAG = "speaker";

    public static DialogueVariables dialogueVariables;
    /// <summary>
    /// A set of all dialogue players
    /// </summary>
    static HashSet<DialoguePlayer> dialoguePlayers = new();
    /// <summary>
    /// The DialoguePlayer that is actively needing a choice to be made
    /// </summary>
    DialoguePlayer currentChoicePlayer;

    // Set that keeps which Dialogues have been completed
    // Note: Changed to HashSet from Dictionary because if Dialogues are only added on completion, then the bool aspect
    // of the dictionary is useless and just taking up more memory

    public static HashSet<string> completedDialogues = new HashSet<string>();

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

        if (mainInk != null)
        {
            MainInkFile = mainInk;
        }

        LoadSavedStory();
        // dialogueVariables = new DialogueVariables(globalsInkFile.filePath);
        dialogueVariables = new DialogueVariables();
        dialogueVariables.StartListening();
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
    }

    public static bool HasDialoguePlayed(string dialogueId)
    {
        return completedDialogues.Contains(dialogueId);
    }

    // enter the dialogue to spawn text by calling the story and then getting what text needs to get spawned in what order

    public DialoguePlayer EnterDialogueMode(string dialogueId)
    {
        DialogueVariables.PossibleSpeakers ActiveContact;
        Transform holder;

        if (dialogueId.Contains("mom"))
        {
            ActiveContact = DialogueVariables.PossibleSpeakers.Mom;
            holder = GORegistry.GetObject(GORegistry.KnownKeys.Mom).transform;
        }
        else if (dialogueId.Contains("hope"))
        {
            ActiveContact = DialogueVariables.PossibleSpeakers.Hope;
            holder = GORegistry.GetObject(GORegistry.KnownKeys.Friend).transform;
        }
        else
        {
            Debug.LogWarning("Unexpected dialogueID found");
            return null;
        }

        DialoguePlayer player = GetOrAddPlayer(ActiveContact);
        player.EnterDialogueMode(dialogueId, holder);

        dialogueIsPlaying = true;
        DialogueStarted?.Invoke();

        return player;
    }

    public void ExitDialogueMode()
    {
        dialogueIsPlaying = false;
        DialogueStopped?.Invoke();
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

// START code from other programmers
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

    // this splits the tags from the ink file and is the location to add more tags if we want to 

    public static string HandleTags(List<string> currentTags)
    {
        string currentSpeaker = "";
        foreach (string tag in currentTags)
        {
            string[] splitTag = tag.Split(':');
            if (splitTag.Length != 2)
            {
                if (splitTag[0].Equals("DAY_END"))
                {
                    return "End";
                }
                else Debug.LogError("Tag could not be appropriately parsed: " + tag);
            }
            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();

            switch (tagKey)
            {
                case SPEAKER_TAG:
                    currentSpeaker = tagValue;
                    break;
            }
        }

        return currentSpeaker;
    }

    // helps get variables from ink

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
// END code from other programmers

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

    public static ChatHistory GetChatHistory()
    {
        return instance.chatHistory;
    }

    public static void SaveStory() // Currently disabled due to issues clearing data in testing, will soon be re-enabled as save files are properly introduced in the coming weeks
    {
        if (!Directory.Exists(DirectoryFilePath))
        {
            Directory.CreateDirectory(DirectoryFilePath);
        }
        // File.WriteAllText(SaveFilePath, story.state.ToJson());

    }

    /// <summary>
    /// Loads a saved story state if it exists or creates a new story if its not been called yet
    /// </summary>
    /// <returns></returns>
    public static Story LoadSavedStory()
    {
        if (story == null)
        {
            story = new(MainInkFile.storyJson);
        }

        if (!File.Exists(SaveFilePath))
        {
            return story;
        }

        FileInfo info = new(SaveFilePath);

        if (info.Length <= 1)
        {
            return story;
        }

        story.state.LoadJson(File.ReadAllText(SaveFilePath));

        return story;
    }

    public static void EraseSavedStory()
    {
        if (!File.Exists(SaveFilePath))
        {
            return;
        }

        File.WriteAllText(SaveFilePath, "");
    }

    void OnDestroy()
    {
        StopDialoguePlayers();

        if (instance == this) instance = null;
    }
}

