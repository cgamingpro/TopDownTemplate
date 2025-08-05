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
    [SerializeField] float dashMul = 5;
    public bool isdashing = false;
    [SerializeField] float dashCoolDown;
    float dashTimer;
    Camera cam;
    [SerializeField] float moveSmoothign = 1;
    Vector3 smoothMotion;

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
        //moveDir += Vector3.up * -8;
        smoothMotion = Vector3.Lerp(smoothMotion, moveDir, Time.deltaTime * moveSmoothign);

        Vector3 input_rot = new Vector3(VirtualJoystick.GetAxis("Horizontal", 1), 0, VirtualJoystick.GetAxis("Vertical", 1));
        
        input_rot = input_rot.normalized;
        Vector3 rotDir = camRight * input_rot.x + camForwar * input_rot.z;

        
        if(isdashing)
        {
            characterController.Move(smoothMotion * PlayerSpeed * Time.deltaTime * dashMul);
            Debug.Log("move dash called");
           
        }
        else
        {
            characterController.Move(smoothMotion * PlayerSpeed * Time.deltaTime);
        }
       
       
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
        if(dashTimer < dashCoolDown)
        {
            dashTimer += Time.deltaTime;
        }
        float targetFOv = isdashing ? 6f : 5f;
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetFOv, Time.deltaTime * 5f);
        Fire();
       
    }
    public void dash()
    {
        if (dashTimer < dashCoolDown) return;
        
        isdashing = true;
        
        dashTimer = 0;
        Debug.Log("log fx is called ");
        StartCoroutine(endDash());
    }
    IEnumerator endDash()
    {
        yield return new WaitForSeconds(.2f);
        isdashing = false;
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
