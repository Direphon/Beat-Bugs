using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackTower : MonoBehaviour
{
    [SerializeField] private GameObject rotationPoint;
    [SerializeField] private GameObject enemyCharacter;
    public Vector3 target = new Vector3(0f, 0f, 0f);
    [SerializeField] float distance = 0f;


    private void Start()
    {
        rotationPoint = gameObject.transform.parent.gameObject;
        enemyCharacter = rotationPoint.transform.parent.GetComponentInChildren<EnemyMovement>().gameObject;
        this.gameObject.transform.position = new Vector3(0f, 0f, 0f);
        SetNormalTriangle();

        StartCoroutine(DelayDelete());
    }
    private void Update()
    {
        RotateTowardsTarget(10000);
        SetDistance();
    }
    private void RotateTowardsTarget(int speed)
    {
        float angle = Mathf.Atan2(target.y - transform.position.y, target.x - transform.position.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        rotationPoint.transform.rotation = Quaternion.RotateTowards(rotationPoint.transform.rotation, targetRotation, speed * Time.deltaTime);
    }
    private void SetDistance()
    {
        distance = Vector3.Distance(enemyCharacter.transform.position, target);
        this.transform.localScale = new Vector3(1f, distance, 1f);
        this.transform.localPosition = new Vector3(0f, distance - 0.6f, 0f);
    }

    private void SetNormalTriangle()
    {
        this.transform.localPosition = new Vector3(0f, .6f, 0f);
    }

    IEnumerator DelayDelete()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject.transform.parent.gameObject);
    }
}
