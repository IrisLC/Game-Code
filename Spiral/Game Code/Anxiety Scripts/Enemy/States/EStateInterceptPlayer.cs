using System;
using UnityEngine;


[Serializable]
public class EStateInterceptPlayer : IState
{
    /// <summary>
    /// The EnemyBrain calling this State's functions
    /// </summary>
    EnemyBrain Parent;

    const float satisfactoryDistance = 1.5f;

    public void OnInitialize(IStateMachineUser Parent)
    {
        this.Parent = Parent as EnemyBrain;
    }

    public void OnEnter()
    {
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Incomplete;
        EnemyBrain.MoveBody(Parent, Parent.target);
        (Parent.Body as EnemyBody).CurrentSpeed = EnemyBody.Speeds.Fast;
    }

    public void Tick()
    {
        // if we reach the target, we succeed
        if (Vector3.Distance(Parent.transform.position, Parent.target) < satisfactoryDistance)
        {
            Parent.taskCompletion = IStateMachineUser.TaskCompletion.Succeeded;
        }
        else
        {
            float distanceForPlayer =
                Vector3.Distance(Parent.Player.transform.position, GORegistry.GetObject(GORegistry.KnownKeys.Goal).transform.position);
            float distanceForTarget =
                Vector3.Distance(Parent.target, GORegistry.GetObject(GORegistry.KnownKeys.Goal).transform.position);

            // if the player is closer to the goal than the intercept target is then fail the task
            if (distanceForTarget > distanceForPlayer)
            {
                Parent.taskCompletion = IStateMachineUser.TaskCompletion.Failed;
            }
        }
    }

    public void OnExit()
    {
        (Parent.Body as EnemyBody).CurrentSpeed = EnemyBody.Speeds.Normal;
    }
}
