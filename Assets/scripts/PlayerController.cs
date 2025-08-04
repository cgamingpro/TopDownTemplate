using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Terresquall;


public class PlayerController : MonoBehaviour
{
    [SerializeField] float PlayerSpeed;
    [SerializeField] float rotaionSpeed;
    CharacterController characterController;
    Quaternion targetRotaion;
    [SerializeField] GameObject ActiveWeapon;
    WeaponScript currentWeaponShoot;
    [SerializeField]Animator animator;
    public bool isWalking = false;

    Camera cam;

    //tempraty 

    public float fireRate = 0.1f;//just a time as reate
    float fireTimer;//used ot calcualte total time




    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();

        currentWeaponShoot = ActiveWeapon.GetComponent<WeaponScript>();
        cam = Camera.main;
       
    }


    void Update()
    {  
        
        Vector3 camRight = cam.transform.right;
        camRight.y = 0;
        Vector3 camForwar = cam.transform.forward;
        camForwar.y = 0;
       
        Vector3 input_mov = new Vector3(VirtualJoystick.GetAxis("Horizontal", 0), 0, VirtualJoystick.GetAxis("Vertical", 0));
        input_mov = input_mov.normalized;

        if (input_mov != Vector3.zero) isWalking = true;
        else isWalking = false;
        animator.SetBool("isWalking", isWalking);




        Vector3 moveDir = camRight * input_mov.x + camForwar * input_mov.z;
        moveDir += Vector3.up * -8;

        Vector3 input_rot = new Vector3(VirtualJoystick.GetAxis("Horizontal", 1), 0, VirtualJoystick.GetAxis("Vertical", 1));
        Debug.Log("input rot" + input_rot);
        input_rot = input_rot.normalized;
        Vector3 rotDir = camRight * input_rot.x + camForwar * input_rot.z;

        

        characterController.Move(moveDir * PlayerSpeed * Time.deltaTime);
       
        if (input_rot == Vector3.zero && (input_mov.x != 0 && input_mov.z !=0))
        {
            targetRotaion = Quaternion.LookRotation(moveDir);
            transform.eulerAngles = Vector3.up * Mathf.MoveTowardsAngle(transform.eulerAngles.y, targetRotaion.eulerAngles.y , rotaionSpeed * Time.deltaTime);  
        }
        else if (input_rot != Vector3.zero)
        {
            targetRotaion = Quaternion.LookRotation(rotDir);
            transform.eulerAngles = Vector3.up * Mathf.MoveTowardsAngle(transform.eulerAngles.y, targetRotaion.eulerAngles.y, rotaionSpeed * Time.deltaTime);
        }

        if (fireTimer < fireRate)
        {
            fireTimer += Time.deltaTime;
        }
        Fire();
       
    }

    void Fire()
    {
        if (fireTimer < fireRate) return;

        if (ShootButton.instance.isShooting != null && ShootButton.instance.isShooting)
        {
            currentWeaponShoot.Shoot();
        }

        fireTimer = 0;
    }
}
