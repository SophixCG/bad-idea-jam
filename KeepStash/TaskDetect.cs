using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events; 

public class TaskDetect : MonoBehaviour
{
    public UnityEvent onTaskEnter; 
    public UnityEvent onTaskExit; 
    public GameObject box; 
    
    void Start()
    {
        
    }
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            onTaskEnter.Invoke(); 
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            onTaskExit.Invoke(); 
        }
    }

}
