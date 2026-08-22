using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] GameObject PauseScreen;
    [SerializeField] GameObject BadEndScreen;
    [SerializeField] GameObject GoodEndScreen;
    [SerializeField] GameObject Bait;


    public static LevelManager main;

    public Transform startPoint;
    public Transform[] path;

    public int HP = 10;
    public int currency;

    private void Awake()
    {
        main = this;
    }

    private void Start()
    {
        //currency = 100;
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
    }
    public bool DecreaseCurrency(int amount)
    {
        if(amount <= currency)
        {
            //buy item
            currency -= amount;
            return true;
        }
        else
        {
            Debug.Log("Not enough currency to buy item");
            return false;
        }
    }

    public void DecreaseHP()
    {
        HP--;
        if(HP < 1)
        {
            BadEndGame();
        }
    }

    public void BadEndGame()
    {
        PauseGame();
        BadEndScreen.SetActive(true);
    }

    public void GoodEndGame()
    {
        PauseGame();//?
        GoodEndScreen.SetActive(true);
    }

    public void PauseGame()
    {
        PauseScreen.SetActive(true);
        SceneController.main.PauseGame();
    }
    public void ResumeGame()
    {
        PauseScreen.SetActive(false);
        SceneController.main.ResumeGame();
    }

    public void SpawnBait(Vector3 position)
    {
        Instantiate(Bait, position, Quaternion.identity);
    }
}
