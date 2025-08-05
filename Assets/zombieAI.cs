using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.AI;

public class zombieAI : MonoBehaviour
{
    NavMeshAgent agent;
    Transform target;
    public int damagePerSec = 2;
    public bool touchignPlayer = false;
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Player").transform;

    }

    // Update is called once per frame
    void Update()
    {
        follow();
        if (touchignPlayer)
        {
            if (target != null)
            {

                target.transform.GetComponent<PlayerHealth>().ApplyDamage(damagePerSec *Time.deltaTime);

            }
            Debug.Log("damage passed is " + damagePerSec *  Time.deltaTime);
        }

    }
    void follow()
    {
        agent.destination = target.position;
    }

    
  
    

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent<PlayerHealth>(out PlayerHealth playerHElth))
        {
            touchignPlayer = true;
            agent.isStopped = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.TryGetComponent<PlayerHealth>(out PlayerHealth playerHElth))
        {
            touchignPlayer = false;
            agent.isStopped = false;
        }
    }
    
}
