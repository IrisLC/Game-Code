using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

public class OutroScript : MonoBehaviour
{
    [SerializeField] Image ClickToFinish;
    [SerializeField] ContactManager contactManager;
#if UNITY_EDITOR || DEMO_BUILD
    [SerializeField] ContactData Developer;
#endif
#if UNITY_EDITOR || !DEMO_BUILD
    [SerializeField] ContactData Hope;
#endif
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if DEMO_BUILD
        contactManager.OnEnding(Developer);
#else
        contactManager.OnEnding(Hope);
#endif
        ServiceLocator<DialogueManager>.GetService().PlayEnding();
        DialoguePlayer.ConversationFinished += ReadyEnd;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    void ReadyEnd(DialogueVariables.PossibleSpeakers speaker)
    {
        ClickToFinish.gameObject.SetActive(true);
        DialoguePlayer.ConversationFinished -= ReadyEnd;
        InputSystem.onAnyButtonPress.CallOnce(End);
    }

    void End(InputControl control)
    {
        GameManager.LoadLevelType(GameManager.LevelTypes.Credits);
    }
}
