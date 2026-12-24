using RuntimeModelImport;
using System.Threading.Tasks;
using UnityEngine;

public class ObjectLoaderPresenter : MonoBehaviour
{
    [SerializeField] private ObjImportUi _objImport;
    [SerializeField] private ObjectsFetchMessage _objectsFetchMessage;

    [SerializeField] private bool _editor;

    private void Awake()
    {
        ObjectLoader.Editor = _editor;
    }

    private void Start()
    {
        _objImport.Disable();
        _objImport.ObjFactory.Loaded += OnModelLoaded;
        _objImport.GltfFactory.Loaded += OnModelLoaded;
        ObjectLoader.ImportedObjectDataLoaded += OnObjectLoad;
        ObjectLoader.Emptied += EnableImport;
        var _ = LoadScene();
    }

    private void OnEnable()
    {
        LoadCommandsManager.Finished += EnableImport;
    }

    private async Task LoadScene()
    {
        try
        {
            _objectsFetchMessage.ShowLoading("Загрузка сцены...");
            await ObjectLoader.Load();
        }
        catch
        {
            if(LoadCommandsManager.Current != null)
                _objectsFetchMessage.ShowError($"Не удалось найти модель объекта {LoadCommandsManager.Current.objectData.Name}.");
            else
                _objectsFetchMessage.ShowError("Не удалось загрузить объект.");
        }
    }

    private void EnableImport()
    {
        _objImport.ObjFactory.Loaded -= OnModelLoaded;
        _objImport.GltfFactory.Loaded -= OnModelLoaded;
        ObjectLoader.ImportedObjectDataLoaded -= OnObjectLoad;
        ObjectLoader.Emptied -= EnableImport;

        _objectsFetchMessage.HideLoading();
        _objectsFetchMessage.ShowSuccess("Загурзка завершена");

        _objImport.Enable();
    }

    private void OnObjectLoad(ObjectsDatabase.ObjectData objectData)
    {
        var command = new LoadCommand(_objImport, objectData);
        LoadCommandsManager.AddCommand(command);
    }

    private void OnModelLoaded(GameObject model, string path)
    {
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
        LoadCommandsManager.Finished -= EnableImport;
    }
}
