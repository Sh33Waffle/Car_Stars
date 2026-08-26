using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetLava : MonoBehaviour
{
    Vector3 startPos;
    // Start is called before the first frame update
    void Start()
    {
        startPos = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Lava")
        {
            this.transform.position = startPos;
        }
    }
}
