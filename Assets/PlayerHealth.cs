using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float Maxhealth = 100;
    public float currentHelath;

    // Start is called before the first frame update
    void Start()
    {
        currentHelath = Maxhealth;   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyDamage(float damage)
    {
        currentHelath -= damage;
        
        if(currentHelath <=0)
        {
            DieEvents();
        }
    }
    void DieEvents()
    {
        Destroy(gameObject);
    }
}
