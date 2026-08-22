using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject bait;
    [SerializeField] private GameObject lightBeam;
    [SerializeField] private GameObject lightBeamParent;

    [Header("Attributes")]
    [SerializeField] private float moveSpeed = 2f;

    private Transform target;
    private int pathIndex = 1;
    private bool returningToBase = false;

    private float baseSpeed;

    private void Start()
    {
        changePathTarget();
        baseSpeed = moveSpeed;
        bait.SetActive(false);
    }

    private void Update()
    {
        if(Vector2.Distance(target.position, transform.position) <= 0.1f)
        {
            if (pathIndex <= 0)
            {
                //has returned to base
                LevelManager.main.DecreaseHP();
                EnemySpawner.onEnemyDestroy.Invoke();
                Destroy(gameObject.GetComponent<Health>().fullPrefab);
                return;
            }
            else if(pathIndex >= LevelManager.main.path.Length - 1 && !returningToBase)
            {
                bait.SetActive(true);
                returningToBase = true;
                pathIndex--;
                changePathTarget();
            }
            else if(returningToBase == false)
            {
                pathIndex++;
                changePathTarget();
            }
            else
            {
                pathIndex--;
                changePathTarget();
            }
        }
    }

    private void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;

        rb.velocity = direction * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.tag == "Food" && !returningToBase)
        {
            Destroy(collision.collider.gameObject);
            returningToBase = true;
            pathIndex--;
            changePathTarget();
            bait.SetActive(true);
        }
    }

    private void changePathTarget()
    {
        target = LevelManager.main.path[pathIndex];
        Vector2 direction = (target.position - transform.position);
        if(Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
                //Debug.Log("Look Right");
            }
            else if (direction.x < 0)
            {
                gameObject.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
                //Debug.Log("Look Left");
            }
        }
        else
        {
            if (direction.y > 0)
            {
                gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
                //Debug.Log("Look Up");
            }
            else if (direction.y < 0)
            {
                gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                //Debug.Log("Look Down");
            }
        }
    }

    public void UpdateSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void ResetSpeed()
    {
        moveSpeed = baseSpeed;
    }

    public bool WasBaitActive()
    {
        return bait.activeInHierarchy;
    }
    public void MagnifyingGlass(bool on, Vector3 posOfTower)
    {
        lightBeam.SetActive(on);
        if (on)
        {
            GameObject newLightBeamParent = Instantiate(lightBeamParent, new Vector3(0f, 0f, 0f), Quaternion.identity, lightBeamParent.transform.parent.transform);
            newLightBeamParent.transform.localPosition = new Vector3(0f, 0f, 0f);
            GameObject newLightBeam = Instantiate(lightBeam, newLightBeamParent.transform.localPosition, Quaternion.identity, newLightBeamParent.transform);
            newLightBeam.GetComponent<TrackTower>().target = posOfTower;
            newLightBeam.SetActive(true);
            //instantiate new Light for in the case of multiple towers at once
        }
    }
}
