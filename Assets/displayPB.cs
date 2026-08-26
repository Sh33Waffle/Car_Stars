using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class displayPB : MonoBehaviour
{

    public Text rbpb;
    public Text scpb;
    public Text oopb;
    public Text tjpb;
    public Text svpb;
    public Text vvpb;
    // Start is called before the first frame update
    void Start()
    {
        if (TimerManager.pb == 100000)
        {
            rbpb.text = "";
        }
        else
        {
            rbpb.text = (TimerManager.pb).ToString();
        }
        if (NewTimer.pb == 100000)
        {
            tjpb.text = "";
        }
        else
        {
            tjpb.text = (NewTimer.pb).ToString();
        }
        if (TIMERPLUS.pb == 100000)
        {
            scpb.text = "";
        }
        else
        {
            scpb.text = (TIMERPLUS.pb).ToString();
        }
        if (TimerFinal.pb == 0)
        {
           svpb.text = "";
        }
        else
        {
            svpb.text = (TimerFinal.pb).ToString();
        }
        if (Timerp.pb == 100000)
        {
            oopb.text = "";
        }
        else
        {
            oopb.text = (Timerp.pb).ToString();
        }
        if (TIMERLAVA.pb == 100000)
        {
            vvpb.text = "";
        }
        else
        {
            vvpb.text = (TIMERLAVA.pb).ToString();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
