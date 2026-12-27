
using System;
using System.Collections;
using UnityEngine;

[Serializable]
public abstract class ITransitionClause
{
    /// <summary>
    /// The condition that will be evaluated to see if a transition can occur
    /// </summary>
    /// <returns>true if the transition can occur</returns>
    public abstract bool Evaluate(IStateMachineUser Parent);
}

/// <summary>
/// Transitions when enemy sees the player
/// </summary>
[Serializable]
public class EnemySeesPlayer : ITransitionClause
{
    public override bool Evaluate(IStateMachineUser Parent)
    {
        EnemyBrain brain = Parent as EnemyBrain;
        return brain.SeesPlayer;
    }
}

/// <summary>
/// Transitions when enemy loses interest in the player
/// </summary>
[Serializable]
public class EnemyLostInterest : ITransitionClause
{
    public override bool Evaluate(IStateMachineUser Parent)
    {
        EnemyBrain brain = Parent as EnemyBrain;
        return !brain.IsInterestedInPlayer;
    }
}

/// <summary>
/// Transitions when user's taskCompletion is not Incomplete
/// </summary>
[Serializable]
public class TaskCompleted : ITransitionClause
{
    public override bool Evaluate(IStateMachineUser Parent)
    {
        return Parent.taskCompletion != IStateMachineUser.TaskCompletion.Incomplete;
    }
}

/// <summary>
/// Transitions when user's taskCompletion is Succeeded
/// </summary>
[Serializable]
public class TaskSucceeded : ITransitionClause
{
    public override bool Evaluate(IStateMachineUser Parent)
    {
        return Parent.taskCompletion == IStateMachineUser.TaskCompletion.Succeeded;
    }
}

/// <summary>
/// Transitions when user's taskCompletion is Failed
/// </summary>
[Serializable]
public class TaskFailed : ITransitionClause
{
    public override bool Evaluate(IStateMachineUser Parent)
    {
        return Parent.taskCompletion == IStateMachineUser.TaskCompletion.Failed;
    }
}

[Serializable]
public class AfterTime : ITransitionClause
{
    public float time;
    bool transition;
    bool canStart = true;

    public void Init()
    {
        transition = false;
    }

    public void Start(IStateMachineUser Parent)
    {
        if (canStart)
        {
            ((Parent as EnemyBrain).Body as MonoBehaviour).StartCoroutine(Transition());
            transition = false;
            canStart = false;
        }
    }

    public void Cancel(IStateMachineUser Parent)
    {
        //TODO: Modify so that only a specific invoke is cancelled
        ((Parent as EnemyBrain).Body as MonoBehaviour).StopCoroutine(Transition());
        canStart = true;
    }

    IEnumerator Transition()
    {
        yield return new WaitForSeconds(time);
        transition = true;
        canStart = true;
    }

    public override bool Evaluate(IStateMachineUser Parent)
    {
        return transition;
    }
}

