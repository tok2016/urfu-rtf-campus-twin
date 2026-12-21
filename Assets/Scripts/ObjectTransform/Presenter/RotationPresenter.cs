using TMPro;
using UnityEngine;

/// <summary>
/// Посредник между меню настройки вращения объекта и компонентом его трансформации с привязкой.
/// Не включается, если у компонента транформации нет привязки.
/// </summary>
public class RotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _rotationInput;

    private float _prevAngle = 0;
    private bool _isFocused = false;
    private BindableTransform _bindTransform;

    protected override void Enable(SceneObject selectedObject)
    {
        if (selectedObject.TransformOnScene is BindableTransform bindTransform)
            _bindTransform = bindTransform;
        else
        {
            Disable();
            return;
        }

        _rotationInput.SetTextWithoutNotify(GetLocalYAngle(bindTransform.Rotation).ToString());

        _rotationInput.onValueChanged.AddListener(OnRotationInput);
        _rotationInput.onEndEdit.AddListener(OnRotationInputEnd);

        bindTransform.Rotating += OnRotationChanged;
        _prevAngle = 0;

        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _rotationInput.onValueChanged.RemoveListener(OnRotationInput);
        _rotationInput.onEndEdit.RemoveListener(OnRotationInputEnd);

        if (_bindTransform != null)
            _bindTransform.Rotating -= OnRotationChanged;

        _bindTransform = null;
        base.Disable();
    }

    /// <summary>
    /// Вращает объект вокруг локальной оси Y при вводе её значения.
    /// </summary>
    /// <param name="value"></param>
    private void OnRotationInput(string value)
    {
        if (_bindTransform == null) return;

        var yAngle = Constants.Instance.TryParseFloat(_rotationInput.text);
        _bindTransform.RotateLocaly(new Vector3(0, yAngle - _prevAngle, 0));

        _prevAngle = yAngle;
        _isFocused = true;
    }

    /// <summary>
    /// Останавливает трансформацию объекта при остановке ввода.
    /// </summary>
    /// <param name="value"></param>
    private void OnRotationInputEnd(string value)
    {
        _bindTransform?.Stop();
        _isFocused = false;
    }

    /// <summary>
    /// Обновляет значения полей ввода при обновлении вращения объекта.
    /// </summary>
    /// <param name="rotation">Новое вращение объекта.</param>
    private void OnRotationChanged(Quaternion rotation)
    {
        if(!_isFocused)
            _rotationInput.SetTextWithoutNotify(GetLocalYAngle(rotation).ToString());
    }

    /// <summary>
    /// Переводит значение угла глобальной оси Y в значение локальной оси Y объекта.
    /// </summary>
    /// <param name="rotation">Глобальное вращение объекта.</param>
    /// <returns>Угол вращение вокруг локальной оси Y.</returns>
    public float GetLocalYAngle(Quaternion rotation)
    {
        var relative = Quaternion.Inverse(Quaternion.identity) * rotation;
        var angle = 2 * Mathf.Atan2(relative.y, relative.w) * Mathf.Rad2Deg;
        return (float)System.Math.Round(angle, Constants.Instance.InputNumberDigits);
    }
}
