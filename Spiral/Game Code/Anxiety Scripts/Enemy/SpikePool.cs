using System.Collections.Generic;
using UnityEngine.Assertions;
using UnityEngine;

public class SpikePool : MonoBehaviour
{
    [SerializeField] List<Spike> AllSpikes;
    [SerializeField] AudioClip clip;
    private AudioSource audioSource;
    public int total { get => AllSpikes.Count; }
    Queue<Spike> ActiveSpikes = new();
    Stack<Spike> InactiveSpikes = new();

    public int SpikesToSpawn = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        foreach (Spike spike in AllSpikes)
        {
            spike.Parent = this;
            spike.gameObject.SetActive(false);
            InactiveSpikes.Push(spike);
        }
    }

    void OnDisable()
    {
        foreach (Spike spike in AllSpikes)
        {
            if (spike != null)
            {
                spike.gameObject.SetActive(false);
                InactiveSpikes.Push(spike);
            }
        }

        ActiveSpikes.Clear();
    }

    public void SpawnSpike(Vector3 location)
    {
        Spike spike;
        
        // if there are no inactive spikes, get the oldest active one
        if (InactiveSpikes.Count == 0)
        {
            spike = ActiveSpikes.Dequeue();
            spike.ResetTimer();
        }
        else
        {
            spike = InactiveSpikes.Pop();
            spike.gameObject.SetActive(true);
        }

        spike.transform.position = location;
        ActiveSpikes.Enqueue(spike);
        audioSource.PlayOneShot(clip);
    }

    public void DespawnSpike(Spike spike)
    {
        Spike dequeuedSpike = ActiveSpikes.Dequeue();
        Assert.AreEqual(spike, dequeuedSpike);

        InactiveSpikes.Push(spike);
        spike.gameObject.SetActive(false);
    }






}
