using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplyDemage : MonoBehaviour
{
    [SerializeField] int health = 100;

    public void apply(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
