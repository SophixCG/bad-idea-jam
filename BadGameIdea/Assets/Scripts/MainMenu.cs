using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    
    void Update()
    {
        CookGame();        
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game"); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void CookGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}
