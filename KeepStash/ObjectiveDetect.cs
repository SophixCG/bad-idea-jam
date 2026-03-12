using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events; 

public class ObjectiveDetect : MonoBehaviour
{
    public UnityEvent onObjectiveDetected; 
    public UnityEvent onObjectiveExit;  
    public GameObject Player; 
    
    void Start()
    {
        
    }
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("playerMovement"))
        {
            onObjectiveDetected.Invoke(); 
        }
    }

}
