using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timerp : MonoBehaviour
{
    public Text lapTime;
    public Text startCountdown;
    public Text personalBest;

    public static float totalLapTime = 0;
    public static float pb = 100000;
    public float totalCountdownTime;

    public CamSwitchMove player;

    // Update is called once per frame
    void Start()
    {
        personalBest.text = Mathf.Round(pb).ToString();
        totalLapTime = 0;
    }
    void Update()
    {
        if(pb == 100000)
        {
            personalBest.text = "";
        }
        if (totalCountdownTime > 0.5)
        {
            totalCountdownTime -= Time.deltaTime;
            startCountdown.text = Mathf.Round(totalCountdownTime).ToString();
            Debug.Log("uhghhhhghgh");
            player.speed = 0f;
            player.reverseSpeed = 0f;
        }
        if (totalCountdownTime <= 0.5 && totalCountdownTime > 0)
        {
            startCountdown.text = "GO!";
            totalCountdownTime -= Time.deltaTime;
            player.speed = 0f;
            player.reverseSpeed = 0f;
        }
        if (totalCountdownTime <= 0)
        {
            startCountdown.text = "";
            totalLapTime += Time.deltaTime;
            lapTime.text = Mathf.Round(totalLapTime).ToString();
            player.reverseSpeed = 60f;
        }
    }
    
}
