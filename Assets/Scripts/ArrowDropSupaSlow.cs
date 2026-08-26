using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowDropSupaSlow : MonoBehaviour
{
    Vector3 startPos;
    Rigidbody arrow_Rigidbody;
    public float speed = 15f;
    // Start is called before the first frame update
    void Start()
    {
        arrow_Rigidbody = GetComponent<Rigidbody>();
        startPos = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        arrow_Rigidbody.linearVelocity = transform.up * speed;
        speed += 30 * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Destroyer")
        {
            this.transform.position = startPos;
            speed = 15f;
        }
    }
}
