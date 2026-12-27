using UnityEngine;

/// <summary>
/// The main script for the Player in the Anxiety Maze
/// </summary>
[RequireComponent(typeof(OfficePlayerReferences))]
[RequireComponent(typeof(CharacterController))]
public class OfficePlayerMain : MonoBehaviour
{
    /// <summary>
    /// Movement speed of player
    /// </summary>
    [SerializeField] float speed;
    /// <summary>
    /// The script holding references to other objects on the player
    /// </summary>
    OfficePlayerReferences pRef;
    /// <summary>
    /// The character controller component
    /// </summary>
    CharacterController Controller;

    /// <summary>
    /// How close the player must be to an interactable object to use it
    /// </summary>
    [Header("Interactions")]
    [SerializeField] float InteractionCheckDistance = 10f;

    /// <summary>
    /// The spot at which a picked up object will be held
    /// </summary>
    [SerializeField] Transform BoxHoldPosition;
    /// <summary>
    /// The spot at which a picked up object will be held
    /// </summary>
    [SerializeField] Transform PaperHoldPosition;
    /// <summary>
    /// The paper object being held
    /// </summary>
    public GameObject HeldObject;

    void Awake()
    {
        ServiceLocator<OfficePlayerMain>.ProvideService(this);
        pRef = GetComponent<OfficePlayerReferences>();
        Controller = gameObject.GetOrAdd<CharacterController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        pRef.PlayerInputs.InteractPressed += Interact;
    }

    void Start()
    {
        if (OfficeManager.IsInIntro)
        {
            transform.position = GORegistry.GetObject("PlayerIntroSpawn").transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (pRef.PlayerInputs.MovePerformed)
        {
            Move(pRef.PlayerInputs.MoveDirection);
        }
    }

    void Move(Vector2 MovementVector)
    {
        Controller.Move(MovementVector.AsForwardV3(transform) * speed * Time.deltaTime);
    }


    /// <summary>
    /// Interacts with an item
    /// </summary>
    void Interact()
    {
        if (InteractionCheck(out Interactable interactable))
        {
            interactable.Use();
        }
    }

    public void PickupPaper(GameObject paper)
    {
        if (HeldObject == null)
        {
            HeldObject = paper;
            paper.transform.SetParent(PaperHoldPosition.transform);

            paper.transform.localPosition = Vector3.zero;
            paper.transform.localRotation = Quaternion.Euler(Vector3.zero);
        }
    }

    public void PickupTea(GameObject tea)
    {
        if (HeldObject == null)
        {
            HeldObject = tea;
            tea.transform.SetParent(BoxHoldPosition.transform);

            tea.transform.localPosition = Vector3.zero;
            tea.transform.localRotation = Quaternion.Euler(Vector3.zero);
        }
    }

    /// <summary>
    /// Checks to see if the player can interact with an item
    /// </summary>
    /// <param name="OutedInteractable">The interactable that can be interacted with. Null if none found</param>
    /// <returns>true if the player can interact with an item</returns>
    bool InteractionCheck(out Interactable OutedInteractable)
    {
        if (PauseManager.isGamePaused)
        {
            OutedInteractable = null;
            return false;
        }
        Transform CameraTransform = pRef.OfficePlayerCamera.transform;
        if (Physics.Raycast(CameraTransform.position, CameraTransform.forward, out RaycastHit hit, InteractionCheckDistance))
        {
            if (hit.transform.gameObject.TryGetComponent(out Interactable interactable))
            {
                if (interactable.gameObject.tag == "TeaBox")
                {
                    if (OfficeManager.IsInIntro)
                    {
                        OutedInteractable = null;
                        return false;
                    }
                    PickupTea(interactable.gameObject);
                    OutedInteractable = null;
                    return false;
                }
                if (interactable.type == Interactable.InteractionType.LookAt)
                {
                    OutedInteractable = interactable;
                    return true;
                }
            }
        }
        OutedInteractable = null;
        return false;
    }

    void OnDisable()
    {
        pRef.PlayerInputs.InteractPressed -= Interact;
    }
}
