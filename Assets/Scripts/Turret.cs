using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class Turret : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretRotationPoint;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private GameObject radiusCircle;
    [SerializeField] private TextMeshProUGUI levelDisplay;

    [Header("Attribute")]
    [SerializeField] private float targettingRange = 5f;
    [SerializeField] private float rotationSpeed = 300f;
    [SerializeField] private float bps = 1f; // bullets per second
    [SerializeField] private int baseUpgradeCost = 100;

    private float bpsBase;
    private float targettingRangeBase;

    private Transform target;
    private float timeUntilFire;
    private bool canFire = true;
    private bool musicalFire = false;

    private int level = 1;


    private void Start()
    {
        bpsBase = bps;
        targettingRangeBase = targettingRange;
    }
    private void Update()
    {
        if(target == null)
        {
            FindTarget();
            return;
        }

        RotateTowardsTarget();

        if (!CheckTargetIsInRange())
        {
            target = null;
        }
        else
        {
            if (!musicalFire)
            {
                timeUntilFire += Time.deltaTime;
                if (timeUntilFire >= 1f / bps)
                {
                    Shoot();
                    timeUntilFire = 0f;
                }
            }
        }
    }

    public void Fire()
    {
        Debug.Log("Fire at enemy");
        StartCoroutine(FireDelay());
    }

    IEnumerator FireDelay()
    {
        if (canFire)
        {
            canFire = !canFire;
            if (target != null)
            {
                Shoot();
            }
            yield return new WaitForSeconds(3 / level);
            canFire = true;
        }    
    }

    private void Shoot()
    {
        GameObject bulletObject = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        Bullet bulletScript = bulletObject.GetComponent<Bullet>();
        bulletScript.SetTarget(target);

        upgradeButton.onClick.AddListener(Upgrade);
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targettingRange, (Vector2)transform.position, 0f, enemyMask);

        if(hits.Length > 0)
        {
            target = hits[0].transform;
        }
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(target.position, transform.position) <= targettingRange;
    }

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y, target.position.x - transform.position.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        turretRotationPoint.rotation = Quaternion.RotateTowards(turretRotationPoint.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    public void OpenUpgradeUI()
    {
        upgradeUI.SetActive(true);
        radiusCircle.SetActive(true);
        radiusCircle.transform.localScale = new Vector3(targettingRange * 200, targettingRange * 200, 1);
    }

    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
        radiusCircle.SetActive(false);
        UIManager.main.SetHoveringState(false);
    }

    public void Upgrade()
    {
        if(CalculateCost() > LevelManager.main.currency)
        {
            return;
        }

        LevelManager.main.DecreaseCurrency(CalculateCost());
        level++;

        levelDisplay.text = "LVL: " + level;
        
        bps = CalculateBPS();
        targettingRange = CalculateRange();

        CloseUpgradeUI();
        Debug.Log("New BPS: " + bps);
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

    private float CalculateBPS()
    {
        return bpsBase * Mathf.Pow(level, 0.6f);
    }

    private float CalculateRange()
    {
        return targettingRangeBase * Mathf.Pow(level, 0.4f);
    }

    private void OnDrawGizmosSelected()
    {
        /*Handles.color = Color.cyan;
        Handles.DrawWireDisc(transform.position, transform.forward, targettingRange);*/
    }


}
