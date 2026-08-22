using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllTowers : MonoBehaviour
{
    [Header("References")]
    private List<GameObject> allRadialTurrets = new List<GameObject>();
    private List<GameObject> allRadialPoisonTurrets = new List<GameObject>();
    private List<GameObject> allTurrets = new List<GameObject>();
    private List<GameObject> allMGTowers = new List<GameObject>();

    int returnable = 0;

    public void FireOnBeat()//multiple with differend beat cooldown values?
    {
        //Debug.Log("Beat Fire");
        //Debug.Log(allTurrets.Count);
        foreach (GameObject t in allRadialTurrets)
        {
            t.GetComponent<RadialTurret>().Fire();
        }
        foreach (GameObject t in allRadialPoisonTurrets)
        {
            t.GetComponent<RadialPoisonTower>().Fire();
        }
        foreach (GameObject t in allTurrets)
        {
            //Debug.Log("Fire Turret");
            t.GetComponent<Turret>().Fire();
        }
        foreach(GameObject t in allMGTowers)
        {
            t.GetComponent<MagnifyingGlassTower>().Fire();
        }
    }

    public void AddTurret(GameObject newTurret)
    {
        allTurrets.Add(newTurret);
        //Debug.Log("Added Turret to total: "  + allTurrets.Count);
    }
    public void AddRadialTurret(GameObject newRTurret)
    {
        //Debug.Log("Adding Radial Turret");
        allRadialTurrets.Add(newRTurret);
    }
    public void AddRadialPoisonTurret(GameObject newRPTurret)
    {
        //Debug.Log("Adding Radial Poison Turret");
        allRadialPoisonTurrets.Add(newRPTurret);
    }
    public void AddMagnifyingGlassTower(GameObject newMGTower)
    {
        allMGTowers.Add(newMGTower);
    }

    public int GiveNumOfTowers(string towerName)
    {
        returnable = 0;
        switch (towerName)
        {
            case "Fire Tower":
                Debug.Log("num of Mag Tower: " + allMGTowers.Count);
                return allMGTowers.Count;

            case "Poison Tower":
                Debug.Log("num of Pois Tower: " + allRadialPoisonTurrets.Count);
                return allRadialPoisonTurrets.Count;

            case "Freeze Tower":
                Debug.Log("num of Slow Tower: " + allRadialTurrets.Count);
                return allRadialTurrets.Count;

            case "Salt Gun":
                foreach (GameObject GO in allTurrets)
                {
                    if (GO.name == "Salt Turret(Clone)")
                    {
                        returnable++;
                    }
                    else
                    {
                        Debug.Log("non correct tower name = '" + GO.name + "'");
                    }
                }
                Debug.Log("num of Reg Tower: " + returnable);
                return returnable;

            case "Salt Sniper":
                foreach (GameObject GO in allTurrets)
                {
                    if (GO.name == "Sniper Turret(Clone)")
                    {
                        returnable++;
                    }
                }
                Debug.Log("num of Snip Tower: " + returnable);
                return returnable;

            default:
                return 0;
        }
    }
}
