using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet1 : MonoBehaviour
{
    [SerializeField] GameObject hitfx;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag != "bullet")
        {
            if(collision.gameObject.TryGetComponent<ApplyDemage>(out ApplyDemage applyDemage))
            {
                applyDemage.apply(20);
            }

            ContactPoint contactpoint = collision.contacts[0];
            Instantiate(hitfx,contactpoint.point,Quaternion.LookRotation(contactpoint.point.normalized));

            Destroy(gameObject);
            Debug.Log("the collsion one called" + collision.gameObject.name);
        }
      
    }
    private void OnEnable()
    {
        Destroy(gameObject, 10);
    }
}
 