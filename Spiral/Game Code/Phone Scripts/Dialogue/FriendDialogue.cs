public class FriendDialogue : ACharacterDialogueClass
{
    // The file that is used is the text file not the ink file

    void Awake()
    {
        ServiceLocator<FriendDialogue>.ProvideService(this);
    }

    protected override void OnEnable()
    {
        player = DialogueManager.TryGetPlayer(DialogueVariables.PossibleSpeakers.Hope);
        base.OnEnable();
    }

    public override void StartDialogueForCharacter()
    {
        // Starts dialogueManger and checks INK variable and gets it into unity as usable file (This process might need to be improved)



        DialogueManager dialogue = DialogueManager.GetInstance();

        if (dialogue == null || (player != null && player.isRunning))
        {
            return;
        }

        UpdateEnums(dialogue);
        // plays messages of the serilzed field, the second part is going to be the knot that it goes to.

        if (messageNotification.IsIntroSequence)
        {
            player = DialogueManager.GetInstance().EnterDialogueMode(DialogueVariables.PossibleSpeakers.Hope);
            return;
        }

        if (!DialogueManager.CompletedDialoguesToday.Contains(DialogueVariables.PossibleSpeakers.Hope))
        {
            player = DialogueManager.GetInstance().EnterDialogueMode(DialogueVariables.PossibleSpeakers.Hope);
        }
    }

    public override bool GetDialogueState()
    {
        return true;
    }
}
