using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarButtonReset : MonoBehaviour
{

    public GameObject car;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        Vector3 originalPos = new Vector3(471, 10, 88);
        car.transform.eulerAngles = new Vector3(0, 0, 0);
        car.transform.position = originalPos;
    }
}
