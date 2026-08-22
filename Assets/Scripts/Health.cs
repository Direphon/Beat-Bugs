using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Referances")]
    [SerializeField] private ParticleSystem ps;
    [SerializeField] public GameObject fullPrefab;

    [Header("Attributes")]
    [SerializeField] private int hitPoints = 2;
    [SerializeField] private int currencyWorth = 50;

    private bool isDestroyed = false;

    public void TakeDamage(int dmg)
    {
        hitPoints -= dmg;
        ps.Play();
        if(hitPoints <= 0 && !isDestroyed)
        {
            gameObject.GetComponent<Collider2D>().enabled = false;
            if (gameObject.GetComponent<EnemyMovement>().WasBaitActive())
            {
                LevelManager.main.SpawnBait(gameObject.transform.position);
            }
            EnemySpawner.onEnemyDestroy.Invoke();
            MusicalEnemySpawner.onEnemyDestroy.Invoke();
            LevelManager.main.IncreaseCurrency(currencyWorth);
            isDestroyed = true;
            Destroy(fullPrefab);
        }
    }

    public void TakeTimedDamage(int dmg, float speed)
    {
        StartCoroutine(TakeTickDamage(dmg, speed));
    }

    IEnumerator TakeTickDamage(int dmg, float speed)
    {
        for(int i = 0; i < dmg; i++)
        {
            yield return new WaitForSeconds(1 / speed);
            TakeDamage(1);
        }
    }
}
