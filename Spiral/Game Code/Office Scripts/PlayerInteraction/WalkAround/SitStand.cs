using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SitStand : Interactable
{
    GameObject standBody;
    Camera standCamera;
    Camera sitCamera;
    Transform startingTransform;
    [SerializeField] float distFromCamera;
    [SerializeField] Transform parentCanvas;
    [SerializeField] GameObject defaultSitText;
    [SerializeField] GameObject defaultStandText;
    [SerializeField] GameObject anxietyText;
    [SerializeField] GameObject helperArrows;

    private float helperArrowTime = 3.5f;

    public static bool DisableStanding;

    public static bool standing = false;

    void Awake()
    {
        type = InteractionType.LookAt;
        remainOnInteraction = true;
        ServiceLocator<SitStand>.ProvideService(this);
    }

    void OnEnable()
    {
        if (!GameManager.PlayerInputInitialized)
        {
            GameManager.SetupInputs();
        }

        GameManager.OfficeInputs.EnterSpiral.performed += EnterSpiral;

    }

    void OnDisable()
    {
        GameManager.OfficeInputs.EnterSpiral.performed -= EnterSpiral;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        standBody = GORegistry.GetObject(GORegistry.KnownKeys.WalkBody);
        standCamera = GORegistry.GetObject(GORegistry.KnownKeys.StandCamera).GetComponent<Camera>();
        sitCamera = ServiceLocator<OfficeCamera>.GetService().mCamera;

        if (standBody != null)
        {
            startingTransform = standBody.transform;
            standBody.SetActive(OfficeManager.IsInIntro);
        }

        if (standCamera != null)
        {
            standCamera.enabled = OfficeManager.IsInIntro;
            sitCamera.gameObject.SetActive(!OfficeManager.IsInIntro);
        }

        if (OfficeManager.IsInIntro)
        {
            Use();
        }

    }

    public void unpauseCheck()
    {
        if (!standing)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            // 2. Perform the raycast
            if (Physics.Raycast(ray, out hit))
            {
                // 3. Check if the ray hit *this* specific GameObject
                if (hit.transform == this.transform)
                {
                    defaultSitText.SetActive(true);
                    if (StressManager.CurrentStressStage == StressManager.TotalStressStages)
                    {
                        anxietyText.SetActive(true);
                    }
                }
            }
        }
    }

    private void OnMouseEnter()
    {
        if (OfficeManager.IsInIntro && !standing)
        {
            return;
        }

        if (PauseManager.isGamePaused) return;
        if (ServiceLocator<CoworkerManager>.GetService().isCoworkerActive) return;
        if (ServiceLocator<PhoneOnOff>.GetService().phoneOn) return;
        if (!standing)
        {
            defaultSitText.SetActive(true);
            if (StressManager.CurrentStressStage == StressManager.TotalStressStages)
            {
                anxietyText.SetActive(true);
            }
        }
        else
        {
            defaultStandText.SetActive(true);
        }
    }

    private void OnMouseOver()
    {
        if (OfficeManager.IsInIntro && !standing)
        {
            return;
        }

        if (PauseManager.isGamePaused) OnMouseExit();
        if (ServiceLocator<CoworkerManager>.GetService().isCoworkerActive) OnMouseExit();
        if (ServiceLocator<PhoneOnOff>.GetService().phoneOn) OnMouseExit();
        Vector3 mouseScreenPosition = Mouse.current.position.ReadValue();
        mouseScreenPosition.z = distFromCamera;

        if (!standing)
        {
            Vector3 worldPosition = sitCamera.ScreenToWorldPoint(mouseScreenPosition);
            parentCanvas.position = worldPosition;
        }
        else
        {
            Vector3 worldPosition = standCamera.ScreenToWorldPoint(mouseScreenPosition);
            parentCanvas.position = worldPosition;
        }
    }


    private void OnMouseExit()
    {
        defaultSitText.SetActive(false);
        anxietyText.SetActive(false);
        defaultStandText.SetActive(false);
    }

    public override void Use()
    {
        if (OfficeManager.IsInIntro)
        {
            if (standing)
            {
                StartCoroutine(showHelperArrows());
                DisableStanding = true;
            }
        }

        if (PauseManager.isGamePaused) return;
        if (ServiceLocator<CoworkerManager>.GetService().isCoworkerActive) return;
        if (ServiceLocator<PhoneOnOff>.GetService().phoneOn) return;
        if (DisableStanding && !standing)
        {
            return;
        }


        standing = !standing;
        switchHolding();
        standBody.SetActive(standing);
        standCamera.enabled = standing;
        sitCamera.gameObject.SetActive(!standing);

        if (standing)
        {
            standBody.transform.SetPositionAndRotation(startingTransform.position, startingTransform.rotation);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    IEnumerator showHelperArrows()
    {
        helperArrows.SetActive(true);
        yield return new WaitForSeconds(helperArrowTime);
        helperArrows.SetActive(false);
    }

    void switchHolding()
    {
        OfficePlayerMain officePlayerMain = ServiceLocator<OfficePlayerMain>.GetService();
        OfficeCamera camera = ServiceLocator<OfficeCamera>.GetService();
        if (standing && camera.HeldObject != null)
        {
            switch (camera.HeldObject.gameObject.tag)
            {
                case "TeaBox":
                    officePlayerMain.PickupTea(camera.HeldObject);
                    break;
                case "Paper":
                    officePlayerMain.PickupPaper(camera.HeldObject);
                    break;
                default:
                    break;
            }
            camera.HeldObject = null;
        }
        else if (!standing && officePlayerMain.HeldObject != null)
        {
            switch (officePlayerMain.HeldObject.gameObject.tag)
            {
                case "TeaBox":
                    ServiceLocator<OfficeCamera>.GetService().PickupTea(officePlayerMain.HeldObject);
                    break;
                case "Paper":
                    ServiceLocator<OfficeCamera>.GetService().PickupPaper(officePlayerMain.HeldObject);
                    break;
                default:
                    break;
            }
            officePlayerMain.HeldObject = null;
        }
    }

    void EnterSpiral(InputAction.CallbackContext ctx)
    {
        if (StressManager.CurrentStressStage == StressManager.TotalStressStages && !standing)
        {
            OfficeManager.GetOfficeManager().EnterSpiral();
            return;
        }
    }
}
