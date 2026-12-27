using UnityEngine;

public static class GameSaveManager
{
    const string FileName = "Game";
    static GameSaveData SaveData;
    public static bool ShouldLoadOffice;
    public static bool ShouldLoadHome;

    public static void SaveGameData()
    {
        if (SaveData == null)
        {
            SaveData = new();
        }

        SaveData.PreSerializeAll();
        GameSaveData.NeedUpdated = true;
        SaveCommands.SaveFile(FileName, JsonUtility.ToJson(SaveData));
    }


    public static GameSaveData LoadGameData(bool UpdateAll = true)
    {
        string data = SaveCommands.LoadFile(FileName);

        if (data == null)
        {
            return null;
        }

        SaveData = JsonUtility.FromJson<GameSaveData>(data);

        if (UpdateAll)
        {
            SaveData.PostSerializeAll();
        }

        GameSaveData.NeedUpdated = false;
        return SaveData;
    }

    public static GameStateData LoadGameState(bool updateSelf = false)
    {
        if (GameSaveData.NeedUpdated)
        {
            if (LoadGameData(false) == null)
            {
                return null;
            }
        }

        if (updateSelf)
        {
            SaveData.gameState.PostSerialize();
        }

        return SaveData.gameState;
    }

    public static ChatHistoryData LoadChatHistory(bool updateSelf = false)
    {
        if (GameSaveData.NeedUpdated)
        {
            if (LoadGameData(false) == null)
            {
                return null;
            }
        }

        if (updateSelf)
        {
            SaveData.chatHistory.PostSerialize();
        }

        return SaveData.chatHistory;
    }

    public static TaskSaveData LoadTaskData(bool updateSelf = false)
    {
        if (GameSaveData.NeedUpdated)
        {
            if (LoadGameData(false) == null)
            {
                return null;
            }
        }

        if (updateSelf)
        {
            SaveData.taskData.PostSerialize();
        }

        return SaveData.taskData;
    }

    public static StressSaveData LoadStressData(bool updateSelf = false)
    {
        if (GameSaveData.NeedUpdated)
        {
            if (LoadGameData(false) == null)
            {
                return null;
            }
        }

        if (updateSelf)
        {
            SaveData.stressData.PostSerialize();
        }

        return SaveData.stressData;
    }
    public static InboxSaveData LoadInboxData(bool updateSelf = false)
    {
        if (GameSaveData.NeedUpdated)
        {
            if (LoadGameData(false) == null)
            {
                return null;
            }
        }

        if (updateSelf)
        {
            SaveData.InboxData.PostSerialize();
        }

        return SaveData.InboxData;
    }
}
