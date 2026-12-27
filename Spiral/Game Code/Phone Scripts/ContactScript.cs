using System.Collections.Generic;
using UnityEngine;

public class ContactScript : MonoBehaviour
{
    [SerializeField] Transform contentParent;
    [SerializeField] TextContactScript contactPrefab;

    [SerializeField] ContactManager contactManager;

    /// <summary>
    /// The list of contacts used to display contacts to the player
    /// </summary>
    static LinkedList<ContactData> Contacts = new LinkedList<ContactData>();
    /// <summary>
    /// The set of contacts we've created, used to we do not need to loop to see if Contacts contains a contactData
    /// </summary>
    static HashSet<ContactData> CreatedContacts = new();
    [SerializeField] List<ContactData> ContactsToLoad = new();

    [SerializeField] ChatHistory chatHistory;

    List<TextContactScript> contactEntries = new();

    bool orderChanged = true;
    bool newMessage = true;
    bool listNeedsUpdated { get => orderChanged || newMessage; }

    void Awake()
    {
        DialoguePlayer.OnMessageSent += OnMessageSend;
        transform.parent.parent.gameObject.SetActive(false);

        foreach (ContactData contact in ContactsToLoad)
        {
            contact.Init();
        }

        BuildList();
    }

    void Start()
    {
        // If we've not created any contacts but there's messages in the chat history
        if (CreatedContacts.Count < ChatHistory.history.Count)
        {
            foreach (DialogueVariables.PossibleSpeakers speaker in ChatHistory.history.Keys)
            {
                OnMessageSend(speaker);
            }
        }
    }

    void OnDestroy()
    {
        DialoguePlayer.OnMessageSent -= OnMessageSend;
    }

    // This builds out the contacts and grabs the last message that was sent

    public void BuildList()
    {
        if (!listNeedsUpdated) return;

        if (orderChanged)
        {
            for (int i = 0; i < contactEntries.Count; i++)
            {
                Destroy(contactEntries[i].gameObject);
            }

            contactEntries.Clear();

            foreach (ContactData contact in Contacts)
            {
                string lastText = contact.lastText;
                TextContactScript card = Instantiate(contactPrefab, contentParent);
                card.SetData(contact, lastText, contactManager);
                contactEntries.Add(card);
            }
        }
        else
        {
            contactEntries[0].SetLastText(ContactData.GetContactOfSpeaker(contactEntries[0].contactId).lastText);
        }

        newMessage = false;
        orderChanged = false;
    }

    string GetLastMessage(DialogueVariables.PossibleSpeakers contactId)
    {
        if (chatHistory == null)
        {
            return "";
        }
        var messages = chatHistory.GetMessages(contactId);

        if (messages.Count == 0)
            return "";

        return messages[messages.Count - 1].text;
    }

    public void OnMessageSend(DialogueVariables.PossibleSpeakers speaker)
    {
        ContactData contact = ContactData.GetContactOfSpeaker(speaker);

        if (CreatedContacts.Contains(contact))
        {
            if (Contacts.First.Value != contact)
            {
                // Move the contact up to be the first contact in the list (so most recent messages are first)
                Contacts.Remove(contact);

                orderChanged = true;
            }
        }
        else
        {
            CreatedContacts.Add(contact);
            orderChanged = true;
        }

        if (orderChanged)
        {
            Contacts.AddFirst(contact);
        }

        contact.lastText = GetLastMessage(speaker);

        newMessage = true;
        BuildList();
    }

    public static void ResetData()
    {
        Contacts.Clear();
        CreatedContacts.Clear();
    }
}
