using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace RuntimeModelImport
{
    /// <summary>
    /// Точка входа фичи. Фича активна только в тех сценах, где есть этот компонент:
    /// добавьте его на любой GameObject (остальные компоненты создадутся сами).
    /// Импорт запускается кнопкой в панели библиотеки: выбор OBJ/GLB/glTF, сохранение в папку
    /// пользовательских данных, сборка объекта и открытие настроек.
    /// </summary>
    public class ObjImportUi : MonoBehaviour
    {
        private const string FileFilter = "3D models (*.glb, *.gltf, *.obj)|*.glb;*.gltf;*.obj";
        private const long MaxAssetSizeBytes = 100L * 1024L * 1024L;

        [Header("Спавн модели")]
        [Tooltip("Расстояние вперёд от камеры, метры")]
        [SerializeField] private float spawnDistance = 3f;

        [Tooltip("Насколько уровень \"пола\" ниже камеры, метры (низ модели ставится на этот уровень)")]
        [SerializeField] private float floorOffsetBelowCamera = 1.5f;

        [Header("Ориентация OBJ")]
        [Tooltip("Включите, если модель лежит на боку: часть экспортов (например, 3ds Max) пишет Z-up вместо стандартного Y-up")]
        [SerializeField] private bool objIsZUp;

        [Header("Привязка к поверхности")]
        [Tooltip("Слои поверхностей по умолчанию, если в настройках не выбран ни один тип")]
        [SerializeField] private LayerMask surfaceLayers = 1 << 15;

        public ObjModelFactory ObjFactory { get; private set; }
        public GltfModelFactory GltfFactory { get; private set;  }
        private ImportUiView _view;

        private GameObject _lastImported;
        private GameObject _previewAsset;
        private AssetSettings _settings;
        private string _pendingSavedPath;
        private string _loadingLabel;
        private bool _isSettingsOpen;
        private bool _isEditingAsset;
        private string _editingAssetDirectory;
        private string _editingFileName;

        private readonly List<SavedAsset> _library = new List<SavedAsset>();
        private PendingLibraryLoad _libraryPlacement;
        private readonly Dictionary<GameObject, string> _placedAssetDirectories = new Dictionary<GameObject, string>();

        private sealed class PendingLibraryLoad
        {
            public string Directory;
            public AssetSettings Settings;
        }

        private void Awake()
        {
            ObjFactory = GetComponent<ObjModelFactory>();
            if (ObjFactory == null)
                ObjFactory = gameObject.AddComponent<ObjModelFactory>();

            GltfFactory = GetComponent<GltfModelFactory>();
            if (GltfFactory == null)
                GltfFactory = gameObject.AddComponent<GltfModelFactory>();
        }

        private void Start()
        {
            
        }

        private void Update()
        {
            UpdateBusyState();
        }

        private void OnDestroy()
        {
            if (ObjFactory != null)
            {
                ObjFactory.Loaded -= OnLoaded;
                ObjFactory.Failed -= OnFailed;
            }
            if (GltfFactory != null)
            {
                GltfFactory.Loaded -= OnLoaded;
                GltfFactory.Failed -= OnFailed;
            }

            if (_view != null)
                Destroy(_view.gameObject);

            DeletePendingStorage();
        }

        public void Enable()
        {
            ObjFactory.Loaded += OnLoaded;
            ObjFactory.Failed += OnFailed;
            GltfFactory.Loaded += OnLoaded;
            GltfFactory.Failed += OnFailed;

            if(ObjectLoader.Editor)
                CreateView();

            RefreshLibrary();
            UpdateBusyState();

            gameObject.SetActive(true);
        }

        public void Disable()
        {
            if (ObjFactory != null)
            {
                ObjFactory.Loaded -= OnLoaded;
                ObjFactory.Failed -= OnFailed;
            }
            if (GltfFactory != null)
            {
                GltfFactory.Loaded -= OnLoaded;
                GltfFactory.Failed -= OnFailed;
            }

            if (_view)
                _view.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }

        private bool IsBusy => ObjFactory.IsBusy || GltfFactory.IsBusy;

        private void CreateView()
        {
            Canvas canvas = FindCanvas();
            if (canvas == null)
                canvas = CreateFallbackCanvas();

            var uiObject = new GameObject("ImportUI", typeof(RectTransform)) { layer = 5 };
            _view = uiObject.AddComponent<ImportUiView>();
            _view.Build(canvas);
            _view.OnImportRequested = PickAndImport;
            _view.OnPlaceRequested = StartLibraryPlacement;
            _view.OnEditRequested = StartEditingAsset;
            _view.OnDeleteRequested = RequestDelete;
            _view.OnDeleteConfirmed = DeleteSavedAsset;
            _view.OnSaveRequested = SaveCurrentAsset;
            _view.OnCancelRequested = CancelCurrentImport;
            _view.OnSettingsChanged = ApplySettingsToPreview;
        }

        private static Canvas FindCanvas()
        {
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (Canvas canvas in canvases)
            {
                if (canvas.isRootCanvas)
                    return canvas;
            }

            return null;
        }

        private static Canvas CreateFallbackCanvas()
        {
            var canvasObject = new GameObject("ImportUICanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(800f, 600f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            if (FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            return canvas;
        }

        private void UpdateBusyState()
        {
            _view?.SetBusy(IsBusy || _libraryPlacement != null);
        }

        private void ShowError(string message)
        {
            Debug.LogError($"[{nameof(ObjImportUi)}] {message}");
            _view?.ShowToast(message, ImportToastType.Error);
        }

        private void ShowWarning(string message)
        {
            _view?.ShowToast(message, ImportToastType.Warning);
        }

        private void PickAndImport()
        {
            if (IsBusy)
                return;

            if (_isSettingsOpen)
            {
                ShowWarning("Сначала сохраните или отмените настройку текущего ассета");
                return;
            }

            string path = Win32OpenFileDialog.Open("Выбор 3D-модели", FileFilter);
            if (string.IsNullOrEmpty(path))
                return;

            string fileName = Path.GetFileName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path).ToLowerInvariant();

            if (extension != ".obj" && extension != ".glb" && extension != ".gltf")
            {
                ShowError($"Не удалось импортировать «{fileName}»: неподдерживаемый формат «{extension}». Допустимы .glb, .gltf, .obj");
                return;
            }

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(path);
            }
            catch (Exception exception)
            {
                ShowError($"Не удалось прочитать файл «{fileName}»: {exception.Message}");
                return;
            }

            if (!fileInfo.Exists || fileInfo.Length == 0)
            {
                ShowError($"Файл «{fileName}» пустой или недоступен");
                return;
            }

            if (fileInfo.Length > MaxAssetSizeBytes)
            {
                ShowError($"Файл «{fileName}» больше 100 МБ ({FormatMegabytes(fileInfo.Length)})");
                return;
            }

            string savedPath;
            try
            {
                savedPath = ModelStorage.Save(path);
            }
            catch (Exception exception)
            {
                ShowError($"Не удалось сохранить модель «{fileName}»: {exception.Message}");
                return;
            }

            string assetDirectory = Path.GetDirectoryName(savedPath);
            long totalSize = GetDirectorySize(assetDirectory);
            if (totalSize > MaxAssetSizeBytes)
            {
                ModelStorage.DeleteSaved(savedPath);
                ShowError($"Модель «{fileName}» с зависимостями больше 100 МБ ({FormatMegabytes(totalSize)})");
                return;
            }

            _pendingSavedPath = savedPath;
            _loadingLabel = fileName;
            _view?.SetBusy(true);

            if (extension == ".obj")
            {
                ObjFactory.ZUp = objIsZUp;
                ObjFactory.Import(savedPath, name, null);
            }
            else
            {
                GltfFactory.Import(savedPath, name, null);
            }
        }

        private void OnLoaded(GameObject model, string path)
        {
            if (_libraryPlacement != null)
            {
                PendingLibraryLoad placement = _libraryPlacement;
                _libraryPlacement = null;
                SpawnLibraryAsset(model, placement, path);
                return;
            }

            if (model == null)
            {
                DeletePendingStorage();
                OnFailed("загрузчик вернул пустой объект");
                return;
            }

            if (_settings == null)
                _settings = new AssetSettings { name = model.name, scale = 1f, surfaceFloor = true };
            else if (!_isEditingAsset)
                _settings = new AssetSettings { name = model.name, scale = 1f, surfaceFloor = true };

            LayerMask initialLayers = _settings.GetSurfaceLayers();
            if (initialLayers.value == 0)
                initialLayers = surfaceLayers;

            var sceneObject = ImportedAssetBuilder.Wrap(model, _settings.name, initialLayers, out string error, path);
            if (sceneObject == null)
            {
                Destroy(model);
                DeletePendingStorage();
                OnFailed($"не удалось собрать объект: {error}");
                return;
            }

            var asset = sceneObject.gameObject;

            _previewAsset = asset;
            ImportedAssetBuilder.ApplySettings(asset, _settings);
            ModelSpawn.PlaceOnSurfaceOrInFront(asset, spawnDistance, floorOffsetBelowCamera, initialLayers);
            RefreshStability(asset);

            _isSettingsOpen = true;
            _loadingLabel = null;
            string fileName;
            string panelTitle;
            string saveLabel;
            if (_isEditingAsset)
            {
                fileName = _editingFileName;
                panelTitle = "Редактирование ассета";
                saveLabel = "Сохранить изменения";
            }
            else
            {
                fileName = string.IsNullOrEmpty(_pendingSavedPath) ? asset.name : Path.GetFileName(_pendingSavedPath);
                panelTitle = "Настройка ассета";
                saveLabel = "Сохранить";
            }

            _view?.ShowSettings(fileName, _settings, panelTitle, saveLabel);

            int vertices = ModelSpawn.CountVertices(asset);

            if (vertices == 0)
            {
                ShowWarning("В модели не найдено вершин — файл пустой или не разобрался");
                Debug.LogWarning($"[{nameof(ObjImportUi)}] {asset.name}: вершин 0 — файл пустой или не разобрался");
            }
        }

        private void OnFailed(string error)
        {
            _libraryPlacement = null;
            bool wasEditing = _isEditingAsset;
            _isEditingAsset = false;
            _editingAssetDirectory = null;
            _editingFileName = null;
            if (wasEditing)
                _settings = null;

            string target = _loadingLabel;
            _loadingLabel = null;
            string message = string.IsNullOrEmpty(target) ? error : $"Не удалось загрузить «{target}»: {error}";
            ShowError(message);

            if (!_isSettingsOpen)
                DeletePendingStorage();
        }

        private void RefreshLibrary()
        {
            _library.Clear();
            _library.AddRange(AssetStorage.LoadLibrary());
            _view?.RefreshLibrary(_library);
        }

        private void StartEditingAsset(SavedAsset saved)
        {
            if (saved == null || saved.Settings == null)
                return;

            if (IsBusy || _libraryPlacement != null)
            {
                ShowWarning("Дождитесь завершения текущей загрузки");
                return;
            }

            if (_isSettingsOpen)
            {
                ShowWarning("Сначала сохраните или отмените настройку текущего ассета");
                return;
            }

            string label = GetAssetLabel(saved);
            if (string.IsNullOrEmpty(saved.ModelPath) || !File.Exists(saved.ModelPath))
            {
                ShowError($"Не удалось открыть «{label}»: файл модели не найден");
                return;
            }

            string extension = Path.GetExtension(saved.ModelPath).ToLowerInvariant();
            if (extension != ".glb" && extension != ".gltf" && extension != ".obj")
            {
                ShowError($"Не удалось открыть «{label}»: неизвестный формат модели ({extension})");
                return;
            }

            _isEditingAsset = true;
            _editingAssetDirectory = saved.Directory;
            _editingFileName = Path.GetFileName(saved.ModelPath);
            _settings = CloneSettings(saved.Settings);
            if (string.IsNullOrWhiteSpace(_settings.name))
                _settings.name = Path.GetFileNameWithoutExtension(saved.ModelPath);
            _loadingLabel = label;
            _view?.SetBusy(true);

            if (extension == ".obj")
            {
                ObjFactory.ZUp = objIsZUp;
                ObjFactory.Import(saved.ModelPath, _settings.name, null);
            }
            else
            {
                GltfFactory.Import(saved.ModelPath, _settings.name, null);
            }
        }

        private void StartLibraryPlacement(SavedAsset saved)
        {
            if (saved == null || saved.Settings == null)
                return;

            if (IsBusy || _libraryPlacement != null)
            {
                ShowWarning("Дождитесь завершения текущей загрузки");
                return;
            }

            if (_isSettingsOpen)
            {
                ShowWarning("Сначала сохраните или отмените настройку текущего ассета");
                return;
            }

            string extension = Path.GetExtension(saved.ModelPath).ToLowerInvariant();
            if (extension != ".glb" && extension != ".gltf" && extension != ".obj")
            {
                ShowError($"Не удалось разместить «{GetAssetLabel(saved)}»: неизвестный формат модели ({extension})");
                return;
            }

            _libraryPlacement = new PendingLibraryLoad
            {
                Directory = saved.Directory,
                Settings = saved.Settings
            };
            _loadingLabel = GetAssetLabel(saved);
            _view?.SetBusy(true);

            if (extension == ".obj")
            {
                ObjFactory.ZUp = objIsZUp;
                ObjFactory.Import(saved.ModelPath, saved.Settings.name, null);
            }
            else
            {
                GltfFactory.Import(saved.ModelPath, saved.Settings.name, null);
            }
        }

        private void SpawnLibraryAsset(GameObject model, PendingLibraryLoad placement, string modelPath)
        {
            if (model == null)
            {
                OnFailed("загрузчик вернул пустой объект");
                return;
            }

            AssetSettings settings = placement.Settings;
            LayerMask layers = settings.GetSurfaceLayers();
            if (layers.value == 0)
                layers = surfaceLayers;

            var sceneObject = ImportedAssetBuilder.Wrap(model, settings.name, layers, out string error, modelPath);
            if (sceneObject == null)
            {
                Destroy(model);
                OnFailed($"не удалось собрать объект: {error}");
                return;
            }

            var asset = sceneObject.gameObject;

            ImportedAssetBuilder.ApplySettings(asset, settings);
            ModelSpawn.PlaceOnSurfaceOrInFront(asset, spawnDistance, floorOffsetBelowCamera, layers);
            RefreshStability(asset);

            _lastImported = asset;
            _placedAssetDirectories[asset] = placement.Directory;
            _loadingLabel = null;
        }

        private void RequestDelete(SavedAsset saved)
        {
            if (saved == null)
                return;

            if (IsBusy || _libraryPlacement != null)
            {
                ShowWarning("Дождитесь завершения текущей загрузки");
                return;
            }

            if (_isSettingsOpen)
            {
                ShowWarning("Сначала сохраните или отмените настройку текущего ассета");
                return;
            }

            int placed = CountPlacedInstances(saved.Directory);
            _view?.ShowDeleteConfirmation(saved, placed);
        }

        private int CountPlacedInstances(string directory)
        {
            int count = 0;
            foreach (KeyValuePair<GameObject, string> pair in _placedAssetDirectories)
            {
                if (pair.Key != null && string.Equals(pair.Value, directory, StringComparison.OrdinalIgnoreCase))
                    count++;
            }

            return count;
        }

        private void DeleteSavedAsset(SavedAsset saved)
        {
            if (saved == null)
                return;

            if (IsBusy || _libraryPlacement != null)
            {
                ShowWarning("Дождитесь завершения текущей загрузки");
                return;
            }

            string label = GetAssetLabel(saved);

            ModelStorage.DeleteSaved(saved.ModelPath);
            if (Directory.Exists(saved.Directory))
            {
                ShowError($"Не удалось удалить папку ассета «{label}»");
                RefreshLibrary();
                return;
            }

            var keysToRemove = new List<GameObject>();
            foreach (KeyValuePair<GameObject, string> pair in _placedAssetDirectories)
            {
                if (!string.Equals(pair.Value, saved.Directory, StringComparison.OrdinalIgnoreCase))
                    continue;

                keysToRemove.Add(pair.Key);
                if (pair.Key != null)
                {
                    if (pair.Key == _lastImported)
                        _lastImported = null;
                    Destroy(pair.Key);
                }
            }

            foreach (GameObject key in keysToRemove)
                _placedAssetDirectories.Remove(key);

            RefreshLibrary();
        }

        private static void RefreshStability(GameObject asset)
        {
            if (asset == null || !asset.TryGetComponent(out SceneObject sceneObject))
                return;

            if (sceneObject.TransformOnScene != null)
                sceneObject.TransformOnScene.SetTransformValue(new TransformValue(asset.transform));
            else
                sceneObject.CheckStability();
        }

        private static string GetAssetLabel(SavedAsset saved)
        {
            if (saved == null)
                return string.Empty;

            if (saved.Settings != null && !string.IsNullOrWhiteSpace(saved.Settings.name))
                return saved.Settings.name;

            return Path.GetFileName(saved.Directory);
        }

        private static string FormatMegabytes(long bytes) =>
            (bytes / (1024f * 1024f)).ToString("0.##", CultureInfo.InvariantCulture) + " МБ";

        private static long GetDirectorySize(string directory)
        {
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                return 0;

            long total = 0;
            foreach (string file in Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
            {
                try
                {
                    total += new FileInfo(file).Length;
                }
                catch
                {
                }
            }

            return total;
        }

        private void ApplySettingsToPreview()
        {
            if (_previewAsset == null || _settings == null)
                return;

            ImportedAssetBuilder.ApplySettings(_previewAsset, _settings);
        }

        private void SaveCurrentAsset()
        {
            if (_settings == null || _previewAsset == null)
                return;

            if (string.IsNullOrWhiteSpace(_settings.name))
            {
                ShowError("Имя ассета не может быть пустым");
                return;
            }

            bool wasEditing = _isEditingAsset;
            string directory = wasEditing
                ? _editingAssetDirectory
                : (string.IsNullOrEmpty(_pendingSavedPath) ? null : Path.GetDirectoryName(_pendingSavedPath));
            if (string.IsNullOrEmpty(directory))
            {
                ShowError("Не найдена папка сохранения модели");
                return;
            }

            try
            {
                ImportedAssetBuilder.ApplySettings(_previewAsset, _settings);
                if (wasEditing)
                {
                    if (!string.IsNullOrEmpty(_editingFileName))
                        _settings.modelFile = _editingFileName;
                }
                else
                {
                    _settings.modelFile = Path.GetFileName(_pendingSavedPath);
                }

                AssetStorage.SaveSettings(directory, _settings);
            }
            catch (Exception exception)
            {
                ShowError($"Ошибка сохранения настроек: {exception.Message}");
                return;
            }

            string assetName = _settings.name;

            if (wasEditing)
            {
                GameObject preview = _previewAsset;
                _previewAsset = null;
                if (preview != null)
                    Destroy(preview);

                int updated = UpdatePlacedInstances(directory, _settings);
                int failed = CountPlacedInstances(directory) - updated;

                _isEditingAsset = false;
                _editingAssetDirectory = null;
                _editingFileName = null;
                _settings = null;
                _isSettingsOpen = false;
                _view?.HideSettings();
                RefreshLibrary();

                if (failed > 0)
                    ShowWarning($"Не удалось обновить часть размещённых экземпляров ассета «{assetName}»");

                return;
            }

            _lastImported = _previewAsset;
            _placedAssetDirectories[_previewAsset] = directory;
            _previewAsset = null;
            _pendingSavedPath = null;
            _settings = null;
            _isSettingsOpen = false;
            _view?.HideSettings();
            RefreshLibrary();
        }

        private int UpdatePlacedInstances(string directory, AssetSettings settings)
        {
            int updated = 0;
            foreach (KeyValuePair<GameObject, string> pair in _placedAssetDirectories)
            {
                if (pair.Key == null || pair.Key == _previewAsset)
                    continue;
                if (!string.Equals(pair.Value, directory, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!ImportedAssetBuilder.ApplySettings(pair.Key, settings))
                    continue;

                updated++;
            }

            return updated;
        }

        private static AssetSettings CloneSettings(AssetSettings source)
        {
            return JsonUtility.FromJson<AssetSettings>(JsonUtility.ToJson(source));
        }

        private void CancelCurrentImport()
        {
            if (_previewAsset != null)
            {
                Destroy(_previewAsset);
                _previewAsset = null;
            }

            _isEditingAsset = false;
            _editingAssetDirectory = null;
            _editingFileName = null;
            DeletePendingStorage();
            _settings = null;
            _loadingLabel = null;
            _isSettingsOpen = false;
            _view?.HideSettings();
        }

        private void DeletePendingStorage()
        {
            if (string.IsNullOrEmpty(_pendingSavedPath))
                return;

            ModelStorage.DeleteSaved(_pendingSavedPath);
            _pendingSavedPath = null;
        }
    }
}
