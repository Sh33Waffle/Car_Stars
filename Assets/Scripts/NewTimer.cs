using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewTimer : MonoBehaviour
{
    public Text lapTime;
    public Text startCountdown;
    public Text personalBest;

    public static float totalLapTime;
    public float totalCountdownTime = 3;
    public static float pb = 100000;

    public YellowMove player;

    // Update is called once per frame
    void Start()
    {
        personalBest.text = Mathf.Round(pb).ToString();
        totalLapTime = 0;
    }
    void Update()
    {
        if (pb == 100000)
        {
            personalBest.text = "";
        }
        if (totalCountdownTime > 0.5)
        {
            totalCountdownTime -= Time.deltaTime;
            startCountdown.text = Mathf.Round(totalCountdownTime).ToString();
            player.speed = 0;
            player.reverseSpeed = 0;
        }
        if (totalCountdownTime <= 0.5 && totalCountdownTime > 0)
        {
            startCountdown.text = "GO!";
            totalCountdownTime -= Time.deltaTime;
            player.speed = 0;
            player.reverseSpeed = 0;
        }
        if (totalCountdownTime <= 0)
        {
            startCountdown.text = "";
            totalLapTime += Time.deltaTime;
            lapTime.text = Mathf.Round(totalLapTime).ToString();
            player.speed = 120;
            player.reverseSpeed = 80;
        }
	if (totalLapTime <= 1)
        {
            player.roadTime = 0;
        }
    }
}
