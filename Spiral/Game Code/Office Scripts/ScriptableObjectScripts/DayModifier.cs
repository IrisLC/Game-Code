using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A Scriptable object that can be slotted into a DailyModifier component. 
///  Allows for asset saving of changes to modifiers throughout days.
/// </summary>
[CreateAssetMenu(fileName = "DayModifierObject", menuName = "Scriptable Objects/DayModifierObject")]
public class DayModifierObject : ScriptableObject
{
    /// <summary>
    /// The list of prefabs that will be the tasks the player must fill out
    /// </summary>
    public List<TaskBlock> TasksToCreate = new();
    [SerializeField] public Dictionary<int, CoworkerSpawnData> CoworkersToday = new();
    public List<IncomingEmailData> EmailsToSendToday = new();

    /// <summary>
    /// Whether or not the current scene should have the tutorial information.
    /// </summary>
    public bool IsTutorial;
}
