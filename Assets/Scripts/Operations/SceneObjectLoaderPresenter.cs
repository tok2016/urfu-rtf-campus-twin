using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SceneObjectLoaderPresenter : MonoBehaviour
{
    [Header("Save")]
    [SerializeField] private InputActionReference _saveAction;
    [SerializeField] private Button _saveButton;


    [Header("Error message")]
    [SerializeField] private GameObject _errorMessage;
    [SerializeField] private TMP_Text _errorMessageText;
    [SerializeField] private float _errorMessageTime;


    [Header("Loading message")]
    [SerializeField] private GameObject _loadingMessage;
    [SerializeField] private TMP_Text _loadingMessageText;
    private bool _isLoading = false;

    private Coroutine _errorCoroutine;

    private void Start()
    {
        var _ = LoadScene();
    }

    private void OnEnable()
    {
        _saveAction.action.performed += OnSavePerformed;
        _saveButton.onClick.AddListener(OnSaveClick);
    }

    private void OnSaveClick()
    {
        if (!_isLoading)
        {
            var _ = SaveScene();
        }
        else
        {
            ShowError("Сохранение ещё не завершено.");
        }
    }

    private void OnSavePerformed(InputAction.CallbackContext context) => OnSaveClick();

    private async Task LoadScene()
    {
        try
        {
            ShowLoading("Загрузка сцены...");
            await SceneObjectsLoader.Load();
            HideLoading();
        }
        catch
        {
            HideLoading();
            ShowError("Не удалось загрузить сцену.");
        }
    }

    private async Task SaveScene()
    {
        try
        {
            ShowLoading("Сохранение...");
            await SceneObjectsLoader.Save(ObjectsHierarchy.GetAllActiveObjects());
            HideLoading();
        }
        catch
        {
            HideLoading();
            ShowError("Не удалось сохранить изменения.");
        }
    }

    private void ShowError(string message)
    {
        if (_errorCoroutine != null) 
        {
            StopCoroutine(_errorCoroutine);
            _errorCoroutine = null;
        }

        _errorMessageText.text = message;
        _errorMessage.gameObject.SetActive(true);

        _errorCoroutine = StartCoroutine(HideError());
    }

    private IEnumerator HideError()
    {
        yield return new WaitForSeconds(_errorMessageTime);
        _errorMessage.gameObject.SetActive(false);
        _errorCoroutine = null;
    }

    private void ShowLoading(string message)
    {
        _isLoading = true;
        _saveButton.interactable = false;

        _loadingMessageText.text = message;
        _loadingMessage.gameObject.SetActive(true);
    }

    private void HideLoading()
    {
        _loadingMessage.gameObject.SetActive(false);
        _saveButton.interactable = true;
        _isLoading = false;
    }

    private void OnDisable()
    {
        _saveAction.action.performed -= OnSavePerformed;
        _saveButton.onClick.RemoveListener(OnSaveClick);
    }
}
