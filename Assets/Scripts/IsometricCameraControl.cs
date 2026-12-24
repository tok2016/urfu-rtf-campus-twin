using UnityEngine;
using UnityEngine.InputSystem;

public class IsometricCameraControl : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private InputActionReference _rotateStartAction;
    [SerializeField] private InputActionReference _rotateAction;
    [SerializeField] private InputActionReference _moveAction;


    [Header("Speed and precision")]
    [SerializeField] private float _rotationSpeed = 3f;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _minPitch = 10f;
    [SerializeField] private float _maxPitch = 80f;

    private float _pitch;

    private void Awake()
    {
        // Текущий наклон: положительное значение — взгляд вниз.
        _pitch = Mathf.Asin(-transform.forward.y) * Mathf.Rad2Deg;
    }

    private void Update()
    {
        if (_rotateStartAction.action.IsPressed())
        {
            var mousePosition = _rotateAction.action.ReadValue<Vector2>();

            transform.Rotate(
                Vector3.up,
                mousePosition.x * _rotationSpeed,
                Space.World);

            float newPitch = Mathf.Clamp(
                _pitch - mousePosition.y * _rotationSpeed,
                _minPitch,
                _maxPitch);

            transform.Rotate(
                Vector3.right,
                newPitch - _pitch,
                Space.Self);

            _pitch = newPitch;
        }

        var direction = _moveAction.action.ReadValue<Vector2>();

        // Направления зависят от поворота камеры,
        // но перемещение остаётся в мировой плоскости XZ.
        Vector3 right = Vector3.ProjectOnPlane(
            transform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward, Vector3.up).normalized;

        Vector3 movement = right * direction.x + forward * direction.y;
        transform.position += movement.normalized * _moveSpeed * Time.deltaTime;
    }
}