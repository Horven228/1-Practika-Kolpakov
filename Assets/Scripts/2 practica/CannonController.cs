using UnityEngine;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private TrajectoryRenderer _trajectoryRenderer;
    [SerializeField] private GameObject _projectilePrefab;

    [Header("Управление")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotateSpeed = 90f;
    [SerializeField] private float _pitchSpeed = 45f;
    [SerializeField] private float _muzzleVelocity = 20f;

    [Header("Случайные параметры снаряда")]
    [SerializeField] private Vector2 _massRange = new Vector2(0.5f, 2.0f);
    [SerializeField] private Vector2 _radiusRange = new Vector2(0.05f, 0.2f);

    [Header("Физические константы")]
    [SerializeField] private float _dragCoefficient = 0.47f;
    [SerializeField] private float _airDensity = 1.225f;
    [SerializeField] private Vector3 _wind = Vector3.zero;

    private float _currentMass;
    private float _currentRadius;

    private void Start()
    {
        if (_trajectoryRenderer == null)
            _trajectoryRenderer = GetComponent<TrajectoryRenderer>();

        if (_launchPoint == null)
        {
            Debug.LogError("LaunchPoint не назначен!");
            return;
        }

        RandomizeProjectileParams();
        UpdateTrajectoryPreview();
    }

    private void Update()
    {
        HandleInput();
        UpdateTrajectoryPreview();
    }

    private void HandleInput()
    {
        HandleMovement();
        HandleRotation();
        HandlePitch();
        HandleShooting();
    }

    private void HandleMovement()
    {
        Vector3 moveInput = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) moveInput.z += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.z -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        if (moveInput.magnitude > 0.1f)
        {
            Vector3 worldMove = transform.forward * moveInput.z + transform.right * moveInput.x;
            transform.position += worldMove * _moveSpeed * Time.deltaTime;
        }
    }

    private void HandleRotation()
    {
        float rotationInput = 0f;

        if (Keyboard.current.qKey.isPressed) rotationInput -= 1;
        if (Keyboard.current.eKey.isPressed) rotationInput += 1;

        if (Mathf.Abs(rotationInput) > 0.1f)
        {
            transform.Rotate(Vector3.up, rotationInput * _rotateSpeed * Time.deltaTime);
        }
    }

    private void HandlePitch()
    {
        if (_launchPoint == null) return;

        float pitchInput = 0f;

        if (Keyboard.current.upArrowKey.isPressed) pitchInput += 1;
        if (Keyboard.current.downArrowKey.isPressed) pitchInput -= 1;

        if (Mathf.Abs(pitchInput) > 0.1f)
        {
            _launchPoint.Rotate(Vector3.right, pitchInput * _pitchSpeed * Time.deltaTime, Space.Self);

            Vector3 localEuler = _launchPoint.localEulerAngles;
            float xRotation = localEuler.x > 180 ? localEuler.x - 360 : localEuler.x;
            xRotation = Mathf.Clamp(xRotation, -15f, 85f);
            _launchPoint.localEulerAngles = new Vector3(xRotation, 0f, 0f);
        }
    }

    private void HandleShooting()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Fire();
        }
    }

    private void UpdateTrajectoryPreview()
    {
        if (_trajectoryRenderer != null && _launchPoint != null)
        {
            Vector3 launchVelocity = _launchPoint.forward * _muzzleVelocity;

            
            _trajectoryRenderer.UpdateProjectileParams(_currentMass, _currentRadius);
            _trajectoryRenderer.DrawWithAirEuler(_launchPoint.position, launchVelocity);
        }
    }

    private void RandomizeProjectileParams()
    {
        _currentMass = Random.Range(_massRange.x, _massRange.y);
        _currentRadius = Random.Range(_radiusRange.x, _radiusRange.y);
    }

    private void Fire()
    {
        if (_projectilePrefab == null || _launchPoint == null) return;

        Vector3 launchVelocity = _launchPoint.forward * _muzzleVelocity;

        GameObject projectile = Instantiate(_projectilePrefab, _launchPoint.position, _launchPoint.rotation);
        QuadraticDrag dragComponent = projectile.GetComponent<QuadraticDrag>();

        if (dragComponent != null)
        {
            dragComponent.SetPhysicalParams(_currentMass, _currentRadius, _dragCoefficient, _airDensity, _wind, launchVelocity);
        }

        RandomizeProjectileParams();
    }
}