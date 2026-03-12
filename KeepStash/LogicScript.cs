using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System;

public class LogicScript : MonoBehaviour
{
    public TMP_Text scoreText; 
    public int score = 0;
    public int maxScore = 3; 
    public GameObject gameOverScreen; 
    public GameObject gameWinScreen; 
    public Transform jeff; 
    public float moveDistance = 2f; 

    public void Update()
    {
        QuitGame(); 
    }

    public void handleJeff()
    {
        if (jeff != null)
        {
            jeff.position += new Vector3(moveDistance, 0, 0);
        }
        
    }

    public void addScore()
    {
        score++; 
        scoreText.text = score.ToString(); 

        if (score >= maxScore)
        {
            gameWin(); 
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true); 
    }

    public void gameWin()
    {
        gameWinScreen.SetActive(true); 
    }

    public void QuitGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}