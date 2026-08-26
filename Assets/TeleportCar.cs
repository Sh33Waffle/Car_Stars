using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class TeleportCar : MonoBehaviour
{

    public GameObject car;
    public bool collide;
    //public GameObject cam1;
    //public GameObject cam2;
    public CinemachineVirtualCamera cam1;
    public CinemachineVirtualCamera cam2;
    // Start is called before the first frame update
    void Start()
    {
        collide = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Vector3 originalPos = new Vector3(653, 425, -590);
            other.transform.eulerAngles = new Vector3(90, 0, 0);
            other.transform.position = originalPos;
            cam2.m_Priority = 11;
            collide = true;
        }
    }
}
