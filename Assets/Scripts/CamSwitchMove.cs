using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;

public class CamSwitchMove : MonoBehaviour
{
    public float speed = 135f;
    public float rotationSpeed = 80f;
    public float fallSpeed;
    public float gravitySpeed;
    public float maxSpeed;
    public float minSpeed;
    public float reverseSpeed;
    public float cheat;
    public float cooldown;
    public float totalDeaths;
    public float deathCooldown;
    Animator anim;
    public Vector3 move;
    public bool moving;
    public GameObject redCar;
    public GameObject outWall;
    public Text checkText;
    public Text counter;
    Rigidbody car_Rigidbody;
    public bool check1;
    public bool check2;
    public bool check3;
    public float checkTime1;
    public float checkTime2;
    public float checkTime3;
    public CinemachineVirtualCamera cam1;
    public CinemachineVirtualCamera cam2;
    public bool hitCheck1;
    public bool hitCheck2;
    public bool hitCheck3;
    public float xRot;
    public float yRot;
    public float zRot;
    public Transform car;

    void Start()
    {
        car_Rigidbody = GetComponent<Rigidbody>();
        checkText.enabled = false;
    }

    void Update()
    {
        zRot = car.eulerAngles.z;
        yRot = car.eulerAngles.y;
        xRot = car.eulerAngles.x;
        cooldown += Time.deltaTime;
        deathCooldown += Time.deltaTime;
        car_Rigidbody.linearVelocity = -transform.up * gravitySpeed;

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
        if (Input.GetKey(KeyCode.Space) && cheat > 0 && cooldown > 2)
        {
            cooldown = 0;
            speed = 150;
            cheat -= 1;
        }
        if (speed <= maxSpeed)
        {
            if (moving == true)
            {
                speed += 45 * Time.deltaTime;
            }
        }
        if (speed >= minSpeed)
        {
            if (moving == false)
            {
                speed -= 60 * Time.deltaTime;
            }
        }
        float vertical = Input.GetAxis("Horizontal");
        Vector3 rotation = new Vector3(0, vertical * rotationSpeed * Time.deltaTime, 0);
        transform.Rotate(rotation);

        if(hitCheck1 == true)
        {
            checkText.enabled = true;
            checkTime1 += Time.deltaTime;
            if (checkTime1 >= 1)
            {
                checkText.enabled = false;
                checkTime1 = 2;
            }
        }

        if (hitCheck2 == true)
        {
            checkText.enabled = true;
            checkTime2 += Time.deltaTime;
            if (checkTime2 >= 1)
            {
                checkText.enabled = false;
                checkTime2 = 2;
            }
        }

        if (hitCheck3 == true)
        {
            checkText.enabled = true;
            checkTime3 += Time.deltaTime;
            if (checkTime3 >= 1)
            {
                checkText.enabled = false;
                checkTime3 = 2;
            }
        }
        if ((xRot > 0.5 && xRot < 359.5) || (zRot > 0.5 && zRot < 359.5))
        {
            redCar.transform.eulerAngles = new Vector3(0, yRot, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Road")
        {
            Debug.Log("uhh uhh chi");
        }
        if (other.gameObject.tag == "Obstacle" && deathCooldown >= 0.2)
        {
            deathCooldown = 0;
            speed = 25f;
            cheat = 5;
	        totalDeaths += 1;
	        counter.text = Mathf.Round(totalDeaths).ToString();
            if (check1 == true && check2 == false)
            {
                Vector3 originalPos = new Vector3(-233, -1, 542);
                this.transform.position = originalPos;
                redCar.transform.eulerAngles = new Vector3(0, 90, 0);
            }
            if (check2 == true && check3 == false)
            {
                Vector3 originalPos = new Vector3(779, -1, 631);
                this.transform.position = originalPos;
                redCar.transform.eulerAngles = new Vector3(0, 0, 0);
            }
            if (check3 == true)
            {
                Vector3 originalPos = new Vector3(-28, -1, 91);
                this.transform.position = originalPos;
                redCar.transform.eulerAngles = new Vector3(0, -90, 0);
            }
            if(check1 == false)
            {
                Vector3 originalPos = new Vector3(-904, -1, 883);
                this.transform.position = originalPos;
                redCar.transform.eulerAngles = new Vector3(0, 0, 0);
            }
        }
        if (other.gameObject.tag == "EditorOnly")
        {
            hitCheck2 = true;
            check2 = true;
        }
        if(other.gameObject.tag == "firstcheck")
        {
            hitCheck1 = true;
            check1 = true;
        }
        if (other.gameObject.tag == "thirdcheck")
        {
            hitCheck3 = true;
            check3 = true;
        }
    }
}
