using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using System.Linq;

[CreateAssetMenu(fileName = "TaskBlock", menuName = "Scriptable Objects/TaskBlock")]
public class TaskBlock : ScriptableObject
{
    public List<GameObject> TaskList;
    [NonSerialized] public HashSet<TaskPrefab> Tasks = new();

    [Header("Due Dates")]
    public GameManager.Days DayDue;
    [Range(ClockCalc.startHour, ClockCalc.endHour)]
    public int HourDue;
    [Range(0, 59)]
    public int MinuteDue;


    public void Init()
    {
        Tasks.Clear();
        foreach (GameObject go in TaskList)
        {
            ATask task = go.GetComponentInChildren<ATask>();
            Assert.IsNotNull(task, $"GameObject {go.name} must have an ATask component.");
            TaskPrefab taskPrefab = new TaskPrefab(go, task);
            Tasks.Add(taskPrefab);
        }
    }
    public int GetTaskCount(ATask.TaskType type)
    {
        return TaskList.Count(go =>
        {
            if (go == null)
                return false;

            ATask task = go.GetComponentInChildren<ATask>();
            return task != null && task.Type == type;
        });
    }

}
