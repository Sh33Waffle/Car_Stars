using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowTimeVV : MonoBehaviour
{
    public Text time;

    // Start is called before the first frame update
    void Start()
    {
        time.text = (TIMERLAVA.totalLapTime).ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
