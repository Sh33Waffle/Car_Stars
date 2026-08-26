using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerFinal : MonoBehaviour
{
    public Text lapTime;
    public Text startCountdown;
    public Text personalBest;

    public float totalLapTime;
    public float totalCountdownTime;
    public float timerScore;
    public float collect;
    public static float score;
    public static float pb = 0;
    public bool didCollide;
    
    public SkyMove player;

    // Update is called once per frame
    void Start()
    {
        personalBest.text = Mathf.Round(pb).ToString();
        score = 0;
    }
    void Update()
    {
        if (pb == 0)
        {
            personalBest.text = "";
        }
        if (didCollide == false && totalCountdownTime <= 0 && totalCountdownTime <= 0.2)
        {
            totalLapTime += Time.deltaTime * 0.4f;
            lapTime.text = Mathf.Round(totalLapTime).ToString();
        }
        
        if (totalCountdownTime > 0.5)
        {
            totalCountdownTime -= Time.deltaTime;
            startCountdown.text = Mathf.Round(totalCountdownTime).ToString();
            Debug.Log("uhghhhhghgh");
            player.speed = 0f;
        }
        if (totalCountdownTime <= 0.5 && totalCountdownTime > 0)
        {
            startCountdown.text = "GO!";
            totalCountdownTime -= Time.deltaTime;
            player.speed = 0f;
        }
        if (totalCountdownTime <= 0 && totalCountdownTime <= 0.2)
        {
            startCountdown.text = "";
            player.speed = 50f;
        }
        if(didCollide == true)
        {
            totalLapTime += Time.deltaTime;
            lapTime.text = Mathf.Round(totalLapTime).ToString();
        }

        timerScore = 10000 / totalLapTime;
        collect = SkyMove.collectables;

        score = (collect * 12) + timerScore;

        didCollide = GameObject.Find("FinishLine").GetComponent<TeleportCar>().collide;
    }
}
