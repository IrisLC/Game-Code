using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Transitionary state meant to find a location between the player and the goal that the enemy can use to cut the player off.
/// </summary>
[Serializable]
public class EStateCheckIntercept : IState
{
    /// <summary>
    /// The EnemyBrain calling this State's functions
    /// </summary>
    EnemyBrain Parent;

    /// <summary>
    /// How far ahead of the player should we aim to intercept them
    /// </summary>
    const float distanceToLook = 15;

    /// <summary>
    /// if the pathLength is within distanceToLook +/- marginOfError, 
    ///     don't worry about further calculations and just set that corner to be the target
    /// </summary>
    const float marginOfError = 1;

    /// <summary>
    /// If the intercept point is within this distance of the goal, fail the intercept, so as to not block off the goal
    /// </summary>
    const float goalDeadzone = 7.5f;

    public void OnInitialize(IStateMachineUser Parent)
    {
        this.Parent = Parent as EnemyBrain;
    }

    public void OnEnter()
    {
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Incomplete;
        FindIntercept();
    }

    /// <summary>
    /// Finds a point distanceToLook units along the player's path to the goal.
    /// 
    /// Will fail if:
    ///     1. no path exists (shouldn't happen)
    ///     2. the point is within the goalDeadzone
    ///     3. the player's distance to the goal is less than distanceToLook
    /// </summary>
    void FindIntercept()
    {
        NavMeshQueryFilter humanoid = new() { agentTypeID = 0, areaMask = NavMesh.AllAreas };
        NavMeshPath path = new();
        // Calculate the player's shortest path to the goal 
        if (!NavMesh.CalculatePath(Parent.Player.transform.position,
            GORegistry.GetObject(GORegistry.KnownKeys.Goal).transform.position.With(y: 0).Add(z: -1.5f),
            humanoid, path))
        {
            // If there's no valid path then exit out with a fail
            Parent.taskCompletion = IStateMachineUser.TaskCompletion.Failed;
            Debug.LogWarning("No path found to the goal");
            return;
        }
        // how long the path we've looked at is
        float pathLength = 0;
        Vector3 lastCorner = path.corners[0];

        foreach (Vector3 corner in path.corners)
        {
            if (corner == lastCorner)
            {
                continue;
            }
            // how far between corners
            float distance = Vector3.Distance(lastCorner, corner);

            if (pathLength + distance < distanceToLook - marginOfError) // if we still have longer to go
            {
                pathLength += distance;
                lastCorner = corner;
            }
            else if (pathLength + distance > distanceToLook + marginOfError)
            {
                // how much further we need to go for the intercept
                float distanceRemaining = distanceToLook - pathLength;
                Vector3 pointingVector = (corner - lastCorner).normalized;

                Vector3 target = (pointingVector * distanceRemaining) + lastCorner;

                TrySetTarget(target);
                return;
            }
            else
            {
                // if the corner is exactly on the border of distance traveled, just go to that point
                TrySetTarget(corner);
                return;
            }
        }

        // if we get here then the player is too close to the goal
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Failed;
    }

    void TrySetTarget(Vector3 target)
    {
        // make sure we aren't too close to the goal
        if (Vector3.Distance(target, GORegistry.GetObject(GORegistry.KnownKeys.Goal).transform.position) > goalDeadzone)
        {
            Parent.target = target;
            Parent.taskCompletion = IStateMachineUser.TaskCompletion.Succeeded;
        }
        else
        {
            Parent.taskCompletion = IStateMachineUser.TaskCompletion.Failed;
        }
    }
}
