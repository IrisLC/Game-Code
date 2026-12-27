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
        GameObject camera = GORegistry.GetObject(GORegistry.KnownKeys.SitCamera);
        if (camera != null)
        {
            canvas.worldCamera = camera.GetComponent<Camera>();
        }
        else
        {
            canvas.worldCamera = Camera.main;
        }

    }
}
