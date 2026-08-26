using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{

    public float speed;
    public float rotationSpeed = 120f;
    public float fallSpeed;
    Animator anim;
    public Vector3 move;
    public float speedTime;
    public float bonkTime;
    public GameObject redCar;
    public GameObject outWall;
    public bool canMove;
    public bool isWorking;
    public bool hitWall;
    public bool hitWallCheck;
    public bool roadTouch;
    public Text bonk;
    public float xPos;
    public float yPos;
    public float zPos;
    public Transform car;
    public GameObject fire1;
    public GameObject fire2;
    public float gravityMultiplier = 100;
    Rigidbody car_Rigidbody;

    void Start()
    {
        car_Rigidbody = GetComponent<Rigidbody>();
        speed = 50;
        bonkTime = 2;
        bonk.enabled = false;
        fire1.SetActive(false);
        fire2.SetActive(false);
    }

    void Update()
    {
        car_Rigidbody.useGravity = true;
        if (isWorking == true)
        {
            if (speedTime > 0)
            {
                speed -= Time.deltaTime * 12;
                speedTime -= Time.deltaTime;
            }
            if(speedTime <= 0)
            {
                isWorking = false;
                speed = 50;
                rotationSpeed = 120f;
                fire1.SetActive(false);
                fire2.SetActive(false);
            }
        }
        if (Input.GetKey(KeyCode.UpArrow) && canMove == true|| Input.GetKey ("w") && canMove == true)
        {
            car_Rigidbody.linearVelocity = transform.forward * speed;
        }
        if (Input.GetKey(KeyCode.DownArrow) && canMove == true || Input.GetKey ("s") && canMove == true)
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

        if (hitWall == true)
        {
            if (bonkTime < 1)
            {
                bonk.enabled = true;
                bonkTime += Time.deltaTime;
            }
            if (bonkTime >= 1)
            {
                hitWall = false;
                bonk.enabled = false;
                bonkTime = 2;
            }
        }
        zPos = car.position.z;
        yPos = car.position.y;
        xPos = car.position.x;

        car_Rigidbody.AddForce(
           Physics.gravity * (gravityMultiplier - 1),
           ForceMode.Acceleration
       );
    }

   

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Road" && speedTime <= 0)
        {
            speed = 50;
            Debug.Log("road");
        }
        if (other.gameObject.tag == "Booster")
        {
            Debug.Log("bruh");
            isWorking = true;
            speed = 75;
            rotationSpeed = 140f;
            speedTime = 2;
            fire1.SetActive(true);
            fire2.SetActive(true);
        }
        if(other.gameObject.tag == "Respawn")
        {
            Vector3 originalPos = new Vector3(transform.position.x, 65, transform.position.z);
            this.transform.position = originalPos;
        }
        if(other.gameObject.tag == "Plat1")
        {
            Vector3 originalPos = new Vector3(-600, 65, 548);
            this.transform.eulerAngles = new Vector3(0, 40, 0);
            this.transform.position = originalPos;
        }
        if (other.gameObject.tag == "Plat2")
        {
            Vector3 originalPos = new Vector3(-706, 65, 316);
            this.transform.eulerAngles = new Vector3(0, 210, 0);
            this.transform.position = originalPos;
        }
        if (other.gameObject.tag == "Wall")
        {
            hitWall = true;
            bonkTime = 0;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Road" && speedTime <= 0)
        {
            speed = 50;
            Debug.Log("road");
            roadTouch = true;
        }
        else
        {
            roadTouch = false;
        }
        if ((other.gameObject.tag == "Terrain") && speedTime <= 0 && roadTouch == false)
        {
            speed = 25;
            
        }
    }
}
