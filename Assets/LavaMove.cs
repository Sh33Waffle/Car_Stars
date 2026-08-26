using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LavaMove : MonoBehaviour
{

    public float speed = 135f;
    public float rotationSpeed = 80f;
    public float fallSpeed;
    public float gravitySpeed;
    public float maxSpeed;
    public float minSpeed;
    public float reverseSpeed;
    public float climb;
    public float totalDeaths;
    Animator anim;
    public Vector3 move;
    public bool moving;
    public GameObject redCar;
    public GameObject outWall;
    Rigidbody car_Rigidbody;
    Vector3 startPos;
    public bool platform1;
    public bool platform2;
    public bool platform3;
    public bool platform4;
    public bool platform1Check;
    public bool platform2Check;
    public bool platform3Check;
    public float checkTime1;
    public float checkTime2;
    public float checkTime3;
    public float deathTime;
    public float gravityMultiplier = 33f;
    public Text text1;
    public Text text2;
    public Text text3;
    public Text number1;
    public Text number2;
    public Text number3;
    public Text number4;
    public Text counter;
    public GameObject shield;
    public Rigidbody rb;




    void Start()
    {
        car_Rigidbody = GetComponent<Rigidbody>();
	    startPos = new Vector3(570, 20, 230);
        text1.enabled = false;
        text2.enabled = false;
        text3.enabled = false;
        number2.enabled = false;
        number3.enabled = false;
        number4.enabled = false;
        rb = GetComponent<Rigidbody>();
        speed = 60;
    }

    void Update()
    {
        deathTime += Time.deltaTime;
        climb += Time.deltaTime;
        car_Rigidbody.linearVelocity = -transform.up * gravitySpeed;

        if ((Input.GetKey(KeyCode.UpArrow) || Input.GetKey("w")) /*&& climb > 0.01*/)
        {
            car_Rigidbody.linearVelocity = transform.forward * speed;
            moving = true;
            climb = 0;
        }
        else
        {
            moving = false;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey("s") /*&& /*climb > 0.025*/)
        {
            car_Rigidbody.linearVelocity = -transform.forward * reverseSpeed;
	        climb = 0;
        }
        /*if (Input.GetKey(KeyCode.Space))
        {
            car_Rigidbody.velocity = -transform.up * fallSpeed;
        }*/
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
        float vertical = Input.GetAxis("Horizontal");
        Vector3 rotation = new Vector3(0, vertical * rotationSpeed * Time.deltaTime, 0);
        transform.Rotate(rotation);
        if (platform1 == true && platform1Check == false)
        {
            text1.enabled = true;
            checkTime1 += Time.deltaTime;
            if (checkTime1 >= 1)
            {
                text1.enabled = false;
                checkTime1 = 2;
                platform1Check = true;
            }
        }
        if (platform2 == true && platform2Check == false)
        {
            text2.enabled = true;
            checkTime2 += Time.deltaTime;
            if (checkTime2 >= 1)
            {
                text2.enabled = false;
                checkTime2 = 2;
                platform2Check = true;
            }
        }
        if (platform3 == true && platform3Check == false)
        {
            text3.enabled = true;
            checkTime3 += Time.deltaTime;
            if (checkTime3 >= 1)
            {
                text3.enabled = false;
                checkTime3 = 2;
                platform3Check = true;
            }
        }
        rb.AddForce(
           Physics.gravity * (gravityMultiplier - 1),
           ForceMode.Acceleration
       );
    }

    private void OnTriggerEnter(Collider other)
    {
	    if ((other.gameObject.tag == "Lava" || other.gameObject.tag == "Top") && deathTime >= 0.5)
	    {
            totalDeaths += 1;
            counter.text = Mathf.Round(totalDeaths).ToString();
            deathTime = 0;
            if (platform1 == true && platform2 == false)
            {
                number1.enabled = true;
                number2.enabled = false;
                platform1 = false;
                platform1Check = false;
                checkTime1 = 0;
            }
            if (platform2 == true && platform3 == false)
            {
                number3.enabled = false;
                number2.enabled = true;
                platform2 = false;
                platform2Check = false;
                checkTime2 = 0;
            }
            if (platform3 == true && platform4 == false)
            {
                number4.enabled = false;
                number3.enabled = true;
                platform3 = false;
                platform3Check = false;
                checkTime3 = 0;
            }
            this.transform.position = startPos;
            Debug.Log("cooked");
	        this.transform.eulerAngles = new Vector3(10, 0, 0);
            speed = 60;
	    }
	    if (other.gameObject.tag == "Plat1")
            {
                number2.enabled = true;
                number1.enabled = false;
                platform1 = true;
	            Debug.Log("1good");
            }
	    if (other.gameObject.tag == "Plat2" && platform1 == true)
            {
                number2.enabled = false;
                number3.enabled = true;
                platform2 = true;
	            Debug.Log("2good");
            }
	    if (other.gameObject.tag == "Plat3" && platform1 == true && platform2 == true)
            {
                number3.enabled = false;
                number4.enabled = true;
                platform3 = true;
	            Debug.Log("3good");
            }
	    if (other.gameObject.tag == "Plat4" && platform1 == true && platform2 == true && platform3 == true)
            {
                if (TIMERLAVA.totalLapTime < TIMERLAVA.pb)
                {
                    TIMERLAVA.pb = TIMERLAVA.totalLapTime;
                }
                platform4 = true;
	            Debug.Log("4good");
                SceneManager.LoadScene(19);
            }

    }
}
