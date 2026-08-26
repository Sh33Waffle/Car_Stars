using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaReset : MonoBehaviour
{
    Vector3 startPos;
    public float resetTime;
    // Start is called before the first frame update
    void Start()
    {
        startPos = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(resetTime >= 10)
        {
            this.transform.position = startPos;
            resetTime = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Destroyer")
        {
            this.transform.position = startPos;
            resetTime = 0;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "GameController")
        {
            resetTime += Time.deltaTime;
        }
    }

}
