using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Cancel") && Time.timeScale == 1f)
        {
            LevelManager.main.PauseGame();
        }
        else if (Input.GetButtonDown("Cancel") && Time.timeScale == 0f)
        {
            LevelManager.main.ResumeGame();
        }
    }
}
