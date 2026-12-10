using System;
using UnityEngine;

public class Shot : MonoBehaviour {

    [Header("Movement")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 5f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private bool hasHit = false;
    
    private void Start() {
        Destroy(gameObject, lifeTime);
    }

    private void Update() {
        transform.position += transform.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (hasHit)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null) {
            hasHit = true;

            enemy.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}