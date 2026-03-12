using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorGameObjectGameObjectController : MonoBehaviour
{
    public GameObject DoorGameObject;
    public float openRot, closeRot, speed;
    public bool opening;
    void Update()
    {
        Vector3 currentRot = DoorGameObject.transform.localEulerAngles;
        if (opening)
        {
            if (currentRot.y < openRot)
            {
                DoorGameObject.transform.localEulerAngles = Vector3.Lerp(currentRot, new Vector3(currentRot.x, openRot, currentRot.z), speed * Time.deltaTime);
            }
        }
        else
        {
            if (currentRot.y > closeRot)
            {
                DoorGameObject.transform.localEulerAngles = Vector3.Lerp(currentRot, new Vector3(currentRot.x, closeRot, currentRot.z), speed * Time.deltaTime);
            }
        }
    }


    public void ToggleDoorGameObjectGameObject()
    {
        opening = !opening;
    }
}