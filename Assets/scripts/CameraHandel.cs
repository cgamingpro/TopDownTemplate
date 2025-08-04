using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraHandel : MonoBehaviour
{
    Transform target;
    Vector3 targetVector;
    [SerializeField] Vector3 cameraOFfset;
    [SerializeField] float followSpeed;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        targetVector = new Vector3 (target.transform.position.x + cameraOFfset.x,transform.position.y,target.transform.position.z + cameraOFfset.z);
        transform.position = Vector3.Lerp(transform.position, targetVector, Time.deltaTime * followSpeed);

    }
}
