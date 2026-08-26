using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowTimesc : MonoBehaviour
{
    public Text time;

    // Start is called before the first frame update
    void Start()
    {
        time.text = (TIMERPLUS.totalLapTime).ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
