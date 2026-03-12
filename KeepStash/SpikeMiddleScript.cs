using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class NewBehaviourScript : MonoBehaviour
{
    private HashSet<Collider2D> triggeredColliders = new HashSet<Collider2D>();
    public LogicScript logic; 
    private Vector3 startPos; 
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !triggeredColliders.Contains(collision))
        {
            triggeredColliders.Add(collision);
            logic.addScore(); 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            triggeredColliders.Remove(collision); 
        }
    }

}
