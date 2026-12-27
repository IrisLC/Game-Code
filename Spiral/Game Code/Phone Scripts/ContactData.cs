using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ContactData", menuName = "Scriptable Objects/ContactData")]
public class ContactData : ScriptableObject
{
    /// <summary>
    /// The speaker
    /// </summary>
    public DialogueVariables.PossibleSpeakers id;
    public string displayName;
    [NonSerialized] public string lastText;
    public Sprite profile;

    /// <summary>
    /// A set of all created ContactDatas
    /// </summary>
    static HashSet<ContactData> Contacts = new();

    public void Init()
    {
        Contacts.Add(this);
    }

    public void ResetData()
    {
        lastText = "";
    }

    public static ContactData GetContactOfSpeaker(DialogueVariables.PossibleSpeakers speaker)
    {
        foreach (ContactData contact in Contacts)
        {
            if (contact.id == speaker)
            {
                return contact;
            }
        }

        return null;
    }
}
