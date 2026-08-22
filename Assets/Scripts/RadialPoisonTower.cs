using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class RadialPoisonTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private GameObject radiusCircle;
    [SerializeField] private TextMeshProUGUI levelDisplay;

    [Header("Attribute")]
    [SerializeField] private float targettingRange = 5f;
    [SerializeField] private float aps = .25f; // attacks per second
    [SerializeField] private int PoisonTicks = 5;
    [SerializeField] private float PoisonTicksPerSecond = 2;
    [SerializeField] private int baseUpgradeCost = 100;

    private bool canFire = true;
    private bool musicalFire = false;

    private float apsBase;
    private float targettingRangeBase;
    private int level = 1;

    private float timeUntilFire;


    private void Start()
    {
        apsBase = aps;
        targettingRangeBase = targettingRange;

        upgradeButton.onClick.AddListener(Upgrade);
    }

    private void Update()
    {
        if (!musicalFire)
        {
            timeUntilFire += Time.deltaTime;
            if (timeUntilFire >= 1f / aps)
            {
                PoisonInRange();
                timeUntilFire = 0f;
            }
        }
    }

    public void Fire()
    {
        StartCoroutine(FireDelay());
    }

    IEnumerator FireDelay()
    {
        if (musicalFire && canFire)
        {
            canFire = !canFire;
            PoisonInRange();

            yield return new WaitForSeconds(3 / level);
            canFire = true;
        }
    }

    private void PoisonInRange()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targettingRange, (Vector2)transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            for (int i = 0; i < hits.Length; i++)
            {
                particles.Play();
                RaycastHit2D hit = hits[i];
                Health h = hit.transform.GetComponent<Health>();
                h.TakeTimedDamage(PoisonTicks, PoisonTicksPerSecond);
            }
        }
    }

    public void OpenUpgradeUI()
    {
        upgradeUI.SetActive(true);
        radiusCircle.SetActive(true);
        radiusCircle.transform.localScale = new Vector2(targettingRange * 200, targettingRange * 200);
    }

    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
        radiusCircle.SetActive(false);
        UIManager.main.SetHoveringState(false);
    }

    public void Upgrade()
    {
        if (CalculateCost() > LevelManager.main.currency)
        {
            return;
        }

        LevelManager.main.DecreaseCurrency(CalculateCost());
        level++;

        levelDisplay.text = "LVL: " + level;

        aps = CalculateAPS();
        targettingRange = CalculateRange();

        CloseUpgradeUI();
        Debug.Log("New BPS: " + aps);
        Debug.Log("New Range: " + targettingRange);
        Debug.Log("New Cost: " + CalculateCost());
    }

    public void ChangeMusicalFire()
    {
        musicalFire = !musicalFire;
    }

    private int CalculateCost()
    {
        return Mathf.RoundToInt(baseUpgradeCost * Mathf.Pow(level, 0.8f));
    }

    private float CalculateAPS()
    {
        return apsBase * Mathf.Pow(level, 0.6f);
    }

    private float CalculateRange()
    {
        return targettingRangeBase * Mathf.Pow(level, 0.3f);
    }

    private void OnDrawGizmosSelected()
    {
        /*Handles.color = Color.cyan;
        Handles.DrawWireDisc(transform.position, transform.forward, targettingRange);*/
    }
}
