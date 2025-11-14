using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Префаб мишени")]
    [SerializeField] private GameObject _targetPrefab;
    [SerializeField] private float _spawnInterval = 5f;
    [SerializeField] private Vector3 _spawnMin = new Vector3(-20, 5, 20);
    [SerializeField] private Vector3 _spawnMax = new Vector3(20, 10, 50);
    [SerializeField] private float _minSpeed = 5f;
    [SerializeField] private float _maxSpeed = 10f;
    [SerializeField] private float _minMass = 1f;
    [SerializeField] private float _maxMass = 5f;
    [SerializeField] private float _minRadius = 0.5f;
    [SerializeField] private float _maxRadius = 1f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnTarget), 0f, _spawnInterval);
    }

    private void SpawnTarget()
    {
        Vector3 pos = new Vector3(
            Random.Range(_spawnMin.x, _spawnMax.x),
            Random.Range(_spawnMin.y, _spawnMax.y),
            Random.Range(_spawnMin.z, _spawnMax.z)
        );

        GameObject target = Instantiate(_targetPrefab, pos, Quaternion.identity);

        float m = Random.Range(_minMass, _maxMass);
        float r = Random.Range(_minRadius, _maxRadius);

        target.transform.localScale = Vector3.one * (2 * r);
        SphereCollider col = target.GetComponent<SphereCollider>();
        if (col) col.radius = r;

        Rigidbody rb = target.GetComponent<Rigidbody>();
        rb.mass = m;
        rb.useGravity = false;

        Vector3 dir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        rb.linearVelocity = dir * Random.Range(_minSpeed, _maxSpeed);
    }
}