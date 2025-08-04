using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShootButton : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    public static ShootButton instance;
    public bool isShooting { get; private set; } = false;

    private void Awake()
    {
        if(instance == null)instance = this;
        else Destroy(instance);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        isShooting = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isShooting = false;
    }
}
