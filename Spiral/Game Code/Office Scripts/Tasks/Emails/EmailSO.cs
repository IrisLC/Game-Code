using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EmailSO", menuName = "Scriptable Objects/EmailSO")]
public class EmailSO : TaskSO
{
    /// <summary>
    /// The RequiredWord for each drop box
    /// </summary>
    public List<EmailLogic.WordTypes> BoxRequiredWords;

    /// <summary>
    /// The dictionary of word bank entries that will be passed to the TaskFactory
    /// </summary>
    [SerializeField] public Dictionary<string, EmailTaskFactory.DraggableWordInfo> WordBankWords = new Dictionary<string, EmailTaskFactory.DraggableWordInfo>();

    /// <summary>
    /// Assigns values to all stored variables
    /// </summary>
    /// <param name="rawText">the body text of the email</param>
    /// <param name="name">the name of the task</param>
    /// <param name="description">the description given to the player as to the purpose of the email</param>
    /// <param name="boxRequiredWords">the list of requiredWords for each drop box</param>
    /// <param name="wordBankWords">The dictionary of word bank entries that will be passed to the TaskFactory, 
    ///                               stored as a list of WordBankDictionaryEntry</param>
    public void Create(string rawText, string name, string description,
        List<EmailLogic.WordTypes> boxRequiredWords,
        Dictionary<string, EmailTaskFactory.DraggableWordInfo> wordBankWords)
    {
        taskType = ATask.TaskType.Email;

        RawText = rawText;
        Name = name;
        Description = description;
        BoxRequiredWords = boxRequiredWords;
        WordBankWords = wordBankWords;
    }
}
