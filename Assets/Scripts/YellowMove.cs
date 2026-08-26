using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowMove : MonoBehaviour
{

    public float speed = 135f;
    public float rotationSpeed = 80f;
    public float fallSpeed;
    public float gravitySpeed;
    public float maxSpeed;
    public float minSpeed;
    public float reverseSpeed;
    public float floatSpeed;
    public float roadTime;
    Animator anim;
    public Vector3 move;
    public bool moving;
    public GameObject redCar;
    public GameObject outWall;
    Rigidbody car_Rigidbody;
    public float xRot;
    public float yRot;
    public float zRot;
    public Transform car;
    public float gravityMultiplier = 1f;
    Vector3 resetPos = new Vector3(1140, -744, 306);

    void Start()
    {
        car_Rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        car_Rigidbody.useGravity = true;
        zRot = car.eulerAngles.z;
        yRot = car.eulerAngles.y;
        xRot = car.eulerAngles.x;
        car_Rigidbody.linearVelocity = -transform.up * gravitySpeed;
        roadTime += Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey("w"))
        {
            car_Rigidbody.linearVelocity = transform.forward * speed;
            moving = true;
        }
        else
        {
            moving = false;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey("s"))
        {
            car_Rigidbody.linearVelocity = -transform.forward * reverseSpeed;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            car_Rigidbody.linearVelocity = -transform.up * fallSpeed;
        }
        if (speed <= maxSpeed)
        {
            if (moving == true)
            {
                speed += 35 * Time.deltaTime;
            }
        }
        if (speed >= minSpeed)
        {
            if (moving == false)
            {
                speed -= 55 * Time.deltaTime;
            }
        }
        if (roadTime > 0.4)
        {
            roadTime = 0;
            redCar.transform.position = resetPos;
            redCar.transform.eulerAngles = new Vector3(xRot, yRot, 0);
        }
        float vertical = Input.GetAxis("Horizontal");
        Vector3 rotation = new Vector3(0, vertical * rotationSpeed * Time.deltaTime, 0);
        transform.Rotate(rotation);

        if(zRot > 45 && zRot < 315)
        {
            redCar.transform.position = resetPos;
            redCar.transform.eulerAngles = new Vector3(xRot, yRot, 0);
        }
        car_Rigidbody.AddForce(
           Physics.gravity * (gravityMultiplier - 1),
           ForceMode.Acceleration
       );
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.tag == "Obstacle")
        {
            speed = 25f;
        }
        if(other.gameObject.tag == "Deleter")
        {
            redCar.transform.position = resetPos;
            redCar.transform.eulerAngles = new Vector3(xRot, yRot, 0);
        }
        if (other.gameObject.tag == "Checkpoint")
        {
            Vector3 bubble = other.transform.position;
            resetPos = bubble;
            
        }
    }
    private void OnTriggerStay(Collider other)
    {
	    if (other.gameObject.tag == "Road")
	    {
            Debug.Log("uhh uhh chi");
	        roadTime = 0;
	    }
    }
}
