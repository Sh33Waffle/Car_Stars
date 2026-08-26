using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLineNoCheckpoint : MonoBehaviour
{
    public CheckpointCount checkpointTracker;
    private void OnTriggerEnter(Collider other)
    {
        if (TIMERPLUS.totalLapTime < TIMERPLUS.pb)
        {
            TIMERPLUS.pb = TIMERPLUS.totalLapTime;
        }
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("You Win!");
            SceneManager.LoadScene(6);
        }
        else
        {
            Debug.Log("You Missed a Key Checkpoint.");
        }
    }
}
