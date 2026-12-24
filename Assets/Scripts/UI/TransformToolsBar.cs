using UnityEngine;

/// <summary>
/// Пользовательский интерфейс для управления гизмо трансформации.
/// </summary>
public class TransformToolsBar : MonoBehaviour
{
    [SerializeField] private RuntimeTransformController _transformController;

    [Header("Transform type inputs")]
    [SerializeField] private MultimodalInputAction _positionInput;
    [SerializeField] private MultimodalInputAction _rotationInput, _scaleInput;

    private void OnEnable()
    {
        _positionInput.AddListener(_transformController.SetPositionType);
        _rotationInput.AddListener(_transformController.SetRotationType);
        _scaleInput.AddListener(_transformController.SetScaleType);
    }

    private void OnDisable()
    {
        _positionInput.RemoveListener(_transformController.SetPositionType);
        _rotationInput.RemoveListener(_transformController.SetRotationType);
        _scaleInput.RemoveListener(_transformController.SetScaleType);
    }
}
