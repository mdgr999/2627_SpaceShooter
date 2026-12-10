using UnityEngine;

public class Enemy : MonoBehaviour {

    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
   
    void Start() {
        Destroy(gameObject, lifeTime);
    }

    void Update() {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        Destroy(gameObject);
    }
}