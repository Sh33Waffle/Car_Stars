using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerMove : MonoBehaviour
{
   
    Rigidbody hammer_Rigidbody;
    public float speed = 59f;
    // Start is called before the first frame update
    void Start()
    {
        hammer_Rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        hammer_Rigidbody.linearVelocity = transform.right * speed;
        transform.Rotate(new Vector3(0, 180, 0) * Time.deltaTime);
    }
}
