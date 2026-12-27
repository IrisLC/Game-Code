using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class EStateSetSpikes : IState
{
    EnemyBrain Parent;
    EnemyBody body;
    SpikePool spikePool;

    Vector3 initialRight;
    Vector3 StoppedPosition;
    const float spacing = 0.25f;
    const float Delay = 1f;
    int count;
    bool progress;


    public void OnInitialize(IStateMachineUser Parent)
    {
        this.Parent = Parent as EnemyBrain;
        body = this.Parent.Body as EnemyBody;
        spikePool = body.spikePool;
    }

    public void OnEnter()
    {
        Parent.taskCompletion = IStateMachineUser.TaskCompletion.Incomplete;
        body.Nav.isStopped = true;
        count = 0;
        float y = Mathf.Round(Parent.transform.rotation.eulerAngles.y / 90) * 90;
        Parent.transform.rotation = Quaternion.Euler(Parent.transform.rotation.eulerAngles.x, y, Parent.transform.rotation.eulerAngles.z);
        progress = true;
        StoppedPosition = Parent.transform.position;
        initialRight = Parent.transform.right;
    }

    //TODO: make the enemy move to the spot where its being set
    public void Tick()
    {
        if (count == spikePool.SpikesToSpawn)
        {
            Parent.taskCompletion = IStateMachineUser.TaskCompletion.Succeeded;
            return;
        }

        if (progress)
        {
            int position = 0 - (spikePool.SpikesToSpawn / 2);

            position += count;

            spikePool.SpawnSpike((StoppedPosition + (initialRight * position * spacing)).With(y: 0));

            ++count;

            progress = false;
            body.StartCoroutine(updateProgress(Delay));
        }
    }

    public void OnExit()
    {
        body.Nav.isStopped = false;
    }

    IEnumerator updateProgress(float delay)
    {
        yield return new WaitForSeconds(delay);
        progress = true;
    }
}
