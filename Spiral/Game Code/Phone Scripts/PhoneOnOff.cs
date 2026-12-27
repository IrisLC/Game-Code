using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PhoneOnOff : MonoBehaviour
{

    [SerializeField] GameObject helperText;

    [SerializeField] AudioSource phoneOnAudio;

    [SerializeField] AudioSource phoneOffAudio;

    [SerializeField] AudioSource phoneButtonPressed;

    [SerializeField] GameObject tablePhone;
    [SerializeField] List<GameObject> Tabs;

    [SerializeField] float gameSpeed = .5f;

    public bool phoneOn { get; private set; }

    public delegate void PhoneToggled();
    public static event PhoneToggled PhoneOn;
    public static event PhoneToggled PhoneOff;

    CursorLockMode previousLockMode;
    bool wasCursorVisible;

    System.Action<InputAction.CallbackContext> PhoneLambda;

    void Awake()
    {
        ServiceLocator<PhoneOnOff>.ProvideService(this);
        PhoneLambda = (context) => OnOffPressed();
        OfficeManager.OnDayStart += OpenHomeScreen;
    }

    void Start()
    {
        GORegistry.GetObject(GORegistry.KnownKeys.PhoneUI).GetComponent<Canvas>().enabled = false;
    }

    void OnEnable()
    {

        // This will only not be the case when in editor and starting the game in an office scene
        if (!GameManager.PlayerInputInitialized)
        {
            GameManager.SetupInputs();
        }

        GameManager.OfficeInputs.OpenPhone.performed += PhoneLambda;

    }

    void OnDisable()
    {

        GameManager.OfficeInputs.OpenPhone.performed -= PhoneLambda;
    }

    void OnDestroy()
    {
        OfficeManager.OnDayStart -= OpenHomeScreen;
    }

    void OnOffPressed()
    {

        if (GORegistry.GetObject(GORegistry.KnownKeys.PhoneUI).GetComponent<Canvas>().enabled == false
            && GORegistry.GetObject(GORegistry.KnownKeys.PauseUI).activeInHierarchy == false)
        {
            TurnPhoneOn();
        }
        else
        {
            TurnPhoneOff();
        }
    }

    public void TurnPhoneOn()
    {
        if (phoneOnAudio != null)
        {
            phoneOnAudio?.Play();
        }

        if (tablePhone != null)
        {
            tablePhone.SetActive(false);
        }

        GORegistry.GetObject(GORegistry.KnownKeys.PhoneUI).GetComponent<Canvas>().enabled = true;

        if (helperText != null)
        {
            helperText.SetActive(false);
        }

        if (OfficeManager.TimeLeftInDay != null)
        {
            OfficeManager.TimeLeftInDay.Speed = gameSpeed;
        }

        OfficeCamera camera = ServiceLocator<OfficeCamera>.GetService();
        if (camera != null)
        {
            camera.enabled = false;
        }

        phoneOn = true;
        PhoneOn?.Invoke();

        previousLockMode = Cursor.lockState;
        Cursor.lockState = CursorLockMode.Confined;
        wasCursorVisible = Cursor.visible;
        Cursor.visible = true;
    }

    public void TurnPhoneOff()
    {
        if (phoneOffAudio != null)
        {
            phoneOffAudio.Play();
        }
        if (tablePhone != null)
        {
            tablePhone.SetActive(true);
        }
        GORegistry.GetObject(GORegistry.KnownKeys.PhoneUI).GetComponent<Canvas>().enabled = false;

        if (OfficeManager.TimeLeftInDay != null)
        {
            OfficeManager.TimeLeftInDay.Speed = 1f;
        }

        OfficeCamera camera = ServiceLocator<OfficeCamera>.GetService();
        if (camera != null)
        {
            camera.enabled = true;
        }

        phoneOn = false;

        PhoneOff?.Invoke();
        Cursor.lockState = previousLockMode;
        Cursor.visible = wasCursorVisible;
    }

    void OpenHomeScreen()
    {
        foreach (GameObject tab in Tabs)
        {
            if (tab)
            {
                tab.SetActive(false);
            }
        }
        GORegistry.GetObject(GORegistry.KnownKeys.PhoneHomeScreen).SetActive(true);
    }

    /// <summary>
    /// Switches the active state of the supplied tab and main
    /// </summary>
    /// <param name="Tab">The tab to switch active</param>
    public void ToggleTab(GameObject Tab)
    {
        Tab.SetActive(!Tab.activeInHierarchy);
        GameObject homeScreen = GORegistry.GetObject(GORegistry.KnownKeys.PhoneHomeScreen);
        homeScreen.SetActive(!homeScreen.activeInHierarchy);
    }

    /// <summary>
    /// Turns texts on, contacts off, and the supplied contact on
    /// </summary>
    /// <param name="Contact"></param>
    public void TextContactOn(GameObject Contact)
    {
        if (phoneButtonPressed != null)
        {
            phoneButtonPressed.Play();
        }
        //Turns off both mom and hope
        GORegistry.GetObject(GORegistry.KnownKeys.Mom).SetActive(false);
        GORegistry.GetObject(GORegistry.KnownKeys.Friend).SetActive(false);
        //Turn on texts and the message object
        GORegistry.GetObject(GORegistry.KnownKeys.Texts).SetActive(true);
        Contact?.SetActive(true);
        //turn off the contacts page
        GORegistry.GetObject(GORegistry.KnownKeys.Contacts).SetActive(false);
    }
    public void MessageOff()
    {
        GORegistry.GetObject(GORegistry.KnownKeys.Contacts).SetActive(true);
        GORegistry.GetObject(GORegistry.KnownKeys.Texts).SetActive(false);
        GORegistry.GetObject(GORegistry.KnownKeys.Mom).SetActive(false);
        GORegistry.GetObject(GORegistry.KnownKeys.Friend).SetActive(false);
    }
}
