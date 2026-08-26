using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FinishLine4Traffic : MonoBehaviour
{
    public CheckpointCount checkpointTracker;

    public Text check;
    public float timer;
    public bool displayText = false;
    void Start()
    {
        check.enabled = false;
    }
    void Update()
    {
        if (displayText == true)
        {
            if (timer < 1)
            {
                check.enabled = true;
                timer += Time.deltaTime;
            }
            if (timer >= 1)
            {
                check.enabled = false;
                timer = 2;
                displayText = false;
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.tag == "Player")
        {
            
            if (checkpointTracker.triggeredCheckpoints == checkpointTracker.numberOfCheckpoints)
            {
                if (NewTimer.totalLapTime < NewTimer.pb)
                {
                    NewTimer.pb = NewTimer.totalLapTime;
                }
                Debug.Log("You Win!");
                SceneManager.LoadScene(4);
            }
            else
            {
                displayText = true;
                timer = 0;
            }
        }
    }
}
