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

    public void FireOnBeat()//multiple with differend beat cooldown values?
    {
        Debug.Log("Beat Fire");
        Debug.Log(allTurrets.Count);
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
            Debug.Log("Fire Turret");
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
        Debug.Log("Added Turret to total: "  + allTurrets.Count);
    }
    public void AddRadialTurret(GameObject newRTurret)
    {
        Debug.Log("Adding Radial Turret");
        allRadialTurrets.Add(newRTurret);
    }
    public void AddRadialPoisonTurret(GameObject newRPTurret)
    {
        Debug.Log("Adding Radial Poison Turret");
        allRadialPoisonTurrets.Add(newRPTurret);
    }
    public void AddMagnifyingGlassTower(GameObject newMGTower)
    {
        allMGTowers.Add(newMGTower);
    }
}
