using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMoveSlow : MonoBehaviour
{
    public float min = 2f;
    public float max = 3f;
    void Start()
    {
        min = transform.position.z;
        max = transform.position.z + 100;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, Mathf.PingPong(Time.time * 55, max - min) + min);
    }
}
