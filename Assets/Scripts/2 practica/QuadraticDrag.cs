using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class QuadraticDrag : MonoBehaviour
{
    [Header("Физика снаряда (начальные значения)")]
    [SerializeField] private float _mass = 1f;             // Масса снаряда (кг)
    [SerializeField] private float _radius = 0.1f;         // Радиус снаряда (м)
    [SerializeField] private float _dragCoefficient = 0.47f; // Коэффициент сопротивления (сфера)
    [SerializeField] private float _airDensity = 1.225f;   // Плотность воздуха (кг/м^3)
    [SerializeField] private Vector3 _wind = Vector3.zero; // Ветер (м/с)

    private float _area;
    private Rigidbody _rigidbody;
    private float _lifeTime = 5f; // Время жизни снаряда в секундах (5 секунд)

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        if (_rigidbody == null)
        {
            Debug.LogError("Rigidbody не найден на объекте!");
        }
        UpdateArea(); // Инициализация _area с начальными значениями
    }

    private void Update()
    {
        // Уменьшаем время жизни снаряда
        _lifeTime -= Time.deltaTime;
        // Уничтожаем снаряд, если время вышло и он не попал в мишень
        if (_lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Vector3 vRel = _rigidbody.linearVelocity - _wind;
        float speed = vRel.magnitude;
        if (speed < 1e-6f) return; // Проверка на малую скорость для избежания деления на ноль

        Vector3 drag = -0.5f * _airDensity * _dragCoefficient * _area * speed * vRel;
        _rigidbody.AddForce(drag, ForceMode.Force);
    }

    public void SetPhysicalParams(float mass, float radius, float dragCoefficient, float airDensity, Vector3 wind, Vector3 initialVelocity)
    {
        _mass = Mathf.Max(0.001f, mass);
        _radius = Mathf.Max(0.001f, radius);
        _dragCoefficient = Mathf.Max(0f, dragCoefficient);
        _airDensity = Mathf.Max(0f, airDensity);
        _wind = wind;
        _lifeTime = 5f; // Сбрасываем таймер при создании снаряда
        UpdateArea();

        _rigidbody.mass = _mass;
        _rigidbody.linearDamping = 0f; // Отключаем встроенное линейное сопротивление
        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = initialVelocity;

        // Синхронизация масштаба и коллайдера
        transform.localScale = Vector3.one * (2 * _radius);
        SphereCollider col = GetComponent<SphereCollider>();
        if (col) col.radius = _radius; // Динамический радиус коллайдера вместо фиксированного 0.5f
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            if (HitCounter.Instance != null)
            {
                HitCounter.Instance.RegisterHit();
            }
            else
            {
                Debug.LogWarning("HitCounter.Instance не найден!");
            }
            Destroy(collision.gameObject); // Уничтожаем мишень
            Destroy(gameObject); // Уничтожаем снаряд
        }
    }

    private void UpdateArea()
    {
        _area = Mathf.PI * _radius * _radius;
    }
}