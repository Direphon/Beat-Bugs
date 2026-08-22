using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpeningMenuScript : MonoBehaviour
{
    public void ExitApplication()
    {
        Application.Quit();
    }

    public void ChangeSceneByNumber(int SceneNum)
    {
        SceneManager.LoadScene(SceneNum);
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LinkWebsite(string websiteLink)
    {
        Application.OpenURL(websiteLink);
    }
}
