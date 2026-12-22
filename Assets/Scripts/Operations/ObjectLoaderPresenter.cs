using RuntimeModelImport;
using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ObjectLoaderPresenter : MonoBehaviour
{
    [Header("Save")]
    [SerializeField] private InputActionReference _saveAction;
    [SerializeField] private Button _saveButton;

    [Header("Objects loaders")]
    [SerializeField] private ObjImportUi _objImport;


    [Header("Error message")]
    [SerializeField] private GameObject _errorMessage;
    [SerializeField] private TMP_Text _errorMessageText;
    [SerializeField] private float _errorMessageTime;
    private Coroutine _errorCoroutine;


    [Header("Loading message")]
    [SerializeField] private GameObject _loadingMessage;
    [SerializeField] private TMP_Text _loadingMessageText;
    private bool _isLoading = false;


    [Header("Success message")]
    [SerializeField] private GameObject _successMessage;
    [SerializeField] private TMP_Text _successMessageText;
    private Coroutine _successCoroutine;

    private void Start()
    {
        _objImport.Disable();
        _objImport.ObjFactory.Loaded += OnModelLoaded;
        _objImport.GltfFactory.Loaded += OnModelLoaded;
        ObjectLoader.ObjectDataLoaded += OnObjectLoad;
        ObjectLoader.Emptied += EnableImport;
        var _ = LoadScene();
    }

    private void OnEnable()
    {
        _saveAction.action.performed += OnSavePerformed;
        _saveButton.onClick.AddListener(OnSaveClick);

        LoadCommandsManager.Finished += EnableImport;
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
            await ObjectLoader.Load();
        }
        catch
        {
            if(LoadCommandsManager.Current != null)
                ShowError($"Не удалось найти модель объекта {LoadCommandsManager.Current.objectData.Name}.");
            else
                ShowError("Не удалось загрузить объект.");
        }
    }

    private void EnableImport()
    {
        _objImport.ObjFactory.Loaded -= OnModelLoaded;
        _objImport.GltfFactory.Loaded -= OnModelLoaded;
        ObjectLoader.ObjectDataLoaded -= OnObjectLoad;
        ObjectLoader.Emptied -= EnableImport;

        HideLoading();
        ShowSuccess("Загурзка завершена");

        _objImport.Enable();
    }

    private async Task SaveScene()
    {
        try
        {
            ShowLoading("Сохранение...");
            await ObjectLoader.Save(ObjectsHierarchy.GetAllActiveObjects());
            HideLoading();
            ShowSuccess("Сохранено");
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
        _errorMessage.SetActive(true);

        _errorCoroutine = StartCoroutine(HideError());
    }

    private IEnumerator HideError()
    {
        yield return new WaitForSeconds(_errorMessageTime);
        _errorMessage.SetActive(false);
        _errorCoroutine = null;
    }


    private void ShowSuccess(string message)
    {
        if (_successCoroutine != null)
        {
            StopCoroutine(_successCoroutine);
            _successCoroutine = null;
        }

        _successMessageText.text = message;
        _successMessage.SetActive(true);

        _successCoroutine = StartCoroutine(HideSuccess());
    }

    private IEnumerator HideSuccess()
    {
        yield return new WaitForSeconds(_errorMessageTime);
        _successMessage.SetActive(false);
        _successCoroutine = null;
    }

    private void ShowLoading(string message)
    {
        _isLoading = true;
        _saveButton.interactable = false;

        _loadingMessageText.text = message;
        _loadingMessage.SetActive(true);
    }

    private void HideLoading()
    {
        _loadingMessage.SetActive(false);
        _saveButton.interactable = true;
        _isLoading = false;
    }

    private void OnObjectLoad(ObjectsDatabase.ObjectData objectData)
    {
        var command = new LoadCommand(_objImport, objectData);
        LoadCommandsManager.AddCommand(command);
    }

    private void OnModelLoaded(GameObject model, string path)
    {
        Debug.Log("loaaaaad");
        if (model == null || LoadCommandsManager.Current == null)
        {
            LoadCommandsManager.IsBusy = false;
            return;
        }

        var asset = ImportedAssetBuilder.Wrap(
            model, 
            LoadCommandsManager.Current.objectData.Name, 
            LoadCommandsManager.Current.objectData.SurfaceLayersMask, 
            out string error, 
            path
        );

        if (asset == null)
        {
            LoadCommandsManager.IsBusy = false;
            return;
        }

        asset.transform.position = LoadCommandsManager.Current.objectData.GlobalPosition;
        asset.transform.eulerAngles = LoadCommandsManager.Current.objectData.GlobalRotation;
        asset.transform.localScale = Vector3.one * LoadCommandsManager.Current.objectData.Scale;

        var binding = asset.transform.GetChild(0);
        if (binding)
        {
            binding.localEulerAngles = LoadCommandsManager.Current.objectData.InnerRotation;

            var content = binding.GetChild(0);
            if (content)
            {
                content.transform.localPosition = LoadCommandsManager.Current.objectData.ModelPosition;
                asset.Collider.center = content.transform.localPosition;
            }
        }

        asset.Recover();

        LoadCommandsManager.IsBusy = false;
    }

    private void OnDisable()
    {
        _saveAction.action.performed -= OnSavePerformed;
        _saveButton.onClick.RemoveListener(OnSaveClick);

        LoadCommandsManager.Finished -= EnableImport;
    }
}
