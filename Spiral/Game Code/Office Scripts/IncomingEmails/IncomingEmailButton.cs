using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class IncomingEmailButton : TaskListButton
{
    public GameObject email;
    public static event Action EmailOpened;
    public override void OnPointerClick(PointerEventData eventData)
    {

        ServiceLocator<ComputerScript>.GetService().tasksWindow.ChangeItem(email, true);
        EmailOpened?.Invoke();
    }
}
