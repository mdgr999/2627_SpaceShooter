using UnityEngine;

public class EnemyShot : MonoBehaviour {

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 8f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private Vector2 direction = Vector2.down;
    private bool hasHit = false;

    public void Initialize(Vector2 newDirection) {
        direction = newDirection.normalized;
    }

    private void Start() {
        Destroy(gameObject, lifeTime);
    }

    private void Update() {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (hasHit)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player != null && !player.IsDead) { 
            hasHit = true;

            player.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}