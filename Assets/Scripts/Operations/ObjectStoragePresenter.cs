using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ObjectStoragePresenter : MonoBehaviour
{
    [SerializeField] private InputActionReference _saveAction;
    [SerializeField] private Button _saveButton;
    [SerializeField] private ObjectsFetchMessage _objectsFetchMessage;

    private void OnEnable()
    {
        _saveAction.action.performed += OnSavePerformed;
        _saveButton.onClick.AddListener(OnSaveClick);

        _objectsFetchMessage.LoadingStarted += OnLoadingStarted;
        _objectsFetchMessage.Loaded += OnLoaded;
    }

    private void OnSaveClick()
    {
        if (!_objectsFetchMessage.IsLoading)
        {
            var _ = SaveScene();
        }
        else
        {
            _objectsFetchMessage.ShowError("Сохранение ещё не завершено.");
        }
    }

    private void OnSavePerformed(InputAction.CallbackContext context) => OnSaveClick();

    public async Task SaveScene()
    {
        try
        {
            _objectsFetchMessage.ShowLoading("Сохранение...");
            await ObjectLoader.Save(ObjectsHierarchy.GetAllActiveObjects());
            _objectsFetchMessage.HideLoading();
            _objectsFetchMessage.ShowSuccess("Сохранено");
        }
        catch
        {
            _objectsFetchMessage.HideLoading();
            _objectsFetchMessage.ShowError("Не удалось сохранить изменения.");
        }
    }

    private void OnLoadingStarted()
    {
        _saveButton.interactable = false;
    }

    private void OnLoaded()
    {
        _saveButton.interactable = true;
    }

    private void OnDisable()
    {
        _saveAction.action.performed -= OnSavePerformed;
        _saveButton.onClick.RemoveListener(OnSaveClick);

        _objectsFetchMessage.LoadingStarted -= OnLoadingStarted;
        _objectsFetchMessage.Loaded -= OnLoaded;
    }
}
