using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OOFLoad : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (Timerp.totalLapTime < Timerp.pb)
        {
            Timerp.pb = Timerp.totalLapTime;
        }
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("You Win!");
            SceneManager.LoadScene(16);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
