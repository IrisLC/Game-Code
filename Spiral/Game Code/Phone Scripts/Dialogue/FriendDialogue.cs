using System.Diagnostics;

public class FriendDialogue : ACharacterDialogueClass
{
    // The file that is used is the text file not the ink file

    void Awake()
    {
        ServiceLocator<FriendDialogue>.ProvideService(this);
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
        switch (HopeHighestCompletedDialogue)
        {
            case HopeCompletedDay.Hope0:
                if (!DialogueManager.completedDialogues.Contains("hope1"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("hope1");
                }
                break;
            case HopeCompletedDay.Hope1:
                if (!DialogueManager.completedDialogues.Contains("hope21"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("hope21");
                }
                break;
        }

        if (messageNotification.IsIntroSequence)
        {
            player = DialogueManager.GetInstance().EnterDialogueMode("hopet1");
        }
    }

    public override bool GetDialogueState()
    {
        return true;
    }
}
