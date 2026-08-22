using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color hoverColor;
    
    
    [SerializeField] private AllTowers AT;
    private GameObject towerObj;
    private Turret turret;
    private RadialTurret RTurret;
    private RadialPoisonTower RPTurret;
    private MagnifyingGlassTower MGTower;
    private Color startColor;

    private void Start()
    {
        startColor = sr.color;
        AT = FindAnyObjectByType<AllTowers>();
    }

    private void OnMouseEnter()
    {
        if (UIManager.main.IsHoveringUI())
        {
            return;
        }
        sr.color = hoverColor;
    }

    private void OnMouseExit()
    {
        sr.color = startColor;
    }

    private void OnMouseDown()
    {
        if (UIManager.main.IsHoveringUI())
        {
            return;
        }
        if(towerObj != null)
        {
            if(turret != null)
            {
                turret.OpenUpgradeUI();
            }
            else if (RTurret != null)
            {
                RTurret.OpenUpgradeUI();
            }else if (RPTurret != null)
            {
                RPTurret.OpenUpgradeUI();
            }else if (MGTower != null)
            {
                MGTower.OpenUpgradeUI();
            }
            return;
        }

        Tower towerToBuild = BuildManager.main.GetSelectedTower();

        if(towerToBuild.cost > LevelManager.main.currency)
        {
            Debug.Log("tower is too expensive");
            return;
        }

        LevelManager.main.DecreaseCurrency(towerToBuild.cost);

        towerObj = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
        towerObj.TryGetComponent<Turret>(out turret);
        towerObj.TryGetComponent<RadialTurret>(out RTurret);
        towerObj.TryGetComponent<RadialPoisonTower>(out RPTurret);
        towerObj.TryGetComponent<MagnifyingGlassTower>(out MGTower);

        if (towerObj.GetComponent<Turret>() != null)
        {
            Debug.Log("Adding Turret");
            AT.AddTurret(towerObj);
        }
        if (towerObj.GetComponent<RadialTurret>() != null)
        {
            AT.AddRadialTurret(towerObj);
        }
        if (towerObj.GetComponent<RadialPoisonTower>() != null)
        {
            AT.AddRadialPoisonTurret(towerObj);
        }if (towerObj.GetComponent<MagnifyingGlassTower>() != null)
        {
            AT.AddMagnifyingGlassTower(towerObj);
        }
        sr.enabled = false;
    }
}
