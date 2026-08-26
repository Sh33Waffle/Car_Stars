using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hint : MonoBehaviour
{
    public float num;
    public GameObject track1;
    public GameObject remove1;
    public GameObject track2;
    public GameObject remove2;
    public GameObject track3;
    public GameObject remove3;
    public GameObject track4;
    public GameObject remove4;
    public GameObject track5;
    public GameObject remove5;
    public GameObject track6;
    public GameObject remove6;
    public GameObject track7;
    public GameObject remove7;
    public GameObject track8;
    public GameObject remove8;
    public GameObject track9;
    public GameObject remove9;
    // Start is called before the first frame update
    void Start()
    {
        num = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        num += 1;
        if(num == 1)
        {
            track1.SetActive(true);
            remove1.SetActive(false);
        }
        if (num == 2)
        {
            track2.SetActive(true);
            remove2.SetActive(false);
        }
        if (num == 3)
        {
            track3.SetActive(true);
            remove3.SetActive(false);
        }
        if (num == 4)
        {
            track4.SetActive(true);
            remove4.SetActive(false);
        }
        if (num == 5)
        {
            track5.SetActive(true);
            remove5.SetActive(false);
        }
        if (num == 6)
        {
            track6.SetActive(true);
            remove6.SetActive(false);
        }
        if (num == 7)
        {
            track7.SetActive(true);
            remove7.SetActive(false);
        }
        if (num == 8)
        {
            track8.SetActive(true);
            remove8.SetActive(false);
        }
        if (num == 9)
        {
            track9.SetActive(true);
            remove9.SetActive(false);
        }

    }
}
