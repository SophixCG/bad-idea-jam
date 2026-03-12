using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipGravity : MonoBehaviour
{
    void OnTriggerEnter(Collider col)
    {
        if (col.attachedRigidbody != null)
        {
            FlipDirection(transform.forward, col.attachedRigidbody.transform); 
        }
    }

    void FlipDirection(Vector3 newUpDirection, Transform tr )
    {
        float angleBetweenUpDirection = Vector3.Angle(newUpDirection, tr.up);
        float angleThreshold = 0.001f; 

        if (angleBetweenUpDirection > angleThreshold)
        {
            return;
        }

        Quaternion rotationDifference = Quaternion.FromToRotation(tr.up, newUpDirection);
        tr.rotation = rotationDifference * tr.rotation;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, transform.localScale); 
    }
}
