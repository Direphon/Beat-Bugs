using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Referances")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private int bulletDamage = 1;

    private Transform target;

    private void Start()
    {
        StartCoroutine(Decay());
    }
    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    IEnumerator Decay()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        if (!target)
        {
            return;
        }
        Vector2 direction = (target.position - transform.position).normalized;

        rb.velocity = direction * bulletSpeed;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        other.gameObject.GetComponent<Health>().TakeDamage(bulletDamage);
        //deal damage
        Destroy(gameObject);
    }
}
