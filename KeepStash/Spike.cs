using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    private HashSet<Collider2D> triggeredColliders = new HashSet<Collider2D>();
    public LogicScript logic; 
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !triggeredColliders.Contains(collision))
        {
            triggeredColliders.Add(collision);
            logic.handleJeff(); 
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

