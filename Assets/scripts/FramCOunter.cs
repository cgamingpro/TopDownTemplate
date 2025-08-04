using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FramCOunter : MonoBehaviour
{

    [SerializeField]Text fpsText;
    float timeCOunter;
    float poolingRate = 1;
    int framCOuont;

   

    // Update is called once per frame
    void Update()
    {
        timeCOunter += Time.deltaTime;
        framCOuont++;

        if(timeCOunter >= poolingRate)
        {
            fpsText.text = (Mathf.RoundToInt(framCOuont/timeCOunter).ToString());
            timeCOunter -= poolingRate;
            framCOuont = 0;
        }
    }
}
