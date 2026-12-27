using UnityEngine;


public class ComputerScript : MonoBehaviour
{
    public TasksWindow tasksWindow;
    /// <summary>
    /// The button to close the computer
    /// </summary>
    public GameObject ExitButton;

    /// <summary>
    /// Whether or not the computer is on
    /// </summary>
    public bool IsComputerOn { get; private set; }

    /// <summary>
    /// A type of event fired when the computer is turned on or off.
    /// </summary>
    public delegate void ComputerModified();
    /// <summary>
    /// The event fired when the computer is turned on.
    /// </summary>
    public static event ComputerModified ComputerTurnedOn;
    /// <summary>
    /// The event fired when the computer is turned off.
    /// </summary>
    public static event ComputerModified ComputerTurnedOff;

    void Awake()
    {
        ServiceLocator<ComputerScript>.ProvideService(this);
    }

    /// <summary>
    /// Method that handles behavior when the players closes the computer
    /// </summary>
    public void ExitComputer()
    {
        IsComputerOn = false;
        GORegistry.GetObject(GORegistry.KnownKeys.ComputerUI).SetActive(false);
        ComputerTurnedOff?.Invoke();
    }

    /// <summary>
    /// Method that handles behavior when the players opens the computer
    /// </summary>
    public void OpenComputer()
    {
        IsComputerOn = true;
        GameObject computerUI = GORegistry.GetObject(GORegistry.KnownKeys.ComputerUI);
        computerUI.SetActive(true);
        computerUI.GetComponent<Canvas>().enabled = true;
        InvokeComputerOn();
    }

    public static void InvokeComputerOn()
    {
        ComputerTurnedOn?.Invoke();
    }


}
