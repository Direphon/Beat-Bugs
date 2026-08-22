using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Audio;
using TelePresent.AudioSyncPro;

public class MusicalEnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] bool MusicStopped = false;
    [SerializeField] private GameObject WinScreen;
    [SerializeField] private GameObject Canvas;
    [SerializeField] private GameObject SongChoice;
    GameObject prefabEnemy;
    AudioSourcePlus ASP;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    private int enemiesRemaining = 0;
    private int timePaused = 0;
    private bool isPaused = false;


    private void Awake()
    {
        onEnemyDestroy.AddListener(RemoveEnemyFromList);
    }
    public void SpawnAnt()
    {
        GameObject prefabToSpawn = enemyPrefabs[0];
        prefabEnemy = Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        prefabEnemy.GetComponentInChildren<Health>().SpawnHPChanger((GameObject.FindGameObjectWithTag("Song").GetComponent<AudioSource>().time / 45));
        prefabEnemy = null;
        enemiesRemaining++;
        MakeEnemiesDance("Ant");
    }
    public void SpawnCricket()
    {
        GameObject prefabToSpawn = enemyPrefabs[1];
        prefabEnemy = Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        prefabEnemy.GetComponentInChildren<Health>().SpawnHPChanger((GameObject.FindGameObjectWithTag("Song").GetComponent<AudioSource>().time / 45));
        prefabEnemy = null;
        enemiesRemaining++;
        MakeEnemiesDance("Cricket");
    }
    public void SpawnFly()
    {
        GameObject prefabToSpawn = enemyPrefabs[2];
        prefabEnemy = Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        prefabEnemy.GetComponentInChildren<Health>().SpawnHPChanger((GameObject.FindGameObjectWithTag("Song").GetComponent<AudioSource>().time / 45));
        prefabEnemy = null;
        enemiesRemaining++;
        MakeEnemiesDance("Fly");
    }
    public void SpawnMosquito()
    {
        GameObject prefabToSpawn = enemyPrefabs[3];
        prefabEnemy = Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        prefabEnemy.GetComponentInChildren<Health>().SpawnHPChanger((GameObject.FindGameObjectWithTag("Song").GetComponent<AudioSource>().time / 45));
        prefabEnemy = null;
        enemiesRemaining++;
        MakeEnemiesDance("Mosquito");
    }
    public void SpawnRoach()
    {
        GameObject prefabToSpawn = enemyPrefabs[4];
        prefabEnemy = Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        prefabEnemy.GetComponentInChildren<Health>().SpawnHPChanger((GameObject.FindGameObjectWithTag("Song").GetComponent<AudioSource>().time / 45));
        prefabEnemy = null;
        enemiesRemaining++;
        MakeEnemiesDance("Roach");
        
    }

    public void MakeEnemiesDance(string enemyTag)
    {
        foreach(GameObject GO in GameObject.FindGameObjectsWithTag(enemyTag))
        {
            GO.GetComponent<EnemyMovement>().Dance();
        }
    }

    public void RemoveEnemyFromList()
    {
        enemiesRemaining--;
    }

    public void StartSongCountdown(AudioSourcePlus ASP)
    {
        //ASP.PlayAudio();
        StartCoroutine(SongCountdown(ASP));
    }

    IEnumerator SongCountdown(AudioSourcePlus ASPtemp)
    {
        ASP = ASPtemp;
        AudioClip AC = ASP.audioSource.clip;
        yield return new WaitForSeconds(.1f);
        ASP.PlayAudio();
        //ASP.audioSource.PlayOneShot(AC);
        yield return new WaitForSeconds(AC.length);
        while(timePaused > 0)
        {
            yield return new WaitForSeconds(1f);
            timePaused--;
        }
        MusicStopped = true;
        while(enemiesRemaining > 1)
        {
            yield return new WaitForSeconds(1f);
        }
        WinScreen.SetActive(true);
        Canvas.SetActive(true);
        SongChoice.SetActive(true);
    }

    public void PauseSpawner()
    {
        isPaused = true;
        ASP.PauseAudio();
        StartCoroutine(PausedCounter());
    }

    IEnumerator PausedCounter()
    {
        while (isPaused)
        {
            timePaused++;
            yield return new WaitForSeconds(1f);
        }
    }

    public void ResumeSpawner()
    {
        isPaused = false;
        ASP.PlayAudio();
    }
}
