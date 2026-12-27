
using UnityEngine;
using TMPro;

public abstract class ACharacterDialogueClass : MonoBehaviour
{
    /// <summary>
    /// The different states that the dialogues can be in, 0 is equivalent to started but not finished the first dialogue
    /// </summary>
    protected enum MomCompletedDay
    {
        MomNotStarted, Mom0, Mom1, Mom2, Mom3, Mom4, Mom5
    }

    protected enum HopeCompletedDay
    {
        HopeNotStarted, Hope0, Hope1, Hope2, Hope3, Hope4, Hope5
    }

    /// <summary>
    /// The position of the last mom enums (including Mom0) (not including MomNotStarted)
    /// </summary>
    const int HighestMomValue = 6;

    /// <summary>
    /// The position of the last friend enums (including Friend0) (not including FriendNotStarted)
    /// </summary>
    const int HighestHopeValue = 3;

    /// <summary>
    /// The most recent dialogue story with mom that the player has completed.
    /// This will not be updated until the relevant Done variable is marked.
    /// 
    /// A value of MomNotStarted means that mom's first dialogue has not begun playing, 
    /// meanwhile a value of Mom0 means the first dialogue has started but has not yet been finished by the player
    /// </summary>
    protected static MomCompletedDay MomHighestCompletedDialogue { get; private set; }
        = MomCompletedDay.MomNotStarted;
    /// <summary>
    /// The most recent dialogue story with Hope that the player has completed.
    /// This will not be updated until the relevant Done variable is marked.
    /// 
    /// A value of FriendNotStarted means that Hope's first dialogue has not begun playing, 
    /// meanwhile a value of Friend0 means the first dialogue has started but has not yet been finished by the player
    /// </summary>
    protected static HopeCompletedDay HopeHighestCompletedDialogue { get; private set; }
        = HopeCompletedDay.HopeNotStarted;

    [SerializeField] protected TextAsset[] inkJSON;
    [SerializeField] protected TMP_Text text;
    [SerializeField] string Name;

    protected DialoguePlayer player;

    void OnEnable()
    {
        StartDialogueForCharacter();
        SetText();
        player?.TryClaimChoices();
    }

    void OnDisable()
    {
        player?.UnClaimChoices();
    }

    public void SetText()
    {
        text.text = Name;
    }

    /// <summary>
    /// Depending on what the current state Dialogue variables is, calls the relevant dialogue 
    /// </summary>
    public abstract void StartDialogueForCharacter();

    public abstract bool GetDialogueState();

    /// <summary>
    /// Checks all dialogue manager variables states and based on that sets the proper enum values for
    /// MomHighestCompletedDialogue and FriendHighestCompletedDialogue
    /// </summary>
    /// <param name="dialogue">The instance of DialogueManager</param>
    protected static void UpdateEnums(DialogueManager dialogue)
    {
        int CurrentMomEnumToInt = (int)MomHighestCompletedDialogue;
        Debug.Log("mom enum: " + MomHighestCompletedDialogue);
        //This is the one I'm most worried about right now
        Debug.Log("mom4Done value: " + ((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom4Done")).value);
        //checks if mom's dialogues haven't started or have finished
        if (CurrentMomEnumToInt != 0 && CurrentMomEnumToInt != HighestMomValue)
        {
            //Will only get to here if mom dialogue is ongoing
            if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom4Done")).value)
            {
                Debug.Log("Mom day 1 done");
                MomHighestCompletedDialogue = MomCompletedDay.Mom1;
            }
            else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom23Done")).value)
            {
                MomHighestCompletedDialogue = MomCompletedDay.Mom2;
            }
            else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom34Done")).value)
            {
                MomHighestCompletedDialogue = MomCompletedDay.Mom3;
            }
            else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom42Done")).value)
            {
                MomHighestCompletedDialogue = MomCompletedDay.Mom4;
            }
            else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("mom53Done")).value)
            {
                MomHighestCompletedDialogue = MomCompletedDay.Mom5;
            }
        }

        int CurrentFriendEnumToInt = (int)HopeHighestCompletedDialogue;
        Debug.Log("hope enum: " + HopeHighestCompletedDialogue);
        //checks if friend's dialogues haven't started or have finished
        if (CurrentFriendEnumToInt != 0 && CurrentFriendEnumToInt != HighestHopeValue)
        {
            //Will only get to here if friend dialogue is ongoing
            if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("hope4Done")).value)
            {
                HopeHighestCompletedDialogue = HopeCompletedDay.Hope1;
            }
            else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("hope24Done")).value)
            {
                HopeHighestCompletedDialogue = HopeCompletedDay.Hope2;
            }
            // else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("hope3_Done")).value)
            // {
            //     HopeHighestCompletedDialogue = HopeCompletedDay.Hope3;
            // }
            // else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("hope4_Done")).value)
            // {
            //     HopeHighestCompletedDialogue = HopeCompletedDay.Hope4;
            // }
            // else if (((Ink.Runtime.BoolValue)dialogue.GetVariableState("hope5_Done")).value)
            // {
            //     HopeHighestCompletedDialogue = HopeCompletedDay.Hope5;
            // }
        }

    }

    /// <summary>
    /// If Mom's dialogue has not been started, do so
    /// </summary>
    public static void StartMom()
    {
        if (MomHighestCompletedDialogue == MomCompletedDay.MomNotStarted)
        {
            MomHighestCompletedDialogue = MomCompletedDay.Mom0;
        }
    }

    public static bool HasMomDialogueStarted()
    {
        return MomHighestCompletedDialogue != MomCompletedDay.MomNotStarted;
    }

    public static int getMomCompletedDay()
    {
        return (int)MomHighestCompletedDialogue;
    }

    /// <summary>
    /// If Hope's dialogue has not been started, do so
    /// </summary>
    public static void StartFriend()
    {
        if (HopeHighestCompletedDialogue == HopeCompletedDay.HopeNotStarted && !messageNotification.IsIntroSequence)
        {
            HopeHighestCompletedDialogue = HopeCompletedDay.Hope0;
        }
    }

    public static bool HasFriendDialogueStarted()
    {
        return HopeHighestCompletedDialogue != HopeCompletedDay.HopeNotStarted;
    }

    // const string SaveFolder = "DialogueSaves";
    // const string MomSaves = "Mom.json";
    // const string HopeSaves = "Hope.json";

    // public static string GetFileLocationForSpeaker(DialogueVariables.PossibleSpeakers speaker)
    // {
    //     string DirectoryPath = Path.Combine(Application.persistentDataPath, SaveFolder);

    //     if (!Directory.Exists(DirectoryPath))
    //     {
    //         Directory.CreateDirectory(DirectoryPath);
    //     }

    //     switch (speaker)
    //     {
    //         case DialogueVariables.PossibleSpeakers.Mom:
    //             return Path.Combine(DirectoryPath, MomSaves);
    //         case DialogueVariables.PossibleSpeakers.Hope:
    //             return Path.Combine(DirectoryPath, HopeSaves);
    //         default:
    //             Debug.LogError("No set file location for speaker " + speaker);
    //             return "";
    //     }
    // }
}
