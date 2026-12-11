using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private float screenPadding = 0.1f;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float fireInterval = 0.25f;
    [SerializeField] private float tripleShotAngle = 15f;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    Vector2 rawMovement;
    private float nextFireTime;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    private PlayerPowerUps playerPowerUps;

    private void Awake() {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        playerPowerUps = GetComponent<PlayerPowerUps>();
    }

    private void OnEnable() {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }
    
    private void Update() {
        if (GameManager.Instance != null) {
            if (!GameManager.Instance.IsPlaying)
                return;
        }

        MovePlayer();
        HandleShooting();
        HandleBomb();
    }

    private void MovePlayer() {
        Vector2 movement = Vector2.ClampMagnitude(rawMovement, 1f);

        transform.position += (Vector3)(movement * movementSpeed) * Time.deltaTime;

        ClampPosition();
    }

    private void ClampPosition() {
        if (mainCamera == null)
            return;

        float cameraHeight = mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        Vector3 cameraPosition = mainCamera.transform.position;

        float halfWidth = spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0f;
        float halfHeight = spriteRenderer != null ? spriteRenderer.bounds.extents.y : 0f;

        float minX = cameraPosition.x - cameraWidth + halfWidth + screenPadding;
        float maxX = cameraPosition.x + cameraWidth - halfWidth - screenPadding;
        float minY = cameraPosition.y - cameraHeight + halfHeight + screenPadding;
        float maxY = cameraPosition.y + cameraHeight - halfHeight - screenPadding;

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;
    }

    private void HandleShooting() {
        if(shot.action.IsPressed() && Time.time >= nextFireTime) {
            Fire();

            float multiplier = playerPowerUps != null ? playerPowerUps.FireRateMultiplier : 1f;

            nextFireTime = Time.time + fireInterval / Mathf.Max(multiplier, 0.01f);
        }
    }

    private void Fire() {
        SpawnShot(0f);

        if (playerPowerUps != null && playerPowerUps.HasTripleShot) {
            SpawnShot(-tripleShotAngle);
            SpawnShot(tripleShotAngle);
        }
    }

    private void SpawnShot(float angle) {
        Instantiate(
            shotPrefab,
            shotPosition.position,
            Quaternion.Euler(0f, 0f, angle)
        );
    }

    private void HandleBomb() {
        if (playerPowerUps == null)
            return;

        if (bomb.action.WasPressedThisFrame()) {
            playerPowerUps.UseBomb();
        }
    }

    private void OnDisable() {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        rawMovement = Vector2.zero;
    }

    private void OnMove(InputAction.CallbackContext ctx) {
        rawMovement = ctx.ReadValue<Vector2>();
    }
}