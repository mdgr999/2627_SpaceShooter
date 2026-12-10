using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour {

    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 5F;
    
    void Start() {
        Destroy(gameObject, lifeTime);
    }

    void Update() {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }
}