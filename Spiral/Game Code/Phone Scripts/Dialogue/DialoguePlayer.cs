using System.Collections;
using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Each player corresponds to a different speaker, this allows for simultaneous dialogues to play
/// </summary>
public class DialoguePlayer
{
    DialogueManager diaManager { get => DialogueManager.GetInstance(); }
    /// <summary>
    /// The contact whose dialogue this player is playing
    /// </summary>
    DialogueVariables.PossibleSpeakers Contact;
    /// <summary>
    /// The container holding the messages on the phone script
    /// </summary>
    public Transform MessagesContainer { get; private set; }
    public string flowName { get => Contact.ToString(); }
    Story story { get => DialogueManager.story; }
    string currentDialogueId;
    public bool dialogueFinished = false;

    float autoAdvanceDelay { get => diaManager.DelayPerCharacter; }

    [SerializeField] AudioSource messageRecivedNoise;

    public delegate void MessageStatusUpdate(DialogueVariables.PossibleSpeakers speaker);
    public static event MessageStatusUpdate OnMessageSent;
    public static event MessageStatusUpdate ConversationFinished;

    public static DialoguePlayer PlayerClaimedChoices = null;
    bool ChoicesQueued;

    public bool isRunning;
    bool isStoryDone;

    Coroutine autoAdvanceCoroutine;
    string suspendedLine;
    string suspendedSpeaker;
    bool messageSuspended;
    bool isFirstMessage;
    string firstLine;
    static bool firstDialogue = true;


    public DialoguePlayer(DialogueVariables.PossibleSpeakers contact)
    {
        Contact = contact;
    }

    public void EnterDialogueMode(string dialogueId, Transform messageContainer)
    {
        if (isStoryDone)
        {
            return;
        }

        isRunning = true;
        isFirstMessage = true;
        MessagesContainer = messageContainer;

        DialogueManager.LoadSavedStory();
        if (!story.aliveFlowNames.Contains(flowName) || firstDialogue)
        {
            CreateFlow(Contact);
            firstDialogue = false;
        }

        currentDialogueId = dialogueId;

        if (!messageSuspended)
        {
            ContinueStory();
        }

    }

    /// <summary>
    /// Closes and saves the dialogue that had been activve
    /// </summary>
    /// <param name="FinishedDialogue">true iff the player reached the end of the section of dialogue, false otherwise</param>
    public void ExitDialogueMode(bool FinishedDialogue)
    {
        UnClaimChoices();

        if (FinishedDialogue)
        {
            DialogueManager.completedDialogues.Add(currentDialogueId);

            if (autoAdvanceCoroutine != null)
            {
                diaManager.StopCoroutine(autoAdvanceCoroutine);
                if (messageSuspended)
                {
                    // if we had to stop the coroutine early, ensure that the message is still printed
                    GameObject prefabToUse = suspendedSpeaker == "Player" ? diaManager?.messagePrefabRight : diaManager?.messagePrefabLeft;

                    GameObject msgGO = MonoBehaviour.Instantiate(prefabToUse, MessagesContainer);
                    msgGO.transform.SetAsFirstSibling();

                    TextMeshProUGUI msgText = msgGO.GetComponentInChildren<TextMeshProUGUI>();

                    msgText.text = suspendedLine;

                    LayoutRebuilder.ForceRebuildLayoutImmediate(MessagesContainer as RectTransform);
                    OnMessageSent?.Invoke(Contact);
                }
            }
            ConversationFinished?.Invoke(Contact);
        }

        DialogueManager.SaveStory();

        DialogueManager.DialogueVariableStopListening();
        diaManager.HideChoices();

        isRunning = false;
    }

    public void ContinueStory()
    {
        if (isFirstMessage && firstLine != null)
        {
            string line = firstLine;
            string currentSpeaker = DialogueManager.HandleTags(story.currentTags);
            DialogueManager.GetChatHistory().AddMessage(Contact, currentSpeaker, line, MessagesContainer.gameObject);
            autoAdvanceCoroutine = diaManager?.StartCoroutine(AutoAdvanceTimer(line, currentSpeaker));
            return;
        }

        if (!story.aliveFlowNames.Contains(flowName))
        {
            Debug.LogWarning("Trying to continue a story on a flow that doesn't exist");
            CreateFlow(Contact);
        }
        else
        {
            story.SwitchFlow(flowName);
        }

        // displays choices

        if (story.currentChoices.Count > 0)
        {
            if (PlayerClaimedChoices == this)
            {
                diaManager.DisplayChoices(this);
            }
            else
            {
                ChoicesQueued = true;
            }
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
                dialogueFinished = true;
                ExitDialogueMode(dialogueFinished);
                return;
            }

            // checks the tags as well as adding it to the log

            string currentSpeaker = DialogueManager.HandleTags(story.currentTags);
            if (currentSpeaker == "End")
            {
                firstLine = line;
                LayoutRebuilder.ForceRebuildLayoutImmediate(MessagesContainer as RectTransform);
                ExitDialogueMode(true);
                return;
            }

            DialogueManager.GetChatHistory().AddMessage(Contact, currentSpeaker, line, MessagesContainer.gameObject);



            // runs the code to wait for next line

            autoAdvanceCoroutine = diaManager?.StartCoroutine(AutoAdvanceTimer(line, currentSpeaker));
        }
        else
        {
#if UNITY_EDITOR
            if (DialogueManager.isDebugging) Debug.Log("!canContinue - ending dialogue");
#endif
            LayoutRebuilder.ForceRebuildLayoutImmediate(MessagesContainer as RectTransform);
            ExitDialogueMode(true);
        }
    }
    // delays the next text

    IEnumerator AutoAdvanceTimer(string line, string currentSpeaker)
    {
        messageSuspended = true;
        suspendedLine = line;
        suspendedSpeaker = currentSpeaker;

        GameObject prefabToUse;


        if (currentSpeaker == "Player")
        {
            yield return null;
            prefabToUse = diaManager?.messagePrefabRight;
            isFirstMessage = false;
        }
        else
        {
            if (!isFirstMessage)
            {
                yield return new WaitForSeconds(autoAdvanceDelay * line.Length);
            }
            else
            {
                isFirstMessage = false;
                yield return null;
            }

            prefabToUse = diaManager?.messagePrefabLeft;
        }

        // formating and putting it onto the screen and making sure that the format is correct
        GameObject msgGO = MonoBehaviour.Instantiate(prefabToUse, MessagesContainer);
        msgGO.transform.SetAsFirstSibling();

        TextMeshProUGUI msgText = msgGO.GetComponentInChildren<TextMeshProUGUI>();

        msgText.text = line;

        LayoutRebuilder.ForceRebuildLayoutImmediate(MessagesContainer as RectTransform);
        OnMessageSent?.Invoke(Contact);

        suspendedLine = null;
        suspendedSpeaker = null;
        messageSuspended = false;

        ContinueStory();
    }

    public DialogueVariables.PossibleSpeakers GetContact()
    {
        return Contact;
    }

    public bool TryClaimChoices()
    {
        if (PlayerClaimedChoices == null)
        {
            PlayerClaimedChoices = this;
            story.SwitchFlow(flowName);

            if (ChoicesQueued)
            {
                ChoicesQueued = false;
                if (!messageSuspended)
                {
                    diaManager.DisplayChoices(this);
                }
            }
        }


        return PlayerClaimedChoices == this;
    }

    public void UnClaimChoices()
    {
        if (PlayerClaimedChoices == this)
        {
            if (story.currentChoices.Count > 0)
            {
                ChoicesQueued = true;
            }

            PlayerClaimedChoices = null;
        }

        diaManager?.HideChoices();
    }

    public static void CreateFlow(DialogueVariables.PossibleSpeakers Contact)
    {
        DialogueManager.story.SwitchFlow(Contact.ToString());
        DialogueManager.story.ChoosePathString(GetStartingKnot(Contact));
    }

    public static string GetStartingKnot(DialogueVariables.PossibleSpeakers Speaker)
    {
        switch (Speaker)
        {
            case DialogueVariables.PossibleSpeakers.Mom:
                return "momknot";
            case DialogueVariables.PossibleSpeakers.Hope:
                if (messageNotification.IsIntroSequence)
                {
                    return "tutorialknot";
                }
                return "hopeknot";
            default:
                Debug.LogError($"No starting knot specified for {Speaker}.");
                return "";
        }
    }
}
