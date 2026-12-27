using UnityEngine;
using UnityEngine.EventSystems;

public class Choice : MonoBehaviour, IPointerClickHandler
{
    [HideInInspector] public int choiceNum;
    public void OnPointerClick(PointerEventData eventData)
    {
        ServiceLocator<DialogueManager>.GetService().MakeChoice(choiceNum);
    }
}
