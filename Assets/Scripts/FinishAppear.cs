using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishAppear : MonoBehaviour
{

    public GameObject finishLine;

    // Start is called before the first frame update
    void Start()
    {
        finishLine.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            finishLine.SetActive(true);
        }
    }

}
