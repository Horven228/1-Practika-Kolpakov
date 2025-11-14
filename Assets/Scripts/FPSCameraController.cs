using UnityEngine;

public class FPSCameraController : MonoBehaviour
{
    [SerializeField] private float _yawSensity = 180f;
    [SerializeField] private float _pitchSensity = 180f;
    [SerializeField] private float _maxPitchDrag = 89f;

    [SerializeField, Range(0, 1)] private float _rotationDamping; //Доля интерполяции для 60 фпс

    private float _yawDeg; // градус вокруг вертикальной оси
    private float _pitchDeg; //градус вокруг правой оси
    private Quaternion _targetRotation; // Целевая ориентация камеры

    private void Awake()
    {
        _yawDeg=transform.eulerAngles.y;
        _pitchDeg = transform.eulerAngles.x;

        // Цель из текущего поворота
        _targetRotation = transform.rotation;


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }



    private void Update()
    {
        float dx = Input.GetAxis("Mouse X"); // поворот камеры по горизонтальной  оси
        float dy = Input.GetAxis("Mouse Y");// вертикальной

        _yawDeg += dx * _yawSensity * Time.deltaTime;
        _pitchDeg -= dy * _pitchSensity * Time.deltaTime;

        _pitchDeg = Mathf.Clamp(_pitchDeg, min: -_maxPitchDrag, _maxPitchDrag);

        Quaternion yawRot = Quaternion.AngleAxis(_yawDeg, Vector3.up);

        Vector3 rifghtAxis = yawRot * Vector3.right;
        Quaternion pitchRot = Quaternion.AngleAxis(_pitchDeg, rifghtAxis);

        _targetRotation= pitchRot* yawRot;

        float t = 1 - Mathf.Pow(f:1 - Mathf.Clamp01(_rotationDamping), p:Time.deltaTime * 60f); // целевое количество кадров

        transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, t);
    }
}
