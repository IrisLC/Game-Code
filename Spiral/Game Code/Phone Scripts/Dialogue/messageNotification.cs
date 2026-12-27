using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class messageNotification : MonoBehaviour
{
    [SerializeField] AudioSource momMessage;
    [SerializeField] AudioSource friendMessage;
    [SerializeField] GameObject helperText;
    public bool isFirstTime;

    public float waitUponUpdate;

    [SerializeField] Dictionary<GameManager.Days, Dictionary<float, List<DialogueVariables.PossibleSpeakers>>> StartDialogues = new();
    static Dictionary<float, List<DialogueVariables.PossibleSpeakers>> DialoguesToday = new();
    static GameManager.Days DayQueued;
    Button exitMessagesButton;

    public static bool IsIntroSequence;

    void Awake()
    {
        IsIntroSequence = false;
        ServiceLocator<messageNotification>.ProvideService(this);
    }

    void Start()
    {
        exitMessagesButton = GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>();
        ReadyData();
    }

    void OnEnable()
    {
        OfficeManager.PercentNotify += CheckNotify;
        OfficeManager.OnDayStart += ReadyData;
    }

    void OnDisable()
    {
        OfficeManager.PercentNotify -= CheckNotify;
        OfficeManager.OnDayStart -= ReadyData;
    }

    void ReadyData()
    {
        if (DayQueued != GameManager.CurrentDay || OfficeManager.IsInIntro)
        {
            DayQueued = GameManager.CurrentDay;
            DialoguesToday.Clear();

            DialoguesToday = StartDialogues[DayQueued];

            foreach (float percent in DialoguesToday.Keys)
            {
                OfficeManager.AddPercentNotify(percent);
            }
        }
    }

    /// <summary>
    /// Upon the PercentNotify event being fired, checks if it is a percentage this has been waiting for. 
    /// If so starts relevant dialogue.
    /// </summary>
    /// <param name="percent">the percent through the day that caused a notify event to be fired</param>
    public void CheckNotify(float percent)
    {

        if (DialoguesToday.TryGetValue(percent, out List<DialogueVariables.PossibleSpeakers> speakers))
        {
            foreach (DialogueVariables.PossibleSpeakers speaker in speakers)
            {
                GetActionFromSpeaker(speaker)?.Invoke();
            }
            DialoguesToday.Remove(percent);
        }
    }

    void StartMom()
    {
        MomDialogue momDialogue = ServiceLocator<MomDialogue>.GetService();
        if (momDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartMom();
            Debug.Log("Calling StartMom");
            momDialogue.StartDialogueForCharacter();
            momMessage.Play();
            ShowNotification();
        }
        else
        {
            Debug.Log("queueing StartMom");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(LagStartMom);
            PhoneOnOff.PhoneOff += LagStartMom;
        }
    }

    // Used when queuing dialogue, has a lag before notifying the player about new dialogue
    void LagStartMom()
    {
        GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.RemoveListener(LagStartMom);
        PhoneOnOff.PhoneOff -= LagStartMom;
        new WaitForSeconds(waitUponUpdate);
        MomDialogue momDialogue = ServiceLocator<MomDialogue>.GetService();
        if (momDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartMom();
            Debug.Log("Calling StartMom");
            momDialogue.StartDialogueForCharacter();
            momMessage.Play();
            ShowNotification();
        }
        else
        {
            Debug.Log("queueing StartMom");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(StartMom);
            PhoneOnOff.PhoneOff += LagStartMom;
        }
    }

    void StartFriend()
    {
        FriendDialogue friendDialogue = ServiceLocator<FriendDialogue>.GetService();
        if (friendDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartFriend();
            Debug.Log("Calling StartFriend");
            exitMessagesButton.onClick.RemoveListener(StartFriend);
            friendDialogue.StartDialogueForCharacter();
            if (friendMessage)
            {
                friendMessage.Play();
            }
            ShowNotification();
        }
        else
        {
            Debug.Log("queueing StartFriend");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(LagStartFriend);
            PhoneOnOff.PhoneOff += LagStartFriend;
        }
    }

    // USed when queueing dialogue, has a lag before notifying the player about new dialogue
    void LagStartFriend()
    {
        GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.RemoveListener(LagStartFriend);
        PhoneOnOff.PhoneOff -= LagStartFriend;
        new WaitForSeconds(waitUponUpdate);
        FriendDialogue friendDialogue = ServiceLocator<FriendDialogue>.GetService();
        if (friendDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartFriend();
            Debug.Log("Calling StartFriend");
            exitMessagesButton.onClick.RemoveListener(StartFriend);
            friendDialogue.StartDialogueForCharacter();
            if (friendMessage)
            {
                friendMessage.Play();
            }
            ShowNotification();
        }
        else
        {
            Debug.Log("queueing StartFriend");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(LagStartFriend);
            PhoneOnOff.PhoneOff += LagStartFriend;
        }
    }

    void ShowNotification()
    {
        if (helperText)
        {
            helperText.SetActive(true);
        }
    }

    Action GetActionFromSpeaker(DialogueVariables.PossibleSpeakers speaker)
    {
        switch (speaker)
        {
            case DialogueVariables.PossibleSpeakers.Mom:
                Debug.Log("Getting action: mom");
                return StartMom;

            case DialogueVariables.PossibleSpeakers.Hope:
                Debug.Log("Getting action: hope");
                return StartFriend;

            default:
                Debug.LogError("No method found for variable " + speaker);
                return null;
        }
    }
}
