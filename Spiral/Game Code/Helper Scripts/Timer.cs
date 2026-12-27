using System;

/// <summary>
/// Abstract timer class
/// 
/// When a timer inheriting from this class starts and 
/// finishes it will send out an event (OnTimerStart & OnTimerStop).
/// </summary>
[System.Serializable]
public abstract class Timer
{
    protected float initialTime;
    public float Time;
    public bool isRunning { get; protected set; }
    public float InitialTime => initialTime;

    public float Speed
    {
        get => speed;
        set
        {
            if (!isRunning && value != 0)
            {
                speedBeforePause = value;
            }
            else
            {
                speed = value;
            }
        }
    }
    float speed = 1f;
    float speedBeforePause = 1f;

    public float Progress => Time / initialTime;

    public Action OnTimerStart = delegate { };
    public Action OnTimerStop = delegate { };

    protected Timer(float value)
    {
        initialTime = value;
        isRunning = false;
    }

    public void Start()
    {
        Time = initialTime;

        if (!isRunning)
        {
            isRunning = true;
            OnTimerStart.Invoke();
        }
    }

    public void Stop()
    {
        if (isRunning)
        {
            isRunning = false;
            OnTimerStop.Invoke();
        }
    }

    public void Resume()
    {
        speed = speedBeforePause;
        isRunning = true;
    }

    public void Pause()
    {
        if (Speed != 0)
        {
            speedBeforePause = Speed;
        }

        speed = 0;
        isRunning = false;

    }

    public abstract void Tick(float deltaTime);
}

/// <summary>
/// Starts at a given time and runs down to 0, then stops.
/// </summary>
public class CountdownTimer : Timer
{
    public CountdownTimer(float value) : base(value) { }

    public override void Tick(float deltaTime)
    {
        if (isRunning && Time > 0)
        {
            Time -= deltaTime * Speed;
        }

        if (isRunning && Time <= 0)
        {
            Stop();
        }
    }

    public bool IsFinished => Time <= 0;

    /// <summary>
    /// Sets the current time back to the initial time
    /// 
    /// IMPORTANT: does not start the timer again
    /// </summary>
    public void Reset() => Time = initialTime;

    /// <summary>
    /// Sets the current time back to the new time
    /// 
    /// IMPORTANT: does not start the timer again
    /// </summary>
    /// <param name="newTime">The time that the timer will be set to</param>
    public void Reset(float newTime)
    {
        initialTime = newTime;
        Reset();
    }

    public float GetTimeAscending()
    {
        return Time.Remap(InitialTime, 0, 0, InitialTime);
    }
}

/// <summary>
/// Timer that starts at 0 and counts up
/// </summary>
public class StopwatchTimer : Timer
{
    public StopwatchTimer() : base(0) { }

    public override void Tick(float deltaTime)
    {
        if (isRunning)
        {
            Time += deltaTime;
        }
    }

    public void Reset() => Time = 0;
    public float GetTime() => Time;
}
