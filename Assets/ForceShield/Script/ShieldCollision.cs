using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShieldCollision : MonoBehaviour
{

    public GameObject car;
    public GameObject shield;
    public bool active;
    Vector3 shieldPos;
    public float xRot;
    public float yRot;
    public float zRot;
    public float xPos;
    public float yPos;
    public float zPos;
    public Transform gcar;
    public Transform gshield;
    public float numCooldown;
    public float cooldown;
    public float num;
    public Text counter;


    [SerializeField] string[] _collisionTag;
    float hitTime;
    Material mat;

    void Start()
    {
        cooldown = 3;
        num = 4;
        counter.text = "4";
        shield.transform.localScale = new Vector3(1, 1, 1);
        if (GetComponent<Renderer>())
        {
            mat = GetComponent<Renderer>().sharedMaterial;
        }

    }

    void Update()
    {
        numCooldown += Time.deltaTime;
        cooldown += Time.deltaTime;
        this.transform.eulerAngles = new Vector3(xRot, yRot, zRot);
        this.transform.position = new Vector3(xPos, yPos, zPos);
        if (hitTime > 0)
        {
            float myTime = Time.fixedDeltaTime * 1000;
            hitTime -= myTime;
            if (hitTime < 0)
            {
                hitTime = 0;
            }
            mat.SetFloat("_HitTime", hitTime);
        }
        zRot = gcar.eulerAngles.z;
        yRot = gcar.eulerAngles.y;
        xRot = gcar.eulerAngles.x;
        zPos = gcar.position.z;
        yPos = gcar.position.y + 5f;
        xPos = gcar.position.x;

        if (Input.GetKey(KeyCode.Space) && num > 0.1 && cooldown > 2 && active == false)
        {
            //Debug.Log(num + "second");
            shield.transform.localScale = new Vector3(25, 20, 40);
            cooldown = 0;
            num = num - 1;
            Debug.Log("bruh");
            active = true;
            counter.text = num.ToString();
            //Debug.Log(num + "third");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Lava" && numCooldown > 1)
        {
            //Debug.Log(num + "fourth");
            numCooldown = 0;
            active = false;
            shield.transform.localScale = new Vector3(1, 1, 1);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        for (int i = 0; i < _collisionTag.Length; i++)
        {

            if (_collisionTag.Length > 0 || collision.transform.CompareTag(_collisionTag[i]))
            {
                //Debug.Log("hit");
                ContactPoint[] _contacts = collision.contacts;
                for (int i2 = 0; i2 < _contacts.Length; i2++)
                {
                    mat.SetVector("_HitPosition", transform.InverseTransformPoint(_contacts[i2].point));
                    hitTime = 500;
                    mat.SetFloat("_HitTime", hitTime);
                }
            }
        }
    }
}

