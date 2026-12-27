using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class TasksWindow : ComputerWindow
{
    /// <summary>
    /// The GameObject that holds the list of tasks that the player has been assigned.
    /// </summary>
    public GameObject TaskBody;
    /// <summary>
    /// The GameObject that holds the print tasks.
    /// </summary>
    public GameObject PrintBody;
    /// <summary>
    /// The GameObject that holds the email tasks.
    /// </summary>
    public GameObject EmailBody;
    /// <summary>
    /// The GameObject that holds the incident report tasks.
    /// </summary>
    public GameObject IncidentBody;

    public GameObject WeatherBody;

    public GameObject PTOBody;

    public GameObject ShippingBody;

    public GameObject EPABody;
    /// <summary>
    /// An enum for the different possible tabs on the computer
    /// </summary>
    [Serializable]
    public enum ComputerPage { Tasks = 0, Emails = 1, Printing = 2, Incidents = 3, Weather = 4, PTO = 5, Shipping = 6, EPA = 7 }

    GameObject ActiveEmail;
    bool isActiveEmailTask;
    GameObject ActiveIR;
    GameObject ActiveWeather;
    GameObject ActivePTO;

    GameObject ActiveShipping;

    GameObject ActiveEPA;

    /// <summary>
    /// Set for Email Data that may be received between Awake and Start methods,
    ///  avoids duplicate data in the event of an email being sent before Start is called
    /// </summary>
    HashSet<IncomingEmailData> EmailDataOnComputer = new();

    List<GameObject> ReceivedEmails = new();

    public static event Action WindowDeleted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        ServiceLocator<TasksWindow>.ProvideService(this);
        TabBodies.Add(TaskBody);
        TabBodies.Add(PrintBody);
        TabBodies.Add(EmailBody);
        TabBodies.Add(IncidentBody);
        TabBodies.Add(WeatherBody);
        TabBodies.Add(PTOBody);
        TabBodies.Add(ShippingBody);
        TabBodies.Add(EPABody);
        EmailDataOnComputer.Clear();

        ParentAwake();

        IncomingEmailSender.EmailSent += OnReceiveEmail;
    }

    protected override void Start()
    {
        base.Start();
        ServiceLocator<ComputerScript>.GetService().tasksWindow = this;

        foreach (IncomingEmailData data in OfficeManager.ReceivedEmails)
        {
            if (EmailDataOnComputer.Contains(data))
            {
                continue;
            }
            GameObject email = IncomingEmailSender.CreateIncomingEmailObject(data);
            IncomingEmailSender.CreateIncomingEmailButton(email, data);
            ReceivedEmails.Add(email);
            email.SetActive(false);
        }
    }

    void OnDestroy()
    {
        IncomingEmailSender.EmailSent -= OnReceiveEmail;
        WindowDeleted?.Invoke();
    }

    void OnReceiveEmail(IncomingEmailData data, GameObject email)
    {
        if (email == null)
        {
            return;
        }

        ReceivedEmails.Add(email);
        EmailDataOnComputer.Add(data);
        email.SetActive(false);
    }

    public override void OpenTab(int tabIndex)
    {
        OpenTab((ComputerPage)tabIndex);
    }

    /// <summary>
    /// Sets the given tab to active, whilst setting all other tabs to inactive
    /// </summary>
    /// <param name="Tab">The tab type to open</param>
    public void OpenTab(ComputerPage Tab)
    {
        Debug.Log("Opening window");
        if (TabBodies.Count == 0) return;
        currentTab = (int)Tab;
        ClearPages();

        switch (Tab)
        {
            case ComputerPage.Emails:
                EmailBody.SetActive(true);
                UpdateTask(ActiveEmail, ATask.TaskType.Email);
                break;
            case ComputerPage.Incidents:
                IncidentBody.SetActive(true);
                UpdateTask(ActiveIR, ATask.TaskType.IncidentReport);
                break;
            case ComputerPage.Printing:
                PrintBody.SetActive(true);
                break;
            case ComputerPage.Tasks:
                TaskBody.SetActive(true);
                break;
            case ComputerPage.Weather:
                WeatherBody.SetActive(true);
                UpdateTask(ActiveWeather, ATask.TaskType.Weather);
                break;
            case ComputerPage.PTO:
                PTOBody.SetActive(true);
                UpdateTask(ActivePTO, ATask.TaskType.PTO);
                break;
            case ComputerPage.Shipping:
                ShippingBody.SetActive(true);
                UpdateTask(ActiveShipping, ATask.TaskType.PTO);
                break;
            case ComputerPage.EPA:
                EPABody.SetActive(true);
                UpdateTask(ActiveEPA, ATask.TaskType.EPA);
                break;
            default:
                Debug.LogWarning("Tab type is not implemented");
                break;
        }
    }
    /// <summary>
    /// Opens the task tab
    /// </summary>
    public void OpenTasks() => OpenTab(ComputerPage.Tasks);
    /// <summary>
    /// Opens the email tab
    /// </summary>
    public void OpenEmails() => OpenTab(ComputerPage.Emails);
    /// <summary>
    /// Opens the incident report tab
    /// </summary>
    public void OpenIncidents() => OpenTab(ComputerPage.Incidents);
    /// <summary>
    /// Opens the printing tab
    /// </summary>
    public void OpenPrinting() => OpenTab(ComputerPage.Printing);

    public void OpenWeather() => OpenTab(ComputerPage.Weather);

    public void OpenPTO() => OpenTab(ComputerPage.PTO);

    public void OpenShipping() => OpenTab(ComputerPage.Shipping);

    public void OpenEPA() => OpenTab(ComputerPage.EPA);

    /// <summary>
    /// Goes from one active task to the adjacent active task of the same type, either next or previous.
    /// </summary>
    /// <param name="isIncrementing">true if the player is going to the next element, false if going to previous element</param>
    public void ChangeItem(GameObject gameObject, bool incomingEmail = false)
    {
        ComputerPage page = (ComputerPage)currentTab;

        if ((page == ComputerPage.Emails && incomingEmail) || OfficeManager.IsInIntro)
        {
            foreach (GameObject email in TaskManager.GetTaskTypeList(ATask.TaskType.Email))
            {
                email.SetActive(false);
            }
            foreach (GameObject email in ReceivedEmails)
            {
                email.SetActive(false);
            }

            gameObject.SetActive(true);
            ActiveEmail = gameObject;
            isActiveEmailTask = false;
        }
        else
        {
            List<GameObject> TypeList = TaskManager.GetTaskTypeList((ATask.TaskType)page);
            // Grabs the proper index to modify
            int index = TypeList.IndexOf(gameObject);

            UpdateTask((ATask.TaskType)page, ref index);
        }
    }

    /// <summary>
    /// Sets the task found at the given index of the relevant TypeList to active whilst setting all other tasks in the list to inactive.
    /// </summary>
    /// <param name="taskType">The type of task being updated</param>
    /// <param name="taskIndex">The index of the TypeList for the corresponding task</param>
    void UpdateTask(ATask.TaskType taskType, ref int taskIndex)
    {
        List<GameObject> TypeList = TaskManager.GetTaskTypeList(taskType);
        if (TypeList.Count == 0) return;
        taskIndex = Mathf.Clamp(taskIndex, 0, TypeList.Count - 1);
        GameObject active = null;
        for (int i = 0; i < TypeList.Count; i++)
        {
            if (i != taskIndex)
            {
                TypeList[i].SetActive(false);
            }
            else
            {
                TypeList[i].SetActive(true);
                active = TypeList[i];
            }
        }

        switch (taskType)
        {
            case ATask.TaskType.Email:
                ActiveEmail = active;
                isActiveEmailTask = true;
                foreach (GameObject email in ReceivedEmails)
                {
                    email.SetActive(false);
                }
                break;
            case ATask.TaskType.IncidentReport:
                ActiveIR = active;
                break;
            case ATask.TaskType.Weather:
                ActiveWeather = active;
                GORegistry.GetObject(GORegistry.KnownKeys.WeatherHolder).SetActive(true);
                break;
            case ATask.TaskType.PTO:
                ActivePTO = active;
                break;
            case ATask.TaskType.Shipping:
                ActiveShipping = active;
                break;
            case ATask.TaskType.EPA:
                ActiveEPA = active;
                break;

        }
    }

    /// <summary>
    /// Sets the task corresponding to the given GameObject to active whilst setting all other tasks in the list to inactive.
    /// </summary>
    /// <param name="Prefab">The gameObject being set to active (should already be in a typeList)</param>
    /// <param name="taskType">The type of task being updated</param>
    public void UpdateTask(GameObject Prefab, ATask.TaskType taskType)
    {
        if (taskType == ATask.TaskType.Email && !isActiveEmailTask)
        {
            HideAllEmails();

            Prefab?.SetActive(true);

            return;
        }

        List<GameObject> TypeList = TaskManager.GetTaskTypeList(taskType);
        if (TypeList.Count == 0) return;

        Assert.IsTrue(TypeList.Contains(Prefab) || Prefab == null, "Prefab not found in TypeList");

        for (int i = 0; i < TypeList.Count; i++)
        {
            if (Prefab != TypeList[i])
            {
                TypeList[i].SetActive(false);
            }
            else
            {
                TypeList[i].SetActive(true);
            }
        }

        switch (taskType)
        {
            case ATask.TaskType.Email:
                ActiveEmail = Prefab != null ? Prefab : TypeList[0];
                isActiveEmailTask = true;
                break;
            case ATask.TaskType.IncidentReport:
                ActiveIR = Prefab != null ? Prefab : TypeList[0];
                break;
            case ATask.TaskType.Print:
                // PrintIndex = TypeList.IndexOf(Prefab);
                break;
            case ATask.TaskType.Weather:
                if (ActiveWeather != null || Prefab != null)
                {
                    GORegistry.GetObject(GORegistry.KnownKeys.WeatherHolder).SetActive(true);
                }
                ActiveWeather = Prefab != null ? Prefab : TypeList[0];
                break;
            case ATask.TaskType.PTO:
                ActivePTO = Prefab != null ? Prefab : TypeList[0];
                break;
            case ATask.TaskType.Shipping:
                ActiveShipping = Prefab != null ? Prefab : TypeList[0];
                break;
            case ATask.TaskType.EPA:
                ActiveEPA = Prefab != null ? Prefab : TypeList[0];
                break;
        }
    }

    /// <summary>
    /// Since weather tasks' submit buttons aren't in the prefab, 
    /// this script is called by the submit buttons on the task window 
    /// and submits the currently active task
    /// </summary>
    /// <param name="AsPredicted">true iff the player said the weather was as predicted</param>
    public void SubmitWeather(bool AsPredicted)
    {
        if (TaskManager.GetTaskTypeList(ATask.TaskType.Weather).Count == 0) return;
        WeatherTask task = ActiveWeather.GetComponent<WeatherTask>();
        task.playerInput = AsPredicted;
        task.Submit();
        GORegistry.GetObject(GORegistry.KnownKeys.WeatherHolder).SetActive(false);
    }

    public void HideAllEmails()
    {
        foreach (GameObject email in TaskManager.GetTaskTypeList(ATask.TaskType.Email))
        {
            email.SetActive(false);
        }
        foreach (GameObject email in ReceivedEmails)
        {
            email.SetActive(false);
        }
    }
}
