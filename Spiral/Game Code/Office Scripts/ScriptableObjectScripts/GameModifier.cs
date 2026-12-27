using UnityEngine;

[CreateAssetMenu(fileName = "GameModifier", menuName = "Scriptable Objects/GameModifier")]
public class GameModifier : ScriptableObject
{

    /// <summary>
    /// How much Stress is passively added to the Stress meter every fixed update.
    /// </summary>
    [SerializeField] internal float basicStressAdder;
    public float BasicStressAdder { get => basicStressAdder; }
    /// /// <summary>
    /// How much time to remove from the current time of day if the player fails the maze. (in irl seconds)
    /// </summary>
    [SerializeField] internal int timeLostOnFail;
    public int TimeLostOnFail { get => timeLostOnFail; }
    /// /// <summary>
    /// How much time to remove from the current time of day if the player completes the maze. (in irl seconds)
    /// </summary>
    [SerializeField] internal int timeLostOnSuccess;
    public int TimeLostOnSuccess { get => timeLostOnSuccess; }
    /// <summary>
    /// How much value is removed from the Stress meter whenever a task is completed successfully (should be negative).
    /// </summary>
    [SerializeField] internal float taskSuccessStressModificationValue;
    public float TaskSuccessStressModificationValue { get => taskSuccessStressModificationValue; }
    /// <summary>
    /// How much value is added to the Stress meter whenever a task is completed unsuccessfully.
    /// </summary>
    [SerializeField] internal float taskFailStressModificationValue;
    public float TaskFailStressModificationValue { get => taskFailStressModificationValue; }
    /// /// <summary>
    /// What the Stress meter is set to upon returning from the Stress maze having died from oxygen loss
    /// </summary>
    [SerializeField] internal float mazeFailStressPunishment;
    public float MazeFailStressPunishment { get => mazeFailStressPunishment; }
    /// <summary>
    /// How long in seconds an office day should last
    /// </summary>
    [SerializeField] internal float lengthOfDay;
    public float LengthOfDay { get => lengthOfDay; }
    /// <summary>
    /// How long in seconds a home scene should last
    /// </summary>
    [SerializeField] internal float lengthOfNight;
    public float LengthOfNight { get => lengthOfNight; }

    public float GetTaskStressModValue(bool Success)
    {
        if (Success)
        {
            return taskSuccessStressModificationValue;
        }
        else
        {
            return taskFailStressModificationValue;
        }
    }

    public float GetMazeTimeLost(bool Success)
    {
        if (Success)
        {
            return timeLostOnSuccess;
        }
        else
        {
            return timeLostOnFail;
        }
    }
}
