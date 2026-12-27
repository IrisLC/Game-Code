using Ink.Runtime;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoworkerDialogue : MonoBehaviour
{
    // audioStuff
    [System.Serializable]
    public class DialogueProfile
    {
        [Min(0.001f)]
        public float characterDelay = 0.03f;

        public AudioClip[] typingSoundClips;

        public bool makePredictable;
        public bool stopAudioSource;

        [Min(1)]
        public int frequencyLevel = 2;

        [Range(0.1f, 3f)]
        public float minPitch = 0.5f;

        [Range(0.1f, 3f)]
        public float maxPitch = 2f;
    }
    private AudioSource audioSource;

    [Header("Mallory Settings")]
    [SerializeField] private DialogueProfile malloryProfile = new DialogueProfile();

    [Header("Coworker Settings")]
    [SerializeField] private DialogueProfile coworkerProfile = new DialogueProfile();



    static CoworkerDialogue instance;

    /// <summary>
    /// Manager for coworkers, which stores variables about how to display information
    /// </summary>
    CoworkerManager manager;

    /// <summary>
    /// Game Objects in the scene for displaying the text, found in the CoworkerManager
    /// </summary>
    Transform messageContainer;
    TextMeshProUGUI speakerNameText;
    TextMeshProUGUI messageText;

    /// <summary>
    /// Game Objects in the scene for displaying dialogue options, found in the CoworkerManager
    /// </summary>
    GameObject[] choices;
    TextMeshProUGUI[] choicesText;

    /// <summary>
    /// Name of the character, should be different for each prefabed coworker
    /// </summary>
    [SerializeField] string characterName;

    /// <summary>
    /// An array of each text file, one for each day
    /// Should be different for each coworker
    /// </summary>
    [SerializeField] Ink.UnityIntegration.InkFile[] inkFiles;

    /// <summary>
    /// Time delay between text boxes and dialogue options
    /// </summary>
    public float autoAdvanceDelay = 3f;

    /// <summary>
    /// The story this DialoguePlayer is using for dialogue
    /// </summary>
    public Story story { get; private set; }
    /// <summary>
    /// The saved data for the story
    /// </summary>
    string SavedStoryState = "";


#if UNITY_EDITOR
    /// <summary>
    /// If Debug.Log commands should be called, modified with DebugCommands
    /// </summary>
    internal static bool isDebugging;
#endif

    Coroutine autoAdvanceCoroutine;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Coworker Dialogue");
            Destroy(this);
        }
        instance = this;

        audioSource = this.gameObject.AddComponent<AudioSource>();
    }
    void Start()
    {
        //Initializing all the variables we need from the manager
        manager = ServiceLocator<CoworkerManager>.GetService();
        messageContainer = manager.messageContainer;
        messageContainer.gameObject.SetActive(true);

        choices = manager.choices;
        speakerNameText = manager.speakerNameBox.GetComponentInChildren<TextMeshProUGUI>();
        messageText = manager.messageTextBox.GetComponentInChildren<TextMeshProUGUI>();

        choicesText = new TextMeshProUGUI[choices.Length];
        for (int i = 0; i < choices.Length; i++)
        {
            makeListener(choices[i], i);
            choicesText[i] = choices[i].GetComponentInChildren<TextMeshProUGUI>();
            choices[i].SetActive(false);
        }

        //Once we have more office scenes (one for each day, i think?), we can update
        //this to actually reflect that
        int day = (int)GameManager.CurrentDay;
        EnterDialogueMode(inkFiles[day - 1]);
    }

    //Playing Dialogue Sound
    private void PlayDialogueSound(
    int currentDisplayedCharacterCount,
    char currentCharacter,
    DialogueProfile profile)
    {
        AudioClip[] clips = profile.typingSoundClips;

        if (clips == null ||
            clips.Length == 0 ||
            char.IsWhiteSpace(currentCharacter))
        {
            return;
        }

        int frequency = Mathf.Max(1, profile.frequencyLevel);

        if (currentDisplayedCharacterCount != 1 &&
            currentDisplayedCharacterCount % frequency != 0)
        {
            return;
        }

        float lowPitch = Mathf.Min(profile.minPitch, profile.maxPitch);
        float highPitch = Mathf.Max(profile.minPitch, profile.maxPitch);

        AudioClip soundClip;

        if (profile.makePredictable)
        {
            int characterCode = currentCharacter;

            soundClip = clips[characterCode % clips.Length];

            int minPitchInt = Mathf.RoundToInt(lowPitch * 100f);
            int maxPitchInt = Mathf.RoundToInt(highPitch * 100f);
            int pitchRangeInt = maxPitchInt - minPitchInt;

            audioSource.pitch = pitchRangeInt > 0
                ? ((characterCode % pitchRangeInt) + minPitchInt) / 100f
                : lowPitch;
        }
        else
        {
            soundClip = clips[Random.Range(0, clips.Length)];
            audioSource.pitch = Random.Range(lowPitch, highPitch);
        }

        if (soundClip == null)
        {
            return;
        }

        if (profile.stopAudioSource)
        {
            audioSource.Stop();
        }

        audioSource.PlayOneShot(soundClip);
    }

    /// <summary>
    /// Makes the listener that allows dialogue to progress
    /// </summary>
    /// <param name="btn">The button for each dialogue option</param>
    /// <param name="index">Which dialogue option it will use when selected</param>
    private void makeListener(GameObject btn, int index)
    {
        btn.GetComponent<Button>().onClick.AddListener(() => { MakeChoice(index); });
    }

    public void EnterDialogueMode(Ink.UnityIntegration.InkFile inkJSON)
    {
        //Loads a saved story state if it exists or creates a new story if its not been called yet
        if (story != null && SavedStoryState != "")
        {
            //Loads the saved state of the story, including where the dialogue was at
            story.state.LoadJson(SavedStoryState);
        }
        else if (story == null)
        {
            //Creates a new story from the provided JSON file
            story = new Story(inkJSON.storyJson);
        }

        ContinueStory();
    }

    /// <summary>
    /// Closes and saves the dialogue that had been activve
    /// </summary>
    /// <param name="FinishedDialogue">true iff the player reached the end of the section of dialogue, false otherwise</param>
    public void ExitDialogueMode(bool FinishedDialogue)
    {

        //Saves the current state of the story
        if (SavedStoryState != "")
        {
            SavedStoryState = story.state.ToJson();
        }
        else
        {
            SavedStoryState = story.state.ToJson();
        }

        messageContainer.gameObject.SetActive(false);
        Destroy(this.gameObject);
    }

    public void ContinueStory()
    {
        Debug.Log("Continuing story");
        // another check if the story is active

        if (autoAdvanceCoroutine != null)
        {
            StopCoroutine(autoAdvanceCoroutine);
            autoAdvanceCoroutine = null;
        }

        // displays choices

        if (story.currentChoices.Count > 0)
        {
            DisplayChoices();
            return;
        }

        if (story.canContinue)
        {
            // grabs a line of dialogue

            string line = story.Continue().Trim();

            if (string.IsNullOrEmpty(line))
            {
#if UNITY_EDITOR
                if (DialogueManager.isDebugging) Debug.Log("Empty line - ending dialogue");
#endif
                ExitDialogueMode(true);
                return;
            }

            //Sets text for both active speaker and the actual text of the conversation

            string currentSpeaker = DialogueManager.GetSpeaker(story.currentTags);

            bool isMallorySpeaking = currentSpeaker == "Player";

            speakerNameText.text = isMallorySpeaking ? "Mallory" : characterName;

            DialogueProfile profile = isMallorySpeaking
                ? malloryProfile
                : coworkerProfile;

            audioSource.Stop();

            autoAdvanceCoroutine = StartCoroutine(AutoAdvanceTimer(line, profile));

        }
        else
        {
#if UNITY_EDITOR
            if (DialogueManager.isDebugging) Debug.Log("!canContinue - ending dialogue");
#endif
            ExitDialogueMode(true);
        }
    }
    // delays the next text

    IEnumerator AutoAdvanceTimer(string line, DialogueProfile profile)
    {

        messageText.maxVisibleCharacters = 0;
        messageText.text = line;


        messageText.ForceMeshUpdate();

        int characterCount = messageText.textInfo.characterCount;
        WaitForSeconds characterWait =
            new WaitForSeconds(Mathf.Max(0.001f, profile.characterDelay));

        for (int visibleCount = 1;
     visibleCount <= characterCount;
     visibleCount++)
        {
            messageText.maxVisibleCharacters = visibleCount;

            char currentCharacter =
                messageText.textInfo.characterInfo[visibleCount - 1].character;

            PlayDialogueSound(visibleCount, currentCharacter, profile);

            if (visibleCount < characterCount)
            {
                yield return characterWait;
            }
        }


        yield return new WaitForSeconds(autoAdvanceDelay);


        autoAdvanceCoroutine = null;
        ContinueStory();
    }

    // shows choices if needed and sets text
    public void DisplayChoices()
    {
        for (int i = 0; i < choices.Length; i++)
        {
            choices[i].SetActive(false);
        }

        for (int i = 0; i < story.currentChoices.Count && i < choices.Length; i++)
        {
            choices[i].SetActive(true);
            choicesText[i].text = story.currentChoices[i].text;
        }

        Canvas.ForceUpdateCanvases();
    }

    // gives each choice an index 

    public void MakeChoice(int choiceIndex)
    {

        if (choiceIndex >= story.currentChoices.Count)
        {
            Debug.LogError($"Choice {choiceIndex} out of range (max {story.currentChoices.Count - 1})");
            return;
        }

        story.ChooseChoiceIndex(choiceIndex);


        Canvas.ForceUpdateCanvases();
        HideChoices();
        ContinueStory();
    }

    void HideChoices()
    {
        for (int i = 0; i < choices.Length; i++)
        {
            choices[i].SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;

            for (int i = 0; i < choices.Length; i++)
            {
                if (choices[i])
                {
                    choices[i].GetComponent<Button>().onClick.RemoveAllListeners();
                    choices[i].SetActive(false);
                }

            }
        }
    }
}
