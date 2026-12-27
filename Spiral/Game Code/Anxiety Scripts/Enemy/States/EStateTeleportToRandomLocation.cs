using System;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class EStateTeleportToRandomLocation : IState
{
    EnemyBrain Parent;
    NavMeshAgent nav;
    const float MaxRange = 50f;
    NavMeshQueryFilter filter;

    public void OnInitialize(IStateMachineUser Parent)
    {
        this.Parent = Parent as EnemyBrain;
        nav = (this.Parent.Body as EnemyBody).Nav;
    }

    public void OnEnter()
    {
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Incomplete;
        filter = new() { agentTypeID = (Parent.Body as EnemyBody).Nav.agentTypeID, areaMask = NavMesh.AllAreas };
    }

    public void Tick()
    {
        FindPoint();
    }

    void FindPoint()
    {
        float distance = UnityEngine.Random.Range(1, MaxRange);
        // Find a random point on the map within range, then try to find a nearby Navmesh surface on the point
        Vector3 randomPoint = Parent.transform.position + UnityEngine.Random.insideUnitSphere * distance;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 1.0f, filter))
        {
            Teleport(hit.position);
        }
    }

    void Teleport(Vector3 location)
    {
        nav.Warp(location);
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Succeeded;
    }
}
