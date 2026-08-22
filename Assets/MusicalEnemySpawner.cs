using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Audio;

public class MusicalEnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] bool MusicStopped = false;
    [SerializeField] private GameObject WinScreen;
    [SerializeField] private GameObject Canvas;
    [SerializeField] private GameObject SongChoice;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    private int enemiesRemaining = 0;


    private void Awake()
    {
        onEnemyDestroy.AddListener(RemoveEnemyFromList);
    }
    public void SpawnAnt()
    {
        GameObject prefabToSpawn = enemyPrefabs[0];
        Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        enemiesRemaining++;
    }
    public void SpawnCricket()
    {
        GameObject prefabToSpawn = enemyPrefabs[1];
        Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        enemiesRemaining++;
    }
    public void SpawnFly()
    {
        GameObject prefabToSpawn = enemyPrefabs[2];
        Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        enemiesRemaining++;
    }
    public void SpawnMosquito()
    {
        GameObject prefabToSpawn = enemyPrefabs[3];
        Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        enemiesRemaining++;
    }
    public void SpawnRoach()
    {
        GameObject prefabToSpawn = enemyPrefabs[4];
        Instantiate(prefabToSpawn, LevelManager.main.startPoint.position, Quaternion.identity);
        enemiesRemaining++;
    }

    public void RemoveEnemyFromList()
    {
        enemiesRemaining--;
    }

    public void StartSongCountdown(AudioSource AS)
    {
        StartCoroutine(SongCountdown(AS.clip));
    }

    IEnumerator SongCountdown(AudioClip AC)
    {
        yield return new WaitForSeconds(AC.length);
        MusicStopped = true;
        while(enemiesRemaining > 1)
        {
            yield return new WaitForSeconds(1f);
        }
        WinScreen.SetActive(true);
        Canvas.SetActive(true);
        SongChoice.SetActive(true);
    }
}
