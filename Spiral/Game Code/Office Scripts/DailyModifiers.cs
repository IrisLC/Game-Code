using System.Collections.Generic;
using UnityEngine;

public class DailyModifiers : MonoBehaviour
{
    [Header("Scriptable Object")]
    [Tooltip("Optional. Overrides any manual values with values in provided object. Values not in object will be defaulted to Manual Values")]
    public DayModifierObject ModifiersSO;


    [Header("Task Data")]
    /// <summary>
    /// The list of prefabs that will be the tasks the player must fill out
    /// </summary>
    [SerializeField] internal List<TaskBlock> TasksToCreate;
    [SerializeField] internal Dictionary<int, CoworkerSpawnData> CoworkersToday;
    [SerializeField] internal List<IncomingEmailData> IncomingEmailsToday;

    [Header("Misc")]
    /// <summary>
    /// Whether or not the current scene should have the tutorial information.
    /// </summary>
    [SerializeField] internal bool IsTutorial = false;
    void Awake()
    {
        ServiceLocator<DailyModifiers>.ProvideService(this);
        ServiceLocator<GameManager>.GetService().SetDailyModifiers();
    }

    public void SetupModifiers()
    {
        //Sets variables to non empty values in the scriptable object
        if (ModifiersSO != null)
        {
            if (ModifiersSO.TasksToCreate != null)
            {
                TasksToCreate = ModifiersSO.TasksToCreate;
                CoworkersToday = ModifiersSO.CoworkersToday;
                IncomingEmailsToday = ModifiersSO.EmailsToSendToday;
            }

            IsTutorial = !ModifiersSO.IsTutorial ? ModifiersSO.IsTutorial : IsTutorial;
        }
    }

    /// <summary>
    /// Returns the list of prefabs that will be the tasks the player must fill out
    /// </summary>
    public List<TaskBlock> GetTasks()
    {
        return TasksToCreate;
    }

    /// <summary>
    /// Returns whether or not the current scene should have the tutorial information.
    /// </summary>
    public bool GetIsTutorial()
    {
        return IsTutorial;
    }
}
