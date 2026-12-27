using UnityEngine;
using System.IO;
using System;
using System.Collections;

public class PositionLogger : MonoBehaviour
{
    [SerializeField] GameObject Player;
    string FileLocation = "./Assets/LogFiles/Playtest.txt";

    float updateTime = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        string Header = $"Playtest starting on {DateTime.Now} \n";
        File.AppendAllText(FileLocation, Header);
        StartCoroutine("LogPosition");
    }

    IEnumerator LogPosition()
    {
        File.AppendAllText(FileLocation, "START \n");
        float time = -updateTime;
        while(true)
        {
            string timeStampedPosition = $"[{time += updateTime}] {Player.transform.position}\n";
            File.AppendAllText(FileLocation, timeStampedPosition);
            yield return new WaitForSeconds(updateTime);
        }
    }

    void OnDisable()
    {
        File.AppendAllText(FileLocation, "END \n");
    }
}

