using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryRenderer : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 30;
    [SerializeField] private float _timeStep = 0.1f;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;             // кг
    [SerializeField] private float _radius = 0.1f;         // м
    [SerializeField] private float _dragCoefficient = 0.47f;// сфера
    [SerializeField] private float _airDensity = 1.225f;   // кг/м^3
    [SerializeField] private Vector3 _wind = Vector3.zero; // м/с

    [Header("SphereCast")]
    [SerializeField] private LayerMask _collisionMask = ~0;

    private LineRenderer _line;
    private float _area;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.startWidth = 0.1f;
        _line.material = new Material(Shader.Find("Sprites/Default"));
        UpdateArea();
    }

    public void DrawVacuum(Vector3 startPosition, Vector3 startVelocity)
    {
        if (_pointsCount < 2) _pointsCount = 2;

        _line.positionCount = _pointsCount;
        for (int i = 0; i < _pointsCount; i++)
        {
            float t = i * _timeStep;
            Vector3 p = startPosition + startVelocity * t + 0.5f * Physics.gravity * (t * t);
            _line.SetPosition(i, p);
        }
    }

    public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
    {
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        _line.positionCount = _pointsCount;
        _line.SetPosition(0, startPosition);

        for (int i = 1; i < _pointsCount; i++)
        {
            // Расчет физики
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel : Vector3.zero;
            Vector3 a = Physics.gravity + drag / _mass;

            v += a * _timeStep;
            Vector3 nextPosition = p + v * _timeStep;

            // SphereCast для обрезки траектории
            Vector3 direction = (nextPosition - p).normalized;
            float distance = Vector3.Distance(nextPosition, p);

            if (Physics.SphereCast(p, _radius, direction, out RaycastHit hit, distance, _collisionMask))
            {
                // Обрезаем траекторию в точке столкновения
                _line.positionCount = i + 1;
                _line.SetPosition(i, hit.point);
                break;
            }

            _line.SetPosition(i, nextPosition);
            p = nextPosition;
        }
    }

    public void UpdateProjectileParams(float mass, float radius)
    {
        _mass = Mathf.Max(0.001f, mass);
        _radius = Mathf.Max(0.001f, radius);
        UpdateArea();
    }

    private void UpdateArea()
    {
        _area = Mathf.PI * _radius * _radius;
    }
}