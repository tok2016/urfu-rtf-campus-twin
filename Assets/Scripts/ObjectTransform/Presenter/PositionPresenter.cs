using TMPro;
using UnityEngine;

/// <summary>
/// Посредник между меню настройки положения объекта и компонентом трансформации объекта.
/// </summary>
public class PositionPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _xInput, _yInput, _zInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        _xInput.SetTextWithoutNotify(System.Math.Round(selectedObject.TransformOnScene.Position.x, Constants.Instance.InputNumberDigits).ToString());
        _yInput.SetTextWithoutNotify(System.Math.Round(selectedObject.TransformOnScene.Position.y, Constants.Instance.InputNumberDigits).ToString());
        _zInput.SetTextWithoutNotify(System.Math.Round(selectedObject.TransformOnScene.Position.z, Constants.Instance.InputNumberDigits).ToString());

        AttachInputHandlers(_xInput);
        AttachInputHandlers(_yInput);
        AttachInputHandlers(_zInput);

        selectedObject.TransformOnScene.Moving += OnPositionChanged;

        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        DetachInputHandlers(_xInput);
        DetachInputHandlers(_yInput);
        DetachInputHandlers(_zInput);

        if(_object)
            _object.TransformOnScene.Moving -= OnPositionChanged;

        base.Disable();
    }

    /// <summary>
    /// Перемещает объект при вводе значения одной из координат.
    /// </summary>
    /// <param name="value"></param>
    private void OnPositionInput(string value)
    {
        if (_object)
        {
            var newPosition = new Vector3(
                Constants.Instance.TryParseFloat(_xInput.text),
                Constants.Instance.TryParseFloat(_yInput.text),
                Constants.Instance.TryParseFloat(_zInput.text)
            );

            _object.TransformOnScene.MoveTo(newPosition);
        }

        _isFocused = true;
    }

    /// <summary>
    /// Останавливает трансформацию объекта при остановке ввода.
    /// </summary>
    /// <param name="value"></param>
    private void OnPositionInputEnd(string value)
    {
        if(_object)
            _object.TransformOnScene.Stop();

        _isFocused = false;
    }

    /// <summary>
    /// Обновляет значения полей ввода при изменении положения объекта.
    /// </summary>
    /// <param name="position">Новая позиция объекта.</param>
    private void OnPositionChanged(Vector3 position)
    {
        if (!_isFocused)
        {
            _xInput.SetTextWithoutNotify(System.Math.Round(position.x, Constants.Instance.InputNumberDigits).ToString());
            _yInput.SetTextWithoutNotify(System.Math.Round(position.y, Constants.Instance.InputNumberDigits).ToString());
            _zInput.SetTextWithoutNotify(System.Math.Round(position.z, Constants.Instance.InputNumberDigits).ToString());
        }
    }

    /// <summary>
    /// Назначает обработчики событий для переданного поля ввода.
    /// </summary>
    /// <param name="input">Поле ввода, которому нужно назначить обработчики событий.</param>
    private void AttachInputHandlers(TMP_InputField input)
    {
        input.onValueChanged.AddListener(OnPositionInput);
        input.onEndEdit.AddListener(OnPositionInputEnd);
    }

    /// <summary>
    /// Убирает обработчики событий с переданного поля ввода.
    /// </summary>
    /// <param name="input">Поле ввода, с которого нужно убрать обработчики событий.</param>
    private void DetachInputHandlers(TMP_InputField input)
    {
        input.onValueChanged.RemoveListener(OnPositionInput);
        input.onEndEdit.RemoveListener(OnPositionInputEnd);
    }
}
