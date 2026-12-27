using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class GameSaveData
{
    public static bool NeedUpdated = true;
    public GameStateData gameState = new();
    public ChatHistoryData chatHistory = new();
    public TaskSaveData taskData = new();
    public StressSaveData stressData = new();
    public InboxSaveData InboxData = new();


    public GameSaveData()
    {
        NeedUpdated = true;
    }

    public void PreSerializeAll()
    {
        gameState.PreSerialize();
        chatHistory.PreSerialize();
        taskData.PreSerialize();
        stressData.PreSerialize();
        InboxData.PreSerialize();
    }

    public void PostSerializeAll()
    {
        gameState.PostSerialize();
        chatHistory.PostSerialize();
        taskData.PostSerialize();
        stressData.PostSerialize();
        InboxData.PostSerialize();
    }
}

[Serializable]
public class GameStateData : ISaveData
{
    public GameStateData() { }

    public GameManager.Days CurrentDay;
    public GameManager.LevelTypes CurrentLevel;
    public bool HasTutorialPlayed;

    public void PreSerialize()
    {
        CurrentDay = GameManager.CurrentDay;
        CurrentLevel = GameManager.CurrentLevelType;
        HasTutorialPlayed = GameManager.HasPlayedTutorial;
    }

    public void PostSerialize()
    {
        GameManager.CurrentLevelType = CurrentLevel;
        GameManager.HasPlayedTutorial = HasTutorialPlayed;
    }
}

[Serializable]
public class ChatHistoryData : ISaveData
{
    [SerializeField] Dictionary<DialogueVariables.PossibleSpeakers, List<ChatMessage>> history = new();
    public ChatHistoryData() { }

    public void PreSerialize()
    {
        history = ChatHistory.history;
        foreach (List<ChatMessage> chatMessages in history.Values)
        {
            foreach (ChatMessage message in chatMessages)
            {
                message.shouldBeRebuilt = true;
            }
        }
    }

    public void PostSerialize()
    {
        ChatHistory.history = history;
    }


}

[Serializable]
public class TaskSaveData : ISaveData
{
    public List<Hash128> AssignedBlockIDs = new();
    public List<string> CompletedTasks = new();

    public TaskSaveData() { }

    public void PreSerialize()
    {
        TaskManager taskManager = ServiceLocator<TaskManager>.GetService();
        if (taskManager == null) return;

        AssignedBlockIDs.Clear();
        foreach (TaskBlock block in taskManager.AssignedBlocks)
        {
            AssignedBlockIDs.Add(block.GetID());
        }

        CompletedTasks.Clear();
        foreach (string task in taskManager.CompletedTasks)
        {
            CompletedTasks.Add(task);
        }
    }
    public void PostSerialize()
    {
        TaskManager taskManager = ServiceLocator<TaskManager>.GetService();
        if (taskManager == null) return;

        taskManager.SetAssignedBlocks(AssignedBlockIDs);

        foreach (string task in CompletedTasks)
        {
            taskManager.CompletedTasks.Add(task);
        }
    }
}

[Serializable]
public class StressSaveData : ISaveData
{
    public float SleepStressModifier;
    public StressSaveData() { }

    public void PreSerialize()
    {
        SleepStressModifier = StressManager.sleepPunishment;
    }

    public void PostSerialize()
    {
        StressManager.sleepPunishment = SleepStressModifier;
    }
}

[Serializable]
public class InboxSaveData : ISaveData
{
    public List<string> EmailInbox = new();
    public InboxSaveData() { }

    public void PreSerialize()
    {
        EmailInbox.Clear();
        foreach (IncomingEmailData data in OfficeManager.ReceivedEmails)
        {
            EmailInbox.Add(JsonUtility.ToJson(data));
        }
    }
    public void PostSerialize()
    {
        OfficeManager.ReceivedEmails.Clear();

        foreach (string data in EmailInbox)
        {
            IncomingEmailData email = ScriptableObject.CreateInstance<IncomingEmailData>();
            JsonUtility.FromJsonOverwrite(data, email);
            OfficeManager.ReceivedEmails.Add(email);
        }
    }
}