using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHANDLE : MonoBehaviour
{
    PlayerHealth playerHealth;
    GameObject playerr;
    [SerializeField] Slider slider;
    // Start is called before the first frame update
    void Start()
    {
        playerr = GameObject.FindWithTag("Player");
        playerHealth = playerr.GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if(slider != null) { slider.value = playerHealth.currentHelath / playerHealth.Maxhealth; }
    }
}
