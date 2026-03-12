using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSpikes : MonoBehaviour
{
    private HashSet<Collider2D> triggeredColliders = new HashSet<Collider2D>();
    public float MoveSpeed = 15;
    public float endZone = -14;  

    void Update()
    {
        transform.position = transform.position + (Vector3.left * MoveSpeed) * Time.deltaTime; 

        if (transform.position.x < endZone)
        {
            Destroy(gameObject); 
        }
    }
}
