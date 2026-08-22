using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{

    public static SceneController main;

    private void Awake()
    {
        main = this;
    }
    public void RestartScene()
    {
        string currSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currSceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
    }
}
