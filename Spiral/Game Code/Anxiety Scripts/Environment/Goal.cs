using UnityEngine;

/// <summary>
/// The goal in the maze the player is trying to reach
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class Goal : MonoBehaviour
{

    GameObject Player;

    void Start()
    {
        Player = GORegistry.GetObject(GORegistry.KnownKeys.SpiralPlayer);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Player)
        {
            MazeManager.FinishLevel(true);
        }
    }
}
