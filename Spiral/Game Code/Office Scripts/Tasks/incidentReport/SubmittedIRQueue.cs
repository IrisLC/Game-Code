
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SubmittedIRQueue : MonoBehaviour
{
    struct IRData
    {
        public IRData(string Name, string Text, bool Completion)
        {
            name = Name;
            text = Text;
            completion = Completion;
        }

        public string name;
        public string text;
        public bool completion;
    }
    static Queue<IRData> SubmittedIRs = new();
    public static string CurrentName { get => SubmittedIRs.Peek().name; }
    public static bool CurrentCompletion { get => SubmittedIRs.Peek().completion; }
    public static bool IsEmpty { get => SubmittedIRs.Count == 0; }

    public static int Count => SubmittedIRs.Count;

    void Awake()
    {
        if (!IsEmpty)
        {
            OnChange();
            Debug.Log("Submitted IR Queue length " + SubmittedIRs.Count);
        }
    }

    public static void AddIncidentReport(string Name, string Text, bool Completion)
    {
        SubmittedIRs.Enqueue(new IRData(Name, Text, Completion));

        if (SubmittedIRs.Count == 1)
        {
            OnChange();
        }
    }

    static void OnChange()
    {
        if (IsEmpty)
        {
            GORegistry.GetObject(GORegistry.KnownKeys.PaperRenderer).GetComponent<TextMeshProUGUI>().SetText("");
        }
        else
        {
            GORegistry.GetObject(GORegistry.KnownKeys.PaperRenderer).GetComponent<TextMeshProUGUI>().SetText(SubmittedIRs.Peek().text);
        }


    }

    public static void RemoveIncidentReport()
    {
        SubmittedIRs.Dequeue();

        OnChange();
    }
}
