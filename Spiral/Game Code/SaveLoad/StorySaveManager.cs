public static class StorySaveManager
{
    const string FileName = "Story";

    public static void SaveStory()
    {
        if (DialogueManager.story == null)
        {
            DialogueManager.CreateStory();
        }

        SaveCommands.SaveFile(FileName, DialogueManager.story.state.ToJson());
    }

    public static void LoadStory()
    {
        if (DialogueManager.story == null)
        {
            DialogueManager.CreateStory();
        }

        if (SaveCommands.IsSaveEmpty())
        {
            return;
        }

        DialogueManager.story.state.LoadJson(SaveCommands.LoadFile(FileName));
    }

    public static void EraseStory()
    {
        SaveCommands.DeleteFile(FileName);
    }

    public static bool IsEmpty()
    {
        if (SaveCommands.IsSaveEmpty())
        {
            return true;
        }

        return SaveCommands.LoadFile(FileName).Length == 0;
    }
}
