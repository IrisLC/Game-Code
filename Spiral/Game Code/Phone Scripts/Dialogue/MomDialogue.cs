using UnityEngine;

public class MomDialogue : ACharacterDialogueClass
{

    void Awake()
    {
        ServiceLocator<MomDialogue>.ProvideService(this);
    }

    // The file that is used is the text file not the ink file

    public override void StartDialogueForCharacter()
    {
        // starts dialogueManger and checks INK variable and gets it into unity as usable file (This process might need to be improved)

        DialogueManager dialogue = DialogueManager.GetInstance();


        if (dialogue == null || (player != null && player.isRunning))
        {
            return;
        }

        UpdateEnums(dialogue);
        // plays messages of the serilzed field, the second part is going to be the knot that it goes to.
        switch (MomHighestCompletedDialogue)
        {
            case MomCompletedDay.Mom0:
                if (!DialogueManager.completedDialogues.Contains("mom1"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("mom1");
                }
                break;

            case MomCompletedDay.Mom1:
                if (HopeHighestCompletedDialogue == HopeCompletedDay.Hope1 && !DialogueManager.completedDialogues.Contains("mom21"))
                {
                    Debug.Log("Starting mom day 2");
                    player = DialogueManager.GetInstance().EnterDialogueMode("mom21");
                }
                break;

            case MomCompletedDay.Mom2:
                if (!DialogueManager.completedDialogues.Contains("mom31"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("mom31");
                }
                break;

            case MomCompletedDay.Mom3:
                if (!DialogueManager.completedDialogues.Contains("mom41"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("mom41");
                }
                break;

            case MomCompletedDay.Mom4:
                if (!DialogueManager.completedDialogues.Contains("mom51"))
                {
                    player = DialogueManager.GetInstance().EnterDialogueMode("mom51");
                }
                break;
        }
    }

    public override bool GetDialogueState()
    {

        DialogueManager dialogue = DialogueManager.GetInstance();


        if (dialogue == null || (player != null && player.isRunning))
        {
            return false;
        }

        UpdateEnums(dialogue);
        // plays messages of the serilzed field, the second part is going to be the knot that it goes to.
        switch (MomHighestCompletedDialogue)
        {
            case MomCompletedDay.MomNotStarted:
                return true;

            case MomCompletedDay.Mom0:
                if (HopeHighestCompletedDialogue == HopeCompletedDay.Hope1 && !DialogueManager.dialogueVariables.variables["mom4Done"])
                {
                    Debug.Log("Can start mom day 2");
                    return true;
                }
                return false;

                //case MomCompletedDay.Mom2:
                //    if (!DialogueManager.completedDialogues.Contains("mom31"))
                //    {
                //        player = DialogueManager.GetInstance().EnterDialogueMode("mom31");
                //    }
                //    break;

                //case MomCompletedDay.Mom3:
                //    if (!DialogueManager.completedDialogues.Contains("mom41"))
                //    {
                //        player = DialogueManager.GetInstance().EnterDialogueMode("mom41");
                //    }
                //    break;

                //case MomCompletedDay.Mom4:
                //    if (!DialogueManager.completedDialogues.Contains("mom51"))
                //    {
                //        player = DialogueManager.GetInstance().EnterDialogueMode("mom51");
                //    }
                //    break;
        }
        return true;
    }
}
