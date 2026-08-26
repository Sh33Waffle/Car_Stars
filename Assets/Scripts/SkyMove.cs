using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkyMove : MonoBehaviour
{

    public float speed;
    public float rotationSpeed = 80f;
    public float fallSpeed;
    Animator anim;
    public Vector3 move;
    public float collectTime;
    public GameObject redCar;
    public GameObject outWall;
    public static int collectables;
    public Text collectableCount;
    public float score;
    Rigidbody car_Rigidbody;

    public float timeScore;

    void Start()
    {
        car_Rigidbody = GetComponent<Rigidbody>();
        speed = 50f;
        collectables = 0;
    }

    void Update()
    {
        collectTime += Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey("w"))
        {
            car_Rigidbody.linearVelocity = transform.forward * speed;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey("s"))
        {
            car_Rigidbody.linearVelocity = -transform.forward * speed;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            car_Rigidbody.linearVelocity = -transform.up * fallSpeed;
        }

        float horizontal = Input.GetAxis("Horizontal");
        Vector3 rotation = new Vector3(0, horizontal * rotationSpeed * Time.deltaTime, 0);
        transform.Rotate(rotation);

        float vertical = Input.GetAxis("Vertical");
        Vector3 vertRotation = new Vector3(vertical * rotationSpeed * Time.deltaTime, 0, 0);
        transform.Rotate(vertRotation);

        timeScore = GameObject.Find("EventSystem").GetComponent<TimerFinal>().timerScore;
        score = timeScore + collectables * 35;

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Road")
        {
            Debug.Log("uhh uhh chi");
        }
        if (other.gameObject.tag == "Collectable" && collectTime > 0.2)
        {
            Destroy(other);
            collectables += 1;
            collectTime = 0;
            collectableCount.text = Mathf.Round(collectables).ToString();
        }  
    }
}