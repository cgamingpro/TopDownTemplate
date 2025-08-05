using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField]List<GameObject> availableWeapon = new List<GameObject>();
    CharacterController characterController;
    int currentIndex = 0;
    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        EquipWeapon();

    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if(hit.transform.TryGetComponent<WeaponPickup>(out WeaponPickup pickupHit))
        {
            if (!availableWeapon.Contains(pickupHit.weaponPrefab))
            {
                availableWeapon.Add(pickupHit.weaponPrefab);
            }
            EquipWeapon(availableWeapon.Count - 1);
            Destroy(hit.gameObject);
        }
    }

    public void EquipWeapon(int index = 0)
    {
        foreach (var weapon in availableWeapon)
        {
            weapon.SetActive(false);
        }
        currentIndex = index;
        availableWeapon[index].gameObject.SetActive(true);
    }

    public void nextWeapon()
    {
        foreach (var weapon in availableWeapon)
        {
            weapon.SetActive(false);
        }

        currentIndex++;
        if (currentIndex >= availableWeapon.Count)
        {
            currentIndex = 0;
        }
        EquipWeapon(currentIndex);
    }
    public void previousWeapon()
    {
        foreach(var weapon in availableWeapon)
        {
            weapon.SetActive(false);
        }
        currentIndex--;
        if(currentIndex < 0)
        {
            currentIndex = availableWeapon.Count - 1;
        }
        EquipWeapon(currentIndex);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
