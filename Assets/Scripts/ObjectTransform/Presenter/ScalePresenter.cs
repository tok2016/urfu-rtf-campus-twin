using TMPro;
using UnityEngine;

/// <summary>
/// Посредник между меню настройки масштаба объекта и компонентом трансформации объекта.
/// </summary>
public class ScalePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _scaleInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        _scaleInput.SetTextWithoutNotify(System.Math.Round(selectedObject.TransformOnScene.Scale, Constants.Instance.InputNumberDigits).ToString());

        _scaleInput.onValueChanged.AddListener(OnScaleInput);
        _scaleInput.onEndEdit.AddListener(OnScaleInputEnd);

        selectedObject.TransformOnScene.Scaling += OnScaleChanged;
        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _scaleInput.onValueChanged.RemoveListener(OnScaleInput);
        _scaleInput.onEndEdit.RemoveListener(OnScaleInputEnd);

        if (_object != null)
            _object.TransformOnScene.Scaling -= OnScaleChanged;

        base.Disable();
    }

    /// <summary>
    /// Масштабирует объект при вводе его значения.
    /// </summary>
    /// <param name="value">Новое значение масштаба объекта.</param>
    private void OnScaleInput(string value)
    {
        if (_object)
            _object.TransformOnScene.ScaleTo(Constants.Instance.TryParseFloat(value));

        _isFocused = true;
    }

    /// <summary>
    /// Останавливает трансформацию объекта при остановке ввода.
    /// </summary>
    /// <param name="value"></param>
    private void OnScaleInputEnd(string value)
    {
        if(_object)
            _object.TransformOnScene.Stop();

        _isFocused = false;
    }

    /// <summary>
    /// Обновляет значение поля ввода при изменении масштаба объекта. 
    /// </summary>
    /// <param name="scale"></param>
    private void OnScaleChanged(float scale)
    {
        if(!_isFocused)
            _scaleInput.SetTextWithoutNotify(System.Math.Round(scale, Constants.Instance.InputNumberDigits).ToString());
    }
}
