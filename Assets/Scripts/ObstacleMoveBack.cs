using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMoveBack : MonoBehaviour
{
    public float min = 2f;
    public float max = 3f;
    void Start()
    {
        min = transform.position.z - 100;
        max = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, Mathf.PingPong(Time.time * -75, max - min) + min);
    }
}
