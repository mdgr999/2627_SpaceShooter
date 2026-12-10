using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {

    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    Vector2 rawMovement;
    bool mustShot = false;

    private void Awake() {
        
    }

    private void OnEnable() {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    void Start() {
        
    }

    void Update() {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;

        if (mustShot) {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
    }

    private void OnDisable() {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    private void OnMove(InputAction.CallbackContext ctx) {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx) {
        mustShot = true;
    }
}