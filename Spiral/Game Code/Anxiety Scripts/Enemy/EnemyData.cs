using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    /// <summary>
    /// How far away the AI can see other entities.
    /// </summary>
    public float VisionDistance;
    /// <summary>
    /// The angle of the vision cone for this AI. Measured in degrees.
    /// </summary>
    public float VisionAngle;
    /// <summary>
    /// How long (in seconds) the InterestTimer is.
    /// </summary>
    public float InterestTimerLength;
    /// <summary>
    /// How long the cooldown of the entity's attack is.
    /// </summary>
    public float TimeBetweenAttacks;
    /// <summary>
    /// How close the entity must be to the target before it can attack.
    /// </summary>
    public float AttackDistance;
}
