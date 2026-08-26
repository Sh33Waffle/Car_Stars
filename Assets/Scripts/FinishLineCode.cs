using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLineCode : MonoBehaviour
{
    public CheckpointCount checkpointTracker;
    private void OnTriggerEnter(Collider other)
    {
        if (TimerManager.totalLapTime < TimerManager.pb)
        {
            TimerManager.pb = TimerManager.totalLapTime;
        }
        if (other.gameObject.tag == "Player")
        {
            if (checkpointTracker.triggeredCheckpoints == checkpointTracker.numberOfCheckpoints)
            {
                Debug.Log("You Win!");
                SceneManager.LoadScene(2);
            }
            else
            {
                Debug.Log("Imagine Cheating lol");
            }
        }
    }
}
