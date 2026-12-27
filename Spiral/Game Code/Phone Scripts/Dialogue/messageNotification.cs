using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class messageNotification : MonoBehaviour
{
    [SerializeField] GameObject momMessage;
    [SerializeField] GameObject friendMessage;
    [SerializeField] GameObject helperText;
    bool hasBeenSeen = false;
    public bool isFirstTime;

    public float waitUponUpdate;

    [SerializeField] Dictionary<GameManager.Days, Dictionary<float, List<DialogueVariables.PossibleSpeakers>>> StartDialogues = new();

    Queue<DialogueVariables.PossibleSpeakers> speakerQueue = new();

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
    }

    public void QueueSpeakers() {
        Dictionary<float, List<DialogueVariables.PossibleSpeakers>> dayDialogue = new();
        dayDialogue = StartDialogues[GameManager.CurrentDay];
        foreach (float percent in dayDialogue.Keys)
        {
            OfficeManager.AddPercentNotify(percent);
            if (dayDialogue.TryGetValue(percent, out List<DialogueVariables.PossibleSpeakers> speakers))
            {
                foreach (DialogueVariables.PossibleSpeakers speaker in speakers)
                {
                    speakerQueue.Enqueue(speaker);
                }
            }
        }
        Debug.Log(speakerQueue.Count);
        Debug.Log((string.Join(", ", speakerQueue)));
    }

    void OnEnable()
    {
        OfficeManager.PercentNotify += CheckNotify;
    }

    void OnDisable()
    {
        OfficeManager.PercentNotify -= CheckNotify;
    }

    /// <summary>
    /// Upon the PercentNotify event being fired, checks if it is a percentage this has been waiting for. 
    /// If so starts relevant dialogue.
    /// </summary>
    /// <param name="percent">the percent through the day that caused a notify event to be fired</param>
    public void CheckNotify(float percent)
    {
        Dictionary<float, List<DialogueVariables.PossibleSpeakers>> dayDialogue = new();
        dayDialogue = StartDialogues[GameManager.CurrentDay];
        if (speakerQueue.Count == 0) return;
        
        if (dayDialogue.TryGetValue(percent, out List<DialogueVariables.PossibleSpeakers> speakers))
        {
            foreach (DialogueVariables.PossibleSpeakers speaker in speakers)
            {
                GetActionFromSpeaker(speaker)?.Invoke();
            }
        }
    }

    void StartMom()
    {
        MomDialogue momDialogue = ServiceLocator<MomDialogue>.GetService();
        if (momDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartMom();
            Debug.Log("Calling StartMom");
            speakerQueue.Dequeue();
            momDialogue.StartDialogueForCharacter();
            ShowTutorial();
        }
        else
        {
// START code from other programmers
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
            speakerQueue.Dequeue();
            momDialogue.StartDialogueForCharacter();
            ShowTutorial();
        }
        else
        {
            Debug.Log("queueing StartMom");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(StartMom);
            PhoneOnOff.PhoneOff += LagStartMom;
        }
    }
// END code from other programmers

    void StartFriend()
    {
        FriendDialogue friendDialogue = ServiceLocator<FriendDialogue>.GetService();
        if (friendDialogue.GetDialogueState())
        {
            ACharacterDialogueClass.StartFriend();
            Debug.Log("Calling StartFriend");
            exitMessagesButton.onClick.RemoveListener(StartFriend);
            speakerQueue.Dequeue();
            friendDialogue.StartDialogueForCharacter();
// NOTE: All code below here is from other programmers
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
            speakerQueue.Dequeue();
            friendDialogue.StartDialogueForCharacter();
        }
        else
        {
            Debug.Log("queueing StartFriend");
            GORegistry.GetObject(GORegistry.KnownKeys.exitPhone).GetComponent<Button>().onClick.AddListener(LagStartFriend);
            PhoneOnOff.PhoneOff += LagStartFriend;
        }
    }

    void ShowTutorial()
    {
        if (hasBeenSeen == false && isFirstTime == true)
        {
            helperText.SetActive(true);
            hasBeenSeen = true;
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
