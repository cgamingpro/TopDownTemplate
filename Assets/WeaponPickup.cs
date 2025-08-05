using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickup : MonoBehaviour
{

    enum WeaponType { w1, w2}
    [SerializeField] WeaponType type;
    GameObject player;
    public GameObject weaponPrefab;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        Transform[] allCHildren = player.GetComponentsInChildren<Transform>(true);

        if (type == WeaponType.w1)
        {
            foreach (Transform t in allCHildren)
            {
                if (t.gameObject.name == "w1")
                {
                    weaponPrefab = t.gameObject;
                }
            }
        }
        else if (type == WeaponType.w2)
        {
            foreach(Transform t in allCHildren)
            {
                if(t.gameObject.name == "w2")
                {
                    weaponPrefab = t.gameObject;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
