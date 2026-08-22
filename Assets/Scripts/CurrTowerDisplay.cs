using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CurrTowerDisplay : MonoBehaviour
{
    public GameObject TowerHolderParent;
    public Sprite TowerBase;
    public Image TowerBaseDisplay;
    public List<GameObject> TowerHeads;
    public List<GameObject> TowerPrefabs;
    public Image TowerHeadDisplay;
    public TextMeshProUGUI TowerNameDisplay;

    public void DisplayActiveTower(GameObject TowerPrefab)
    {
        TowerHolderParent.SetActive(true);
        TowerBaseDisplay.sprite = TowerBase;
        FindTowerHead(TowerPrefab);
        TowerNameDisplay.text = TowerPrefab.name;
    }

    void FindTowerHead(GameObject TowerPrefab)
    {
        for (int i = 0; i < TowerPrefabs.Count; i++)
        {
            if(TowerPrefab == TowerPrefabs[i])
            {
                TowerHeadDisplay.sprite = TowerPrefabs[i].GetComponent<TowerImagePointer>().SR.sprite;
                TowerHeadDisplay.color = TowerPrefabs[i].GetComponent<TowerImagePointer>().SR.color;
            }
        }
    }

    public void DisplayNoTower()
    {
        TowerHolderParent.SetActive(false);
    }
}
