using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks.Sources;
using System.Xml.Serialization;
using UnityEngine.Events;

public class GameManager : MonoBehaviour 
{

    [Header("PlayerScore")]
    public TMP_Text scoreText;
    public TMP_Text objectiveText;
    public GameObject objectiveCanvas; 

    public GameObject ObjectiveDetectBox; 
    public int score = 0;  
    public int maxScore = 4; 
    private bool taskFinished = false; 
    // private bool ShowObjective = false; 

    public UnityEvent onObjectiveReward; 


    void Update()
    {
        QuitGame();
    }

    public void QuitGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit(); 
        }
    }

    public void ScorePoint()
    {
        if (taskFinished) return; 
        
        score++;
        scoreText.text = score.ToString("SCORE: " + score);

        if (score >= maxScore)
        {
            TaskComplete(); 
        }
    }

    public void RevokePoint()
    {
        if (taskFinished) return; 

        score--;
        scoreText.text = score.ToString(); 
    }

    public void TaskComplete()
    {   
        taskFinished = true; 
        score = maxScore; 
        scoreText.text = "TASK COMPLETE";   
        objectiveText.text = "";     

        onObjectiveReward.Invoke(); 
    }

    public void StartObjective()
    {
        ShowObjective(); 
    } 

    public void EndObjective()
    {
        HideObjective(); 
    }

    public void ShowObjective()
    {
        {
            Debug.Log("OBJECTIVE: Put all boxes in green area.");  
            objectiveText.text = "OBJECTIVE: Put all boxes in green area";
            
            // objectiveCanvas.ShowObjective(true)
            // objectiveCanvas.SetActive(true);  

            if (ObjectiveDetectBox != null)
            {
                objectiveCanvas.SetActive(true); 
                ObjectiveDetectBox.SetActive(false); 
            }
        }
 
    }

    public void HideObjective()
    {
        {
            Debug.Log(""); 
            objectiveText.text = "";           
        }
    }

}
