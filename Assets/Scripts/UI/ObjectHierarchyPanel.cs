using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectHierarchyPanel : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private Image _warningIcon;
    private Color _selectedColor, _originalColor;

    private SceneObject _sceneObject;

    private void Awake()
    {
        _selectedColor = _button.colors.selectedColor;
        _originalColor = _button.colors.normalColor;
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnPanelClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnPanelClick);
    }

    public void AssignObject(SceneObject sceneObject)
    {
        _sceneObject = sceneObject;
        UpdatePanel();
    }

    public void UpdatePanel()
    {
        if (_sceneObject)
        {
            _title.text = _sceneObject.Name;

            var warningColor = _warningIcon.color;
            warningColor.a = _sceneObject.IsStable ? 0 : 1;
            _warningIcon.color = warningColor;
        }
    }

    public void Select()
    {
        var colors = _button.colors;
        colors.normalColor = _selectedColor;
        _button.colors = colors;
    }

    public void Deselect()
    {
        var colors = _button.colors;
        colors.normalColor = _originalColor;
        _button.colors = colors;
    }

    private void OnPanelClick()
    {
        if (_sceneObject)
            ObjectsHierarchy.SelectObject(_sceneObject);
    }
}
