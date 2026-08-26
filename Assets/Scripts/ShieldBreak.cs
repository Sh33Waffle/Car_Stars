using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShieldBreak : MonoBehaviour
{
    public GameObject shield;
    public GameObject car;
    Vector3 startPos;
    public bool active;
    public float num;
    public int agh;
    public float cooldown;
    public float numCooldown;
    public float gravityMultiplier = 33f;
    public Text counter;
    public Rigidbody rb;

    public ShieldCollision shieldCollision;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //counter.text = Mathf.Round(num).ToString();
        cooldown += Time.deltaTime;
        numCooldown += Time.deltaTime;

        rb.AddForce(
           Physics.gravity * (gravityMultiplier - 1),
           ForceMode.Acceleration
       );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Shield")
        {
            this.transform.position = startPos;
        }
        if (other.gameObject.tag == "Player")
        { 
            shieldCollision.num = 4;
            shieldCollision.active = false;
            shield.transform.localScale = new Vector3(1, 1, 1);
            counter.text = shieldCollision.num.ToString();
            //Debug.Log(shieldCollision.num + "first");
        }
    }
}
