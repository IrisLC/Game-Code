using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "SingleSceneReferences", menuName = "Scriptable Objects/SingleSceneReferences")]
public class SingleSceneReferences : ScriptableObject, ISerializationCallbackReceiver
{
    [HideInInspector] public string AlwaysActive;
    [HideInInspector] public string MainMenu;
    [HideInInspector] public string Elevator;
    [HideInInspector] public string OfficeIntro;
    [HideInInspector] public string OfficeManagerOnly;
    [HideInInspector] public string ElevatorOutro;
    [HideInInspector] public string Credits;

#if UNITY_EDITOR
    [SerializeField] SceneAsset alwaysActive;
    [SerializeField] SceneAsset mainMenu;
    [SerializeField] SceneAsset elevator;
    [SerializeField] SceneAsset officeIntro;
    [SerializeField] SceneAsset officeManagerOnly;
    [SerializeField] SceneAsset elevatorOutro;
    [SerializeField] SceneAsset credits;
#endif

    public void OnAfterDeserialize()
    {
    }

    public void OnBeforeSerialize()
    {

#if UNITY_EDITOR

        if (alwaysActive != null)
        {
            AlwaysActive = alwaysActive.name;
        }
        if (mainMenu != null)
        {
            MainMenu = mainMenu.name;
        }
        if (elevator != null)
        {
            Elevator = elevator.name;
        }

        if (officeIntro != null)
        {
            OfficeIntro = officeIntro.name;
        }

        if (officeManagerOnly != null)
        {
            OfficeManagerOnly = officeManagerOnly.name;
        }

        if (elevatorOutro != null)
        {
            ElevatorOutro = elevatorOutro.name;
        }

        if (credits != null)
        {
            Credits = credits.name;
        }
#endif
    }

    // void OnValidate()
    // {
    //     Debug.Log(AlwaysActive);
    //     Debug.Log(MainMenu);
    //     Debug.Log(Elevator);
    //     Debug.Log(OfficeIntro);
    //     Debug.Log(Credits);
    // }
}
