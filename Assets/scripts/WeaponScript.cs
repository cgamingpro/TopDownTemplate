using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    public int AmmoCount = 999;
    [SerializeField] float bulletForce = 10f;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject ejectPrefb;
    [SerializeField] GameObject shootORigon;
    [SerializeField] GameObject ejectOrigion;

    [SerializeField] AudioClip shootSound;
    AudioSource shootSoundSource;
    

    // Start is called before the first frame update
    void Start()
    {
        shootSoundSource = GetComponent<AudioSource>();
    }

    public void Shoot()
    {
        if (AmmoCount <= 0) return;
        shootSoundSource.PlayOneShot(shootSound);
        GameObject bullet = Instantiate(bulletPrefab,shootORigon.transform.position,Quaternion.FromToRotation(Vector3.forward,shootORigon.transform.forward));
        bullet.GetComponent<Rigidbody>().AddForce(shootORigon.transform.forward * bulletForce,ForceMode.Impulse);
        bullet.GetComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.Continuous;

        GameObject cartridge = Instantiate(ejectPrefb, ejectOrigion.transform.position, Quaternion.FromToRotation(Vector3.forward, ejectOrigion.transform.right));
        cartridge.GetComponent<Rigidbody>().AddForce(ejectOrigion.transform.right * 1,ForceMode.Impulse);
        Destroy(cartridge, 15f);
        AmmoCount--;
        
    }
}
