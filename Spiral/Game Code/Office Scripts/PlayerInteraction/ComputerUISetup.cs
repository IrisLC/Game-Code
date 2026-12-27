using UnityEngine;

public class ComputerUISetup : MonoBehaviour
{
    [SerializeField] Canvas canvas;


    void Awake()
    {
        ServiceLocator<ComputerUISetup>.ProvideService(this);
    }
    void Start()
    {
        SetEventCamera();
    }

    public void SetEventCamera()
    {
        canvas.worldCamera = GORegistry.GetObject(GORegistry.KnownKeys.SitCamera).GetComponent<Camera>();
    }
}
