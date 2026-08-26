using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class showtimeSV : MonoBehaviour
{
    public Text score;

    // Start is called before the first frame update
    void Start()
    {
        score.text = (TimerFinal.score).ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
