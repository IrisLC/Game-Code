using System;
using UnityEngine;

/// <summary>
/// Monobehavior for coworker actions, holds actions for informing other scripts that the coworker has spawned or despawned.
/// </summary>
public class Coworker : MonoBehaviour
{
    /// <summary>
    /// Event fired when a coworker spawns
    /// </summary>
    public static event Action<GameObject> CoworkerSpawn;
    /// <summary>
    /// the CoworkerManager that spawned this coworker
    /// </summary>
    public CoworkerManager manager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // turn off the computer
        if (ServiceLocator<ComputerScript>.GetService().IsComputerOn)
        {
            ServiceLocator<OfficeCamera>.GetService().UnZoomComputer();
        }

        manager = ServiceLocator<CoworkerManager>.GetService();

        CoworkerSpawn?.Invoke(gameObject);

        SitStand.DisableStanding = true;
        OfficeManager.BlockSpiralEnter = true;

    }

    void OnDestroy()
    {
        manager.OnCoworkerDelete();
        SitStand.DisableStanding = false;
        OfficeManager.BlockSpiralEnter = false;

        if (OfficeManager.SpiralWasBlocked)
        {
            OfficeManager.GetOfficeManager().EnterSpiral();
        }
    }
}
