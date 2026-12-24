using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RuntimeModelImport
{
    public enum ImportToastType
    {
        Info,
        Success,
        Warning,
        Error
    }

    /// <summary>
    /// UGUI-представление импорта и библиотеки ассетов, построенное в стиле существующих панелей сцены.
    /// </summary>
    public class ImportUiView : MonoBehaviour
    {
        private const float YMargin = 6f;
        private const float XMargin = 170f;
        private const float PanelWidth = 244f;
        private const float FieldHeight = 24f;
        private const float CardHeight = 50f;
        private const float CardSpacing = 4f;
        private const float MaxListHeight = 196f;
        private const float ToastWidth = 320f;
        private const int MaxVisibleToasts = 3;

        private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.75f);
        private static readonly Color PanelHover = new Color(0f, 0f, 0f, 0.88f);
        private static readonly Color PanelPressed = new Color(0f, 0f, 0f, 0.95f);
        private static readonly Color CardColor = new Color(1f, 1f, 1f, 0.06f);
        private static readonly Color ButtonColor = new Color(1f, 1f, 1f, 0.08f);
        private static readonly Color ButtonHover = new Color(1f, 1f, 1f, 0.16f);
        private static readonly Color ButtonPressed = new Color(1f, 1f, 1f, 0.24f);
        private static readonly Color PrimaryColor = new Color(1f, 1f, 1f, 0.16f);
        private static readonly Color PrimaryHover = new Color(1f, 1f, 1f, 0.26f);
        private static readonly Color PrimaryPressed = new Color(1f, 1f, 1f, 0.34f);
        private static readonly Color ToggleActive = new Color(1f, 1f, 1f, 0.24f);
        private static readonly Color ToggleActiveHover = new Color(1f, 1f, 1f, 0.32f);
        private static readonly Color ToggleInactive = new Color(1f, 1f, 1f, 0.06f);
        private static readonly Color ToggleInactiveHover = new Color(1f, 1f, 1f, 0.14f);
        private static readonly Color FieldNormal = new Color(1f, 1f, 1f, 0.08f);
        private static readonly Color FieldHover = new Color(1f, 1f, 1f, 0.12f);
        private static readonly Color FieldFocus = new Color(1f, 1f, 1f, 0.16f);
        private static readonly Color FieldInvalid = new Color(0.95f, 0.30f, 0.32f, 0.22f);
        private static readonly Color FieldInvalidFocus = new Color(0.95f, 0.30f, 0.32f, 0.30f);
        private static readonly Color DeleteColor = new Color(0.78f, 0.22f, 0.24f, 0.95f);
        private static readonly Color DeleteHover = new Color(0.90f, 0.28f, 0.30f, 1f);
        private static readonly Color DeletePressed = new Color(0.66f, 0.15f, 0.17f, 1f);
        private static readonly Color TextPrimary = new Color(1f, 1f, 1f, 0.96f);
        private static readonly Color TextSecondary = new Color(1f, 1f, 1f, 0.62f);
        private static readonly Color TextMuted = new Color(1f, 1f, 1f, 0.40f);
        private static readonly Color AccentError = new Color(1f, 0.36f, 0.38f, 1f);
        private static readonly Color AccentWarning = new Color(1f, 0.68f, 0.20f, 1f);
        private static readonly Color AccentSuccess = new Color(0.30f, 0.78f, 0.48f, 1f);
        private static readonly Color AccentInfo = new Color(0.45f, 0.65f, 1f, 1f);

        private static Sprite _roundedSprite;
        private static readonly Dictionary<string, Sprite> IconCache = new Dictionary<string, Sprite>();

        public Action OnImportRequested;
        public Action<SavedAsset> OnPlaceRequested;
        public Action<SavedAsset> OnEditRequested;
        public Action<SavedAsset> OnDeleteRequested;
        public Action<SavedAsset> OnDeleteConfirmed;
        public Action OnSaveRequested;
        public Action OnCancelRequested;
        public Action OnSettingsChanged;

        private Canvas _canvas;
        private RectTransform _root;
        private TMP_FontAsset _font;

        private RectTransform _libraryPanel;
        private RectTransform _collapsedButton;
        private TMP_Text _libraryCountText;
        private TMP_Text _collapsedCountText;
        private Button _importButton;
        private CanvasGroup _importGroup;
        private TMP_Text _importLabel;
        private RectTransform _scrollRoot;
        private LayoutElement _scrollLayout;
        private RectTransform _listContent;
        private RectTransform _emptyState;
        private ScrollRect _scrollRect;
        private bool _libraryCollapsed;
        private bool _busy;
        private float _busyStartTime;
        private readonly List<Button> _actionButtons = new List<Button>();

        private RectTransform _settingsPanel;
        private bool _settingsOpen;
        private bool _settingsValid;
        private AssetSettings _settings;
        private TMP_Text _settingsTitle;
        private TMP_Text _settingsFileName;
        private TMP_Text _settingsSaveLabel;
        private TMP_InputField _nameInput;
        private Image _nameBg;
        private TMP_InputField _scaleInput;
        private Image _scaleBg;
        private readonly TMP_InputField[] _rotationInputs = new TMP_InputField[3];
        private readonly Image[] _rotationBgs = new Image[3];
        private readonly TMP_InputField[] _positionInputs = new TMP_InputField[3];
        private readonly Image[] _positionBgs = new Image[3];
        private Button _saveButton;
        private CanvasGroup _saveGroup;
        private LayoutElement _settingsBodyLayout;
        private RectTransform _settingsContent;
        private float _lastSettingsRootHeight = -1f;
        private ToggleVisual _toggleTable;
        private ToggleVisual _toggleWall;
        private ToggleVisual _toggleFloor;
        private ToggleVisual _toggleCeiling;

        private RectTransform _toastContainer;
        private readonly List<ToastItem> _toasts = new List<ToastItem>();
        private readonly Queue<QueuedToast> _toastQueue = new Queue<QueuedToast>();

        private RectTransform _deleteModal;
        private RectTransform _deletePanel;
        private TMP_Text _deleteModalBody;
        private SavedAsset _pendingDeleteAsset;

        private sealed class ToggleVisual
        {
            public Button Button;
            public Image Background;
            public TMP_Text Label;
        }

        private struct FieldRef
        {
            public TMP_InputField Input;
            public Image Background;
        }

        private sealed class ToastItem
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public float Age;
            public float TimeLeft;
        }

        private struct QueuedToast
        {
            public string Message;
            public ImportToastType Type;
        }

        public bool IsSettingsOpen => _settingsOpen;

        public void Build(Canvas canvas)
        {
            _canvas = canvas;
            _root = (RectTransform)transform;
            _root.SetParent(canvas.transform, false);
            _root.anchorMin = Vector2.zero;
            _root.anchorMax = Vector2.one;
            _root.offsetMin = Vector2.zero;
            _root.offsetMax = Vector2.zero;
            _root.pivot = new Vector2(0.5f, 0.5f);
            gameObject.layer = 5;

            _font = LoadFont();

            BuildLibrary();
            BuildCollapsedButton();
            BuildSettings();
            BuildToastContainer();
            BuildDeleteModal();

            UpdateVisibility();
            SetBusy(false);
        }

        public void SetBusy(bool busy)
        {
            if (_busy == busy)
                return;

            _busy = busy;
            _busyStartTime = Time.unscaledTime;

            if (_importButton != null)
            {
                _importButton.interactable = !busy;
                if (_importGroup != null)
                    _importGroup.alpha = busy ? 0.7f : 1f;
            }

            if (!busy && _importLabel != null)
                _importLabel.text = "Импортировать модель";

            foreach (Button button in _actionButtons)
            {
                if (button == null)
                    continue;

                button.interactable = !busy;
                CanvasGroup group = button.GetComponent<CanvasGroup>();
                if (group != null)
                    group.alpha = busy ? 0.45f : 1f;
            }
        }

        public void RefreshLibrary(IReadOnlyList<SavedAsset> assets)
        {
            if (_listContent == null)
                return;

            while (_listContent.childCount > 0)
            {
                Transform child = _listContent.GetChild(0);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }

            _actionButtons.Clear();

            bool hasAssets = assets != null && assets.Count > 0;
            if (_emptyState != null)
                _emptyState.gameObject.SetActive(!hasAssets);
            if (_scrollRoot != null)
                _scrollRoot.gameObject.SetActive(hasAssets);

            string countText = hasAssets ? assets.Count.ToString(CultureInfo.InvariantCulture) : "0";
            if (_libraryCountText != null)
                _libraryCountText.text = countText;
            if (_collapsedCountText != null)
                _collapsedCountText.text = assets != null && assets.Count > 99 ? "99+" : countText;

            if (hasAssets)
            {
                for (int i = 0; i < assets.Count; i++)
                    CreateAssetCard(assets[i]);
            }

            if (_scrollLayout != null)
            {
                float listHeight = 0f;
                if (hasAssets)
                {
                    listHeight = assets.Count * CardHeight + Mathf.Max(0, assets.Count - 1) * CardSpacing + 2f;
                    listHeight = Mathf.Clamp(listHeight, 48f, MaxListHeight);
                }

                _scrollLayout.preferredHeight = listHeight;
                _scrollLayout.minHeight = hasAssets ? 48f : 0f;
                _scrollLayout.ignoreLayout = !hasAssets;
            }

            ApplyBusyStateToActions();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_libraryPanel);
        }

        public void ShowToast(string message, ImportToastType type)
        {
            if (string.IsNullOrWhiteSpace(message) || _toastContainer == null)
                return;

            var queued = new QueuedToast { Message = message, Type = type };
            if (_toasts.Count >= MaxVisibleToasts)
            {
                _toastQueue.Enqueue(queued);
                return;
            }

            CreateToast(queued);
        }

        public void ShowSettings(string fileName, AssetSettings settings, string title = "Настройка ассета", string saveLabel = "Сохранить")
        {
            if (settings == null || _settingsPanel == null)
                return;

            _settings = settings;
            if (_settingsTitle != null)
                _settingsTitle.text = title ?? "Настройка ассета";
            if (_settingsSaveLabel != null)
                _settingsSaveLabel.text = saveLabel ?? "Сохранить";
            _settingsFileName.text = fileName ?? string.Empty;

            _nameInput.SetTextWithoutNotify(settings.name ?? string.Empty);
            _rotationInputs[0].SetTextWithoutNotify(FormatFloat(settings.rotation.x));
            _rotationInputs[1].SetTextWithoutNotify(FormatFloat(settings.rotation.y));
            _rotationInputs[2].SetTextWithoutNotify(FormatFloat(settings.rotation.z));
            _scaleInput.SetTextWithoutNotify(FormatFloat(settings.scale));
            _positionInputs[0].SetTextWithoutNotify(FormatFloat(settings.localPosition.x));
            _positionInputs[1].SetTextWithoutNotify(FormatFloat(settings.localPosition.y));
            _positionInputs[2].SetTextWithoutNotify(FormatFloat(settings.localPosition.z));

            SetToggleVisual(_toggleTable, settings.surfaceTable);
            SetToggleVisual(_toggleWall, settings.surfaceWall);
            SetToggleVisual(_toggleFloor, settings.surfaceFloor);
            SetToggleVisual(_toggleCeiling, settings.surfaceCeiling);

            _settingsOpen = true;
            UpdateVisibility();
            ValidateSettings(false);
            UpdateSettingsPanelLayout();
        }

        public void HideSettings()
        {
            _settingsOpen = false;
            _settings = null;
            UpdateVisibility();
        }

        public void ShowDeleteConfirmation(SavedAsset saved, int placedCount)
        {
            if (saved == null || _deleteModal == null)
                return;

            _pendingDeleteAsset = saved;
            string label = GetDisplayName(saved);
            string message = $"Ассет «{label}» будет удалён из библиотеки.";
            message += placedCount > 0
                ? $"\nРазмещённые на сцене экземпляры ({placedCount}) также будут удалены."
                : "\nРазмещённых на сцене экземпляров нет.";

            _deleteModalBody.text = message;
            _deleteModal.gameObject.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_deletePanel);
        }

        private void Update()
        {
            TickBusy();
            TickToasts();

            if (_settingsOpen && _root != null && !Mathf.Approximately(_lastSettingsRootHeight, _root.rect.height))
                UpdateSettingsPanelLayout();
        }

        private void TickBusy()
        {
            if (!_busy || _importLabel == null)
                return;

            int dots = Mathf.FloorToInt((Time.unscaledTime - _busyStartTime) * 2.5f) % 4;
            _importLabel.text = "Загрузка" + new string('.', dots);
        }

        private void TickToasts()
        {
            if (_toasts.Count == 0)
                return;

            float delta = Time.unscaledDeltaTime;
            List<ToastItem> expired = null;
            foreach (ToastItem toast in _toasts)
            {
                if (toast == null)
                    continue;

                toast.Age += delta;
                toast.TimeLeft -= delta;
                if (toast.Group != null)
                {
                    float fadeIn = Mathf.Clamp01(toast.Age / 0.15f);
                    float fadeOut = Mathf.Clamp01(toast.TimeLeft / 0.35f);
                    toast.Group.alpha = Mathf.Min(fadeIn, fadeOut);
                }

                if (toast.TimeLeft <= 0f)
                {
                    expired ??= new List<ToastItem>();
                    expired.Add(toast);
                }
            }

            if (expired == null)
                return;

            foreach (ToastItem toast in expired)
                RemoveToast(toast);
        }

        private void UpdateVisibility()
        {
            bool showSettings = _settingsOpen;
            if (_libraryPanel != null)
                _libraryPanel.gameObject.SetActive(!showSettings && !_libraryCollapsed);
            if (_collapsedButton != null)
                _collapsedButton.gameObject.SetActive(!showSettings && _libraryCollapsed);
            if (_settingsPanel != null)
                _settingsPanel.gameObject.SetActive(showSettings);
        }

        private void SetLibraryCollapsed(bool collapsed)
        {
            _libraryCollapsed = collapsed;
            UpdateVisibility();
            if (!collapsed && _libraryPanel != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_libraryPanel);
        }

        private void BuildLibrary()
        {
            _libraryPanel = CreatePanel("LibraryPanel", _root, PanelColor);
            RectTransform rt = _libraryPanel;
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-XMargin, -YMargin);
            rt.sizeDelta = new Vector2(PanelWidth, 100f);

            VerticalLayoutGroup layout = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = rt.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            RectTransform header = NewRect("Header", rt);
            LayoutElement headerLe = header.gameObject.AddComponent<LayoutElement>();
            headerLe.preferredHeight = 24f;
            headerLe.minHeight = 24f;
            HorizontalLayoutGroup headerLayout = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerLayout.padding = new RectOffset(0, 0, 0, 0);
            headerLayout.spacing = 4f;
            headerLayout.childAlignment = TextAnchor.MiddleLeft;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = false;

            CreateIcon(header, "library", 16f, 16f, TextPrimary);
            TMP_Text title = CreateText(header, "Title", "Библиотека ассетов", 12.5f, TextPrimary, true, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(title);
            LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
            titleLe.flexibleWidth = 1f;
            titleLe.minWidth = 0f;
            titleLe.preferredHeight = 24f;
            titleLe.minHeight = 24f;

            RectTransform badge = CreatePanel("CountBadge", header, new Color(1f, 1f, 1f, 0.12f), false);
            LayoutElement badgeLe = badge.gameObject.AddComponent<LayoutElement>();
            badgeLe.preferredWidth = 24f;
            badgeLe.minWidth = 24f;
            badgeLe.preferredHeight = 16f;
            badgeLe.minHeight = 16f;
            badgeLe.flexibleWidth = 0f;
            _libraryCountText = CreateText(badge, "Count", "0", 9.5f, TextPrimary, true, TextAlignmentOptions.Center);
            Stretch((RectTransform)_libraryCountText.transform, 0f, 0f, 0f, 0f);

            Button collapse = CreateIconButton(header, "CollapseButton", "chevron", 24f, 13f,
                ButtonColor, ButtonHover, ButtonPressed, TextPrimary, out Image collapseIcon);
            collapseIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            collapse.onClick.AddListener(() => SetLibraryCollapsed(true));

            _importButton = CreateIconTextButton(rt, "ImportButton", "Импортировать модель", "upload",
                PrimaryColor, PrimaryHover, PrimaryPressed, 30f, 12f, 14f, 4f, 4f, 0f,
                out _importLabel, out _importGroup);
            _importButton.onClick.AddListener(() => OnImportRequested?.Invoke());

            BuildAssetList(rt);
            BuildEmptyState(rt);
        }

        private void BuildAssetList(Transform parent)
        {
            _scrollRoot = NewRect("AssetList", parent);
            _scrollLayout = _scrollRoot.gameObject.AddComponent<LayoutElement>();
            _scrollLayout.preferredHeight = 48f;
            _scrollLayout.minHeight = 48f;
            _scrollLayout.flexibleWidth = 1f;

            Image scrollBlocker = _scrollRoot.gameObject.AddComponent<Image>();
            scrollBlocker.color = new Color(1f, 1f, 1f, 0.001f);
            scrollBlocker.raycastTarget = true;

            _scrollRect = _scrollRoot.gameObject.AddComponent<ScrollRect>();
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.scrollSensitivity = 18f;
            _scrollRect.inertia = true;
            _scrollRect.decelerationRate = 0.135f;

            RectTransform viewport = NewRect("Viewport", _scrollRoot);
            Stretch(viewport, 0f, 6f, 0f, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();
            _scrollRect.viewport = viewport;

            _listContent = NewRect("Content", viewport);
            _listContent.anchorMin = new Vector2(0f, 1f);
            _listContent.anchorMax = new Vector2(1f, 1f);
            _listContent.pivot = new Vector2(0.5f, 1f);
            _listContent.anchoredPosition = Vector2.zero;
            _listContent.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentLayout = _listContent.gameObject.AddComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(0, 0, 0, 0);
            contentLayout.spacing = CardSpacing;
            contentLayout.childAlignment = TextAnchor.UpperLeft;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            ContentSizeFitter contentFitter = _listContent.gameObject.AddComponent<ContentSizeFitter>();
            contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _scrollRect.content = _listContent;

            RectTransform scrollbarRt = NewRect("Scrollbar", _scrollRoot);
            scrollbarRt.anchorMin = new Vector2(1f, 0f);
            scrollbarRt.anchorMax = new Vector2(1f, 1f);
            scrollbarRt.pivot = new Vector2(1f, 0.5f);
            scrollbarRt.sizeDelta = new Vector2(4f, 0f);
            scrollbarRt.anchoredPosition = Vector2.zero;

            Image scrollbarBg = scrollbarRt.gameObject.AddComponent<Image>();
            scrollbarBg.sprite = RoundedSprite;
            scrollbarBg.type = Image.Type.Sliced;
            scrollbarBg.color = new Color(1f, 1f, 1f, 0.05f);
            scrollbarBg.raycastTarget = true;

            Scrollbar scrollbar = scrollbarRt.gameObject.AddComponent<Scrollbar>();
            scrollbar.transition = Selectable.Transition.None;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.size = 0.3f;

            RectTransform handle = NewRect("Handle", scrollbarRt);
            handle.anchorMin = Vector2.zero;
            handle.anchorMax = Vector2.one;
            handle.offsetMin = Vector2.zero;
            handle.offsetMax = Vector2.zero;
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.sprite = RoundedSprite;
            handleImage.type = Image.Type.Sliced;
            handleImage.color = new Color(1f, 1f, 1f, 0.30f);
            handleImage.raycastTarget = true;

            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handleImage;
            _scrollRect.verticalScrollbar = scrollbar;
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        private void BuildEmptyState(Transform parent)
        {
            _emptyState = NewRect("EmptyState", parent);
            LayoutElement le = _emptyState.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 92f;
            le.minHeight = 92f;
            le.flexibleWidth = 1f;

            VerticalLayoutGroup layout = _emptyState.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 4f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            CreateIcon(_emptyState, "library", 30f, 30f, new Color(1f, 1f, 1f, 0.35f));
            CreateText(_emptyState, "Title", "Библиотека пуста", 12f, new Color(1f, 1f, 1f, 0.85f), false, TextAlignmentOptions.Center);
            TMP_Text hint = CreateText(_emptyState, "Hint",
                "Нажмите «Импортировать модель»,\nчтобы добавить .glb / .gltf / .obj",
                9.5f, TextSecondary, false, TextAlignmentOptions.Center);
            hint.textWrappingMode = TextWrappingModes.Normal;
            LayoutElement hintLe = hint.gameObject.AddComponent<LayoutElement>();
            hintLe.preferredHeight = 26f;
            hintLe.minHeight = 26f;
        }

        private void BuildCollapsedButton()
        {
            Button button = CreateButton("CollapsedButton", _root, PanelColor, PanelHover, PanelPressed,
                out Image _, out CanvasGroup _);
            _collapsedButton = (RectTransform)button.transform;
            _collapsedButton.anchorMin = _collapsedButton.anchorMax = new Vector2(1f, 1f);
            _collapsedButton.pivot = new Vector2(1f, 1f);
            _collapsedButton.anchoredPosition = new Vector2(-XMargin, -YMargin);
            _collapsedButton.sizeDelta = new Vector2(40f, 40f);

            RectTransform iconRt = NewRect("Icon", _collapsedButton);
            Stretch(iconRt, 10f, 10f, 10f, 10f);
            Image icon = iconRt.gameObject.AddComponent<Image>();
            icon.sprite = LoadIcon("library");
            icon.preserveAspect = true;
            icon.color = TextPrimary;
            icon.raycastTarget = false;

            RectTransform badge = CreatePanel("Badge", _collapsedButton, new Color(1f, 1f, 1f, 0.92f), false);
            badge.anchorMin = badge.anchorMax = new Vector2(1f, 1f);
            badge.pivot = new Vector2(1f, 1f);
            badge.anchoredPosition = new Vector2(-3f, -3f);
            badge.sizeDelta = new Vector2(18f, 14f);

            _collapsedCountText = CreateText(badge, "Count", "0", 9f, new Color(0.07f, 0.07f, 0.07f, 1f), true, TextAlignmentOptions.Center);
            Stretch((RectTransform)_collapsedCountText.transform, 0f, 0f, 0f, 0f);

            button.onClick.AddListener(() => SetLibraryCollapsed(false));
            _collapsedButton.gameObject.SetActive(false);
        }

        private void BuildSettings()
        {
            _settingsPanel = CreatePanel("SettingsPanel", _root, PanelColor);
            RectTransform rt = _settingsPanel;
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-XMargin, -YMargin);
            rt.sizeDelta = new Vector2(PanelWidth, 100f);

            VerticalLayoutGroup layout = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 4f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            RectTransform header = NewRect("Header", rt);
            LayoutElement headerLe = header.gameObject.AddComponent<LayoutElement>();
            headerLe.preferredHeight = 24f;
            headerLe.minHeight = 24f;
            HorizontalLayoutGroup headerLayout = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerLayout.padding = new RectOffset(0, 0, 0, 0);
            headerLayout.spacing = 4f;
            headerLayout.childAlignment = TextAnchor.MiddleLeft;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = false;

            CreateIcon(header, "sliders", 16f, 16f, TextPrimary);
            _settingsTitle = CreateText(header, "Title", "Настройка ассета", 12.5f, TextPrimary, true, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(_settingsTitle);
            LayoutElement titleLe = _settingsTitle.gameObject.AddComponent<LayoutElement>();
            titleLe.flexibleWidth = 1f;
            titleLe.minWidth = 0f;
            titleLe.preferredHeight = 24f;
            titleLe.minHeight = 24f;

            _settingsFileName = CreateText(rt, "FileName", string.Empty, 9.5f, TextSecondary, false, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(_settingsFileName);
            LayoutElement fileLe = _settingsFileName.gameObject.AddComponent<LayoutElement>();
            fileLe.preferredHeight = 12f;
            fileLe.minHeight = 12f;

            CreateSeparator(rt);

            RectTransform body = NewRect("Body", rt);
            _settingsBodyLayout = body.gameObject.AddComponent<LayoutElement>();
            _settingsBodyLayout.preferredHeight = 120f;
            _settingsBodyLayout.minHeight = 120f;
            _settingsBodyLayout.flexibleWidth = 1f;
            _settingsBodyLayout.flexibleHeight = 0f;

            Image bodyBlocker = body.gameObject.AddComponent<Image>();
            bodyBlocker.color = new Color(1f, 1f, 1f, 0.001f);
            bodyBlocker.raycastTarget = true;

            ScrollRect bodyScroll = body.gameObject.AddComponent<ScrollRect>();
            bodyScroll.horizontal = false;
            bodyScroll.vertical = true;
            bodyScroll.movementType = ScrollRect.MovementType.Clamped;
            bodyScroll.scrollSensitivity = 18f;
            bodyScroll.inertia = true;
            bodyScroll.decelerationRate = 0.135f;

            RectTransform bodyViewport = NewRect("Viewport", body);
            Stretch(bodyViewport, 0f, 6f, 0f, 0f);
            bodyViewport.gameObject.AddComponent<RectMask2D>();
            bodyScroll.viewport = bodyViewport;

            _settingsContent = NewRect("Content", bodyViewport);
            _settingsContent.anchorMin = new Vector2(0f, 1f);
            _settingsContent.anchorMax = new Vector2(1f, 1f);
            _settingsContent.pivot = new Vector2(0.5f, 1f);
            _settingsContent.anchoredPosition = Vector2.zero;
            _settingsContent.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentLayout = _settingsContent.gameObject.AddComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(0, 0, 0, 0);
            contentLayout.spacing = 4f;
            contentLayout.childAlignment = TextAnchor.UpperLeft;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            ContentSizeFitter contentFitter = _settingsContent.gameObject.AddComponent<ContentSizeFitter>();
            contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            bodyScroll.content = _settingsContent;

            RectTransform scrollbarRt = NewRect("Scrollbar", body);
            scrollbarRt.anchorMin = new Vector2(1f, 0f);
            scrollbarRt.anchorMax = new Vector2(1f, 1f);
            scrollbarRt.pivot = new Vector2(1f, 0.5f);
            scrollbarRt.sizeDelta = new Vector2(4f, 0f);
            scrollbarRt.anchoredPosition = Vector2.zero;

            Image scrollbarBg = scrollbarRt.gameObject.AddComponent<Image>();
            scrollbarBg.sprite = RoundedSprite;
            scrollbarBg.type = Image.Type.Sliced;
            scrollbarBg.color = new Color(1f, 1f, 1f, 0.05f);
            scrollbarBg.raycastTarget = true;

            Scrollbar scrollbar = scrollbarRt.gameObject.AddComponent<Scrollbar>();
            scrollbar.transition = Selectable.Transition.None;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.size = 0.3f;

            RectTransform handle = NewRect("Handle", scrollbarRt);
            handle.anchorMin = Vector2.zero;
            handle.anchorMax = Vector2.one;
            handle.offsetMin = Vector2.zero;
            handle.offsetMax = Vector2.zero;
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.sprite = RoundedSprite;
            handleImage.type = Image.Type.Sliced;
            handleImage.color = new Color(1f, 1f, 1f, 0.30f);
            handleImage.raycastTarget = true;

            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handleImage;
            bodyScroll.verticalScrollbar = scrollbar;
            bodyScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            Transform form = _settingsContent;
            CreateFieldLabel(form, "Имя");
            FieldRef nameField = CreateInput(form, "NameInput", "Имя ассета");
            _nameInput = nameField.Input;
            _nameBg = nameField.Background;

            CreateFieldLabel(form, "Поворот (X, Y, Z), °");
            CreateInputRow(form, "RotationRow", new[] { "X", "Y", "Z" }, _rotationInputs, _rotationBgs);

            CreateFieldLabel(form, "Масштаб");
            FieldRef scaleField = CreateInput(form, "ScaleInput", "1");
            _scaleInput = scaleField.Input;
            _scaleBg = scaleField.Background;

            CreateFieldLabel(form, "Локальное положение (X, Y, Z)");
            CreateInputRow(form, "PositionRow", new[] { "X", "Y", "Z" }, _positionInputs, _positionBgs);

            CreateFieldLabel(form, "Типы поверхностей");
            RectTransform gridRt = NewRect("Surfaces", form);
            LayoutElement gridLe = gridRt.gameObject.AddComponent<LayoutElement>();
            gridLe.preferredHeight = 52f;
            gridLe.minHeight = 52f;
            GridLayoutGroup grid = gridRt.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2((PanelWidth - 20f - 6f - 4f) / 2f, 24f);
            grid.spacing = new Vector2(4f, 4f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset(0, 0, 0, 0);

            _toggleTable = CreateToggle(gridRt, "TableOption", "Настольный");
            _toggleWall = CreateToggle(gridRt, "WallOption", "Настенный");
            _toggleFloor = CreateToggle(gridRt, "FloorOption", "Напольный");
            _toggleCeiling = CreateToggle(gridRt, "CeilingOption", "Потолочный");

            _toggleTable.Button.onClick.AddListener(() => ToggleSurface(_toggleTable, _settings?.surfaceTable ?? false, next => { if (_settings != null) _settings.surfaceTable = next; }));
            _toggleWall.Button.onClick.AddListener(() => ToggleSurface(_toggleWall, _settings?.surfaceWall ?? false, next => { if (_settings != null) _settings.surfaceWall = next; }));
            _toggleFloor.Button.onClick.AddListener(() => ToggleSurface(_toggleFloor, _settings?.surfaceFloor ?? false, next => { if (_settings != null) _settings.surfaceFloor = next; }));
            _toggleCeiling.Button.onClick.AddListener(() => ToggleSurface(_toggleCeiling, _settings?.surfaceCeiling ?? false, next => { if (_settings != null) _settings.surfaceCeiling = next; }));

            RectTransform footer = NewRect("Footer", rt);
            LayoutElement footerLe = footer.gameObject.AddComponent<LayoutElement>();
            footerLe.preferredHeight = 28f;
            footerLe.minHeight = 28f;
            HorizontalLayoutGroup footerLayout = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
            footerLayout.padding = new RectOffset(0, 0, 0, 0);
            footerLayout.spacing = 6f;
            footerLayout.childAlignment = TextAnchor.MiddleRight;
            footerLayout.childControlWidth = true;
            footerLayout.childControlHeight = true;
            footerLayout.childForceExpandWidth = true;
            footerLayout.childForceExpandHeight = false;

            Button cancel = CreateIconTextButton(footer, "CancelButton", "Отмена", null,
                ButtonColor, ButtonHover, ButtonPressed, 28f, 11f, 0f, 4f, 4f, 66f,
                out TMP_Text _, out CanvasGroup _);
            cancel.onClick.AddListener(() => OnCancelRequested?.Invoke());

            _saveButton = CreateIconTextButton(footer, "SaveButton", "Сохранить", null,
                PrimaryColor, PrimaryHover, PrimaryPressed, 28f, 11f, 0f, 4f, 4f, 0f,
                out _settingsSaveLabel, out _saveGroup);
            _saveButton.onClick.AddListener(() =>
            {
                if (_settingsValid && _settings != null)
                    OnSaveRequested?.Invoke();
            });
        }

        private void CreateFieldLabel(Transform parent, string text)
        {
            TMP_Text label = CreateText(parent, "Label", text, 10.5f, TextSecondary, false, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(label);
            LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 12f;
            le.minHeight = 12f;
        }

        private void CreateSeparator(Transform parent)
        {
            RectTransform separator = NewRect("Separator", parent);
            LayoutElement le = separator.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 1f;
            le.minHeight = 1f;
            Image image = separator.gameObject.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.08f);
            image.raycastTarget = false;
        }

        private FieldRef CreateInput(Transform parent, string name, string placeholderText)
        {
            RectTransform rt = NewRect(name, parent);
            Image bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = RoundedSprite;
            bg.type = Image.Type.Sliced;
            bg.color = Color.white;
            bg.raycastTarget = true;

            LayoutElement le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = FieldHeight;
            le.minHeight = FieldHeight;
            le.flexibleWidth = 1f;
            le.minWidth = 24f;

            rt.gameObject.SetActive(false);
            TMP_InputField input = rt.gameObject.AddComponent<TMP_InputField>();

            RectTransform viewport = NewRect("Text Area", rt);
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = new Vector2(5f, 0f);
            viewport.offsetMax = new Vector2(-5f, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();

            TMP_Text text = CreateText(viewport, "Text", string.Empty, 11.5f, TextPrimary, false, TextAlignmentOptions.MidlineLeft);
            Stretch((RectTransform)text.transform, 0f, 0f, 0f, 0f);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.richText = false;

            TMP_Text placeholder = CreateText(viewport, "Placeholder", placeholderText, 11.5f, TextMuted, false, TextAlignmentOptions.MidlineLeft);
            Stretch((RectTransform)placeholder.transform, 0f, 0f, 0f, 0f);
            placeholder.textWrappingMode = TextWrappingModes.NoWrap;

            input.textViewport = viewport;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.contentType = TMP_InputField.ContentType.Standard;
            input.characterValidation = TMP_InputField.CharacterValidation.None;
            input.restoreOriginalTextOnEscape = false;
            input.resetOnDeActivation = true;
            input.onFocusSelectAll = true;
            input.caretWidth = 1;
            input.navigation = new Navigation { mode = Navigation.Mode.None };

            rt.gameObject.SetActive(true);

            input.fontAsset = _font;
            input.pointSize = 11.5f;
            input.customCaretColor = true;
            input.caretColor = Color.white;
            input.selectionColor = new Color(1f, 1f, 1f, 0.25f);
            input.targetGraphic = bg;
            input.transition = Selectable.Transition.ColorTint;
            ApplyFieldColors(input, bg, false);
            input.onValueChanged.AddListener(_ => ValidateSettings(true));

            return new FieldRef { Input = input, Background = bg };
        }

        private void CreateInputRow(Transform parent, string name, string[] placeholders,
            TMP_InputField[] inputs, Image[] backgrounds)
        {
            RectTransform row = NewRect(name, parent);
            LayoutElement le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = FieldHeight;
            le.minHeight = FieldHeight;
            le.flexibleWidth = 1f;
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = 4f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            for (int i = 0; i < inputs.Length; i++)
            {
                FieldRef field = CreateInput(row, $"{name}{i}", placeholders[i]);
                inputs[i] = field.Input;
                backgrounds[i] = field.Background;
            }
        }

        private ToggleVisual CreateToggle(Transform parent, string name, string label)
        {
            Button button = CreateButton(name, parent, ToggleInactive, ToggleInactiveHover, ToggleInactiveHover,
                out Image bg, out CanvasGroup _);
            TMP_Text text = CreateText(button.transform, "Label", label, 10.5f, TextSecondary, false, TextAlignmentOptions.Center);
            Stretch((RectTransform)text.transform, 2f, 2f, 0f, 0f);
            ConfigureSingleLine(text);
            return new ToggleVisual { Button = button, Background = bg, Label = text };
        }

        private void ToggleSurface(ToggleVisual toggle, bool current, Action<bool> setValue)
        {
            if (_settings == null)
                return;

            bool next = !current;
            setValue(next);
            SetToggleVisual(toggle, next);
            OnSettingsChanged?.Invoke();
        }

        private void SetToggleVisual(ToggleVisual toggle, bool active)
        {
            if (toggle == null)
                return;

            ApplyButtonColors(toggle.Button,
                active ? ToggleActive : ToggleInactive,
                active ? ToggleActiveHover : ToggleInactiveHover,
                active ? ToggleActiveHover : ToggleInactiveHover,
                new Color(1f, 1f, 1f, 0.03f));
            if (toggle.Label != null)
                toggle.Label.color = active ? TextPrimary : TextSecondary;
        }

        private void CreateAssetCard(SavedAsset saved)
        {
            RectTransform card = NewRect("AssetCard", _listContent);
            Image cardBg = card.gameObject.AddComponent<Image>();
            cardBg.sprite = RoundedSprite;
            cardBg.type = Image.Type.Sliced;
            cardBg.color = CardColor;
            cardBg.raycastTarget = false;

            LayoutElement cardLe = card.gameObject.AddComponent<LayoutElement>();
            cardLe.preferredHeight = CardHeight;
            cardLe.minHeight = CardHeight;
            cardLe.flexibleWidth = 1f;

            VerticalLayoutGroup layout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(6, 6, 4, 4);
            layout.spacing = 2f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            string displayName = GetDisplayName(saved);
            TMP_Text nameText = CreateText(card, "Name", displayName, 11.5f, TextPrimary, true, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(nameText);
            LayoutElement nameLe = nameText.gameObject.AddComponent<LayoutElement>();
            nameLe.preferredHeight = 15f;
            nameLe.minHeight = 15f;
            nameLe.flexibleWidth = 1f;
            nameLe.minWidth = 0f;

            RectTransform bottom = NewRect("BottomRow", card);
            LayoutElement bottomLe = bottom.gameObject.AddComponent<LayoutElement>();
            bottomLe.preferredHeight = 24f;
            bottomLe.minHeight = 24f;
            bottomLe.flexibleWidth = 1f;
            HorizontalLayoutGroup bottomLayout = bottom.gameObject.AddComponent<HorizontalLayoutGroup>();
            bottomLayout.padding = new RectOffset(0, 0, 0, 0);
            bottomLayout.spacing = 4f;
            bottomLayout.childAlignment = TextAnchor.MiddleLeft;
            bottomLayout.childControlWidth = true;
            bottomLayout.childControlHeight = true;
            bottomLayout.childForceExpandWidth = false;
            bottomLayout.childForceExpandHeight = false;

            TMP_Text metaText = CreateText(bottom, "Meta", GetAssetMeta(saved), 9f, TextSecondary, false, TextAlignmentOptions.MidlineLeft);
            ConfigureSingleLine(metaText);
            LayoutElement metaLe = metaText.gameObject.AddComponent<LayoutElement>();
            metaLe.preferredHeight = 12f;
            metaLe.minHeight = 12f;
            metaLe.flexibleWidth = 1f;
            metaLe.minWidth = 0f;

            Button place = CreateIconTextButton(bottom, "PlaceButton", "Разместить", "plus",
                ButtonColor, ButtonHover, ButtonPressed, 24f, 9.5f, 8f, 2f, 2f, 68f,
                out TMP_Text _, out CanvasGroup _);
            place.onClick.AddListener(() => OnPlaceRequested?.Invoke(saved));
            _actionButtons.Add(place);

            Button edit = CreateIconButton(bottom, "EditButton", "pencil", 24f, 13f,
                new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.16f), new Color(1f, 1f, 1f, 0.24f),
                TextSecondary, out _);
            edit.onClick.AddListener(() => OnEditRequested?.Invoke(saved));
            _actionButtons.Add(edit);

            Button delete = CreateIconButton(bottom, "DeleteButton", "trash", 24f, 13f,
                new Color(1f, 1f, 1f, 0f), new Color(0.90f, 0.28f, 0.30f, 0.32f), new Color(0.90f, 0.28f, 0.30f, 0.45f),
                TextSecondary, out _);
            delete.onClick.AddListener(() => OnDeleteRequested?.Invoke(saved));
            _actionButtons.Add(delete);
        }

        private void ApplyBusyStateToActions()
        {
            foreach (Button button in _actionButtons)
            {
                if (button == null)
                    continue;

                button.interactable = !_busy;
                CanvasGroup group = button.GetComponent<CanvasGroup>();
                if (group != null)
                    group.alpha = _busy ? 0.45f : 1f;
            }
        }

        private void ValidateSettings(bool applyPreview)
        {
            if (_settings == null)
                return;

            bool changed = false;

            bool nameValid = !string.IsNullOrWhiteSpace(_nameInput.text);
            if (nameValid)
            {
                string name = _nameInput.text.Trim();
                if (!string.Equals(_settings.name, name, StringComparison.Ordinal))
                {
                    _settings.name = name;
                    changed = true;
                }
            }

            ApplyFieldValidity(_nameInput, _nameBg, nameValid);

            bool rotationValid = TryParseVector(_rotationInputs, out Vector3 rotation);
            if (rotationValid && rotation != _settings.rotation)
            {
                _settings.rotation = rotation;
                changed = true;
            }

            ApplyFieldsValidity(_rotationInputs, _rotationBgs, rotationValid);

            bool scaleValid = TryParseFloat(_scaleInput.text, out float scale) && scale > 0f;
            if (scaleValid)
            {
                float clamped = Mathf.Max(0.001f, scale);
                if (!Mathf.Approximately(clamped, _settings.scale))
                {
                    _settings.scale = clamped;
                    changed = true;
                }
            }

            ApplyFieldValidity(_scaleInput, _scaleBg, scaleValid);

            bool positionValid = TryParseVector(_positionInputs, out Vector3 position);
            if (positionValid && position != _settings.localPosition)
            {
                _settings.localPosition = position;
                changed = true;
            }

            ApplyFieldsValidity(_positionInputs, _positionBgs, positionValid);

            _settingsValid = nameValid && rotationValid && scaleValid && positionValid;
            if (_saveButton != null)
                _saveButton.interactable = _settingsValid;
            if (_saveGroup != null)
                _saveGroup.alpha = _settingsValid ? 1f : 0.45f;

            if (changed && applyPreview)
                OnSettingsChanged?.Invoke();

            if (_settingsOpen)
                UpdateSettingsPanelLayout();
        }

        private void UpdateSettingsPanelLayout()
        {
            if (_settingsPanel == null || _settingsContent == null || _root == null)
                return;

            const float fixedHeight = 101f;
            float available = Mathf.Max(120f, _root.rect.height - YMargin * 2f);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_settingsContent);
            float contentHeight = _settingsContent.rect.height;
            if (contentHeight <= 0f)
                contentHeight = LayoutUtility.GetPreferredHeight(_settingsContent);
            if (contentHeight <= 0f)
                contentHeight = 1f;

            float maxBodyHeight = Mathf.Max(40f, available - fixedHeight);
            float bodyHeight = Mathf.Clamp(contentHeight, 0f, maxBodyHeight);
            if (_settingsBodyLayout != null)
            {
                _settingsBodyLayout.preferredHeight = bodyHeight;
                _settingsBodyLayout.minHeight = bodyHeight;
                _settingsBodyLayout.flexibleHeight = 0f;
            }

            _settingsPanel.sizeDelta = new Vector2(PanelWidth, fixedHeight + bodyHeight);
            _lastSettingsRootHeight = _root.rect.height;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_settingsPanel);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_settingsContent);
        }

        private static void ApplyFieldValidity(TMP_InputField input, Image background, bool valid)
        {
            if (input != null)
                ApplyFieldColors(input, background, !valid);
        }

        private static void ApplyFieldsValidity(TMP_InputField[] inputs, Image[] backgrounds, bool valid)
        {
            for (int i = 0; i < inputs.Length; i++)
                ApplyFieldValidity(inputs[i], backgrounds[i], valid);
        }

        private static void ApplyFieldColors(TMP_InputField input, Image background, bool invalid)
        {
            if (input == null)
                return;

            Color normal = invalid ? FieldInvalid : FieldNormal;
            Color hover = invalid ? FieldInvalidFocus : FieldHover;
            Color focus = invalid ? FieldInvalidFocus : FieldFocus;

            if (background != null)
                background.color = Color.white;

            input.colors = new ColorBlock
            {
                normalColor = normal,
                highlightedColor = hover,
                pressedColor = focus,
                selectedColor = focus,
                disabledColor = new Color(normal.r, normal.g, normal.b, normal.a * 0.4f),
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };
        }

        private static bool TryParseVector(TMP_InputField[] inputs, out Vector3 value)
        {
            value = Vector3.zero;
            if (inputs == null || inputs.Length != 3)
                return false;

            if (!TryParseFloat(inputs[0].text, out float x)
                || !TryParseFloat(inputs[1].text, out float y)
                || !TryParseFloat(inputs[2].text, out float z))
                return false;

            value = new Vector3(x, y, z);
            return true;
        }

        private static bool TryParseFloat(string text, out float value)
        {
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return true;

            return float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static string FormatFloat(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);

        private static string GetDisplayName(SavedAsset saved)
        {
            if (saved == null)
                return string.Empty;

            if (saved.Settings != null && !string.IsNullOrWhiteSpace(saved.Settings.name))
                return saved.Settings.name;

            return Path.GetFileName(saved.Directory);
        }

        private static string GetAssetMeta(SavedAsset saved)
        {
            string extension = Path.GetExtension(saved.ModelPath ?? string.Empty).TrimStart('.').ToUpperInvariant();
            if (string.IsNullOrEmpty(extension))
                extension = "—";

            string size = "—";
            try
            {
                if (!string.IsNullOrEmpty(saved.ModelPath) && File.Exists(saved.ModelPath))
                    size = FormatSize(new FileInfo(saved.ModelPath).Length);
            }
            catch
            {
            }

            string surfaces = GetSurfaceSummary(saved.Settings);
            return $"{extension} · {size} · {surfaces}";
        }

        private static string GetSurfaceSummary(AssetSettings settings)
        {
            if (settings == null)
                return "—";

            var parts = new List<string>(4);
            if (settings.surfaceTable)
                parts.Add("Настольный");
            if (settings.surfaceWall)
                parts.Add("Настенный");
            if (settings.surfaceFloor)
                parts.Add("Напольный");
            if (settings.surfaceCeiling)
                parts.Add("Потолочный");

            return parts.Count > 0 ? string.Join(", ", parts) : "—";
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024L)
                return (bytes / (1024f * 1024f)).ToString("0.##", CultureInfo.InvariantCulture) + " МБ";
            if (bytes >= 1024L)
                return (bytes / 1024f).ToString("0.#", CultureInfo.InvariantCulture) + " КБ";
            return bytes.ToString(CultureInfo.InvariantCulture) + " Б";
        }

        private void BuildToastContainer()
        {
            _toastContainer = NewRect("Toasts", _root);
            _toastContainer.anchorMin = new Vector2(0.5f, 1f);
            _toastContainer.anchorMax = new Vector2(0.5f, 1f);
            _toastContainer.pivot = new Vector2(0.5f, 1f);
            _toastContainer.anchoredPosition = new Vector2(0f, -YMargin - 2f);
            _toastContainer.sizeDelta = new Vector2(ToastWidth, 0f);

            VerticalLayoutGroup layout = _toastContainer.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = _toastContainer.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private void CreateToast(QueuedToast queued)
        {
            Color accent = GetAccentColor(queued.Type);
            string iconName = queued.Type == ImportToastType.Error || queued.Type == ImportToastType.Warning
                ? "warning"
                : queued.Type == ImportToastType.Success ? "check" : "info";

            RectTransform rt = NewRect("Toast", _toastContainer);
            Image bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = RoundedSprite;
            bg.type = Image.Type.Sliced;
            bg.color = new Color(0f, 0f, 0f, 0.90f);
            bg.raycastTarget = false;

            LayoutElement le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = ToastWidth;
            le.minWidth = ToastWidth;
            le.flexibleWidth = 0f;

            HorizontalLayoutGroup layout = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(0, 5, 5, 5);
            layout.spacing = 5f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            ContentSizeFitter fitter = rt.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            RectTransform stripeRt = NewRect("Accent", rt);
            Image stripe = stripeRt.gameObject.AddComponent<Image>();
            stripe.sprite = RoundedSprite;
            stripe.type = Image.Type.Sliced;
            stripe.color = accent;
            stripe.raycastTarget = false;
            LayoutElement stripeLe = stripeRt.gameObject.AddComponent<LayoutElement>();
            stripeLe.preferredWidth = 3f;
            stripeLe.minWidth = 3f;
            stripeLe.preferredHeight = 0f;
            stripeLe.flexibleWidth = 0f;
            stripeLe.flexibleHeight = 1f;

            Image icon = CreateIcon(rt, iconName, 14f, 14f, accent);
            icon.gameObject.GetComponent<LayoutElement>().flexibleHeight = 0f;

            TMP_Text text = CreateText(rt, "Message", queued.Message, 10.5f, TextPrimary, false, TextAlignmentOptions.MidlineLeft);
            text.textWrappingMode = TextWrappingModes.Normal;
            LayoutElement textLe = text.gameObject.AddComponent<LayoutElement>();
            textLe.flexibleWidth = 1f;
            textLe.minWidth = 0f;
            textLe.flexibleHeight = 0f;

            Button close = CreateIconButton(rt, "CloseButton", "close", 20f, 9f,
                new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.14f), new Color(1f, 1f, 1f, 0.22f),
                TextSecondary, out _);
            LayoutElement closeLe = close.gameObject.GetComponent<LayoutElement>();
            closeLe.flexibleHeight = 0f;

            var item = new ToastItem
            {
                Root = rt,
                Group = rt.gameObject.AddComponent<CanvasGroup>(),
                Age = 0f,
                TimeLeft = GetToastDuration(queued.Type)
            };
            item.Group.alpha = 0f;
            item.Group.blocksRaycasts = true;
            close.onClick.AddListener(() => RemoveToast(item));

            _toasts.Add(item);
        }

        private void RemoveToast(ToastItem toast)
        {
            if (toast == null)
                return;

            _toasts.Remove(toast);
            if (toast.Root != null)
            {
                toast.Root.SetParent(null, false);
                Destroy(toast.Root.gameObject);
            }

            while (_toasts.Count < MaxVisibleToasts && _toastQueue.Count > 0)
                CreateToast(_toastQueue.Dequeue());
        }

        private static float GetToastDuration(ImportToastType type) => type switch
        {
            ImportToastType.Error => 7f,
            ImportToastType.Warning => 4.5f,
            _ => 3f
        };

        private static Color GetAccentColor(ImportToastType type) => type switch
        {
            ImportToastType.Error => AccentError,
            ImportToastType.Warning => AccentWarning,
            ImportToastType.Success => AccentSuccess,
            _ => AccentInfo
        };

        private void BuildDeleteModal()
        {
            _deleteModal = NewRect("DeleteModal", _root);
            Stretch(_deleteModal, 0f, 0f, 0f, 0f);

            RectTransform overlay = NewRect("Overlay", _deleteModal);
            Stretch(overlay, 0f, 0f, 0f, 0f);
            Image overlayImage = overlay.gameObject.AddComponent<Image>();
            overlayImage.color = new Color(0f, 0f, 0f, 0.45f);
            overlayImage.raycastTarget = true;

            _deletePanel = CreatePanel("Dialog", _deleteModal, new Color(0f, 0f, 0f, 0.90f));
            _deletePanel.anchorMin = _deletePanel.anchorMax = new Vector2(0.5f, 0.5f);
            _deletePanel.pivot = new Vector2(0.5f, 0.5f);
            _deletePanel.anchoredPosition = Vector2.zero;
            _deletePanel.sizeDelta = new Vector2(270f, 120f);

            VerticalLayoutGroup layout = _deletePanel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = _deletePanel.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TMP_Text title = CreateText(_deletePanel, "Title", "Удалить ассет?", 13.5f, TextPrimary, true, TextAlignmentOptions.MidlineLeft);
            LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
            titleLe.preferredHeight = 18f;
            titleLe.minHeight = 18f;

            _deleteModalBody = CreateText(_deletePanel, "Body", string.Empty, 10.5f, TextSecondary, false, TextAlignmentOptions.TopLeft);
            _deleteModalBody.textWrappingMode = TextWrappingModes.Normal;
            LayoutElement bodyLe = _deleteModalBody.gameObject.AddComponent<LayoutElement>();
            bodyLe.minHeight = 34f;

            RectTransform footer = NewRect("Footer", _deletePanel);
            LayoutElement footerLe = footer.gameObject.AddComponent<LayoutElement>();
            footerLe.preferredHeight = 28f;
            footerLe.minHeight = 28f;
            HorizontalLayoutGroup footerLayout = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
            footerLayout.padding = new RectOffset(0, 0, 0, 0);
            footerLayout.spacing = 6f;
            footerLayout.childAlignment = TextAnchor.MiddleRight;
            footerLayout.childControlWidth = true;
            footerLayout.childControlHeight = true;
            footerLayout.childForceExpandWidth = true;
            footerLayout.childForceExpandHeight = false;

            Button cancel = CreateIconTextButton(footer, "CancelButton", "Отмена", null,
                ButtonColor, ButtonHover, ButtonPressed, 28f, 11f, 0f, 4f, 4f, 72f,
                out TMP_Text _, out CanvasGroup _);
            cancel.onClick.AddListener(HideDeleteModal);

            Button confirm = CreateIconTextButton(footer, "ConfirmButton", "Удалить", "trash",
                DeleteColor, DeleteHover, DeletePressed, 28f, 11f, 12f, 4f, 4f, 82f,
                out TMP_Text _, out CanvasGroup _);
            confirm.onClick.AddListener(() =>
            {
                SavedAsset saved = _pendingDeleteAsset;
                HideDeleteModal();
                if (saved != null)
                    OnDeleteConfirmed?.Invoke(saved);
            });

            _deleteModal.gameObject.SetActive(false);
        }

        private void HideDeleteModal()
        {
            _pendingDeleteAsset = null;
            if (_deleteModal != null)
                _deleteModal.gameObject.SetActive(false);
        }

        private RectTransform CreatePanel(string name, Transform parent, Color color, bool raycastTarget = true)
        {
            RectTransform rt = NewRect(name, parent);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = RoundedSprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = raycastTarget;
            return rt;
        }

        private Button CreateButton(string name, Transform parent, Color normal, Color hover, Color pressed,
            out Image background, out CanvasGroup group)
        {
            RectTransform rt = NewRect(name, parent);
            background = rt.gameObject.AddComponent<Image>();
            background.sprite = RoundedSprite;
            background.type = Image.Type.Sliced;
            background.color = Color.white;
            background.raycastTarget = true;

            group = rt.gameObject.AddComponent<CanvasGroup>();
            Button button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.ColorTint;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            ApplyButtonColors(button, normal, hover, pressed, new Color(normal.r, normal.g, normal.b, normal.a * 0.45f));
            return button;
        }

        private static void ApplyButtonColors(Button button, Color normal, Color hover, Color pressed, Color disabled)
        {
            button.colors = new ColorBlock
            {
                normalColor = normal,
                highlightedColor = hover,
                pressedColor = pressed,
                selectedColor = normal,
                disabledColor = disabled,
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };
        }

        private Button CreateIconButton(Transform parent, string name, string iconName, float buttonSize, float iconSize,
            Color normal, Color hover, Color pressed, Color iconTint, out Image iconImage)
        {
            Button button = CreateButton(name, parent, normal, hover, pressed, out Image _, out CanvasGroup _);
            LayoutElement le = button.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = buttonSize;
            le.minWidth = buttonSize;
            le.preferredHeight = buttonSize;
            le.minHeight = buttonSize;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;

            RectTransform iconRt = NewRect("Icon", button.transform);
            float pad = Mathf.Max(0f, (buttonSize - iconSize) * 0.5f);
            Stretch(iconRt, pad, pad, pad, pad);
            iconImage = iconRt.gameObject.AddComponent<Image>();
            iconImage.sprite = LoadIcon(iconName);
            iconImage.preserveAspect = true;
            iconImage.color = iconTint;
            iconImage.raycastTarget = false;
            return button;
        }

        private Button CreateIconTextButton(Transform parent, string name, string label, string iconName,
            Color normal, Color hover, Color pressed, float height, float fontSize, float iconSize,
            float paddingX, float spacing, float fixedWidth,
            out TMP_Text labelText, out CanvasGroup group)
        {
            Button button = CreateButton(name, parent, normal, hover, pressed, out Image _, out group);
            LayoutElement le = button.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            if (fixedWidth > 0f)
            {
                le.preferredWidth = fixedWidth;
                le.minWidth = fixedWidth;
                le.flexibleWidth = 0f;
            }
            else
            {
                le.flexibleWidth = 1f;
            }

            HorizontalLayoutGroup layout = button.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(Mathf.RoundToInt(paddingX), Mathf.RoundToInt(paddingX), 0, 0);
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            if (!string.IsNullOrEmpty(iconName) && iconSize > 0f)
            {
                Image icon = CreateIcon(button.transform, iconName, iconSize, iconSize, TextPrimary);
                LayoutElement iconLe = icon.gameObject.GetComponent<LayoutElement>();
                iconLe.flexibleWidth = 0f;
                iconLe.flexibleHeight = 0f;
            }

            labelText = CreateText(button.transform, "Label", label, fontSize, TextPrimary, false, TextAlignmentOptions.Center);
            ConfigureSingleLine(labelText);
            LayoutElement textLe = labelText.gameObject.AddComponent<LayoutElement>();
            textLe.preferredHeight = height;
            textLe.minHeight = height;
            textLe.flexibleWidth = 0f;
            textLe.minWidth = 0f;
            return button;
        }

        private Image CreateIcon(Transform parent, string iconName, float width, float height, Color tint)
        {
            RectTransform rt = NewRect(iconName + "Icon", parent);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = LoadIcon(iconName);
            image.preserveAspect = true;
            image.color = tint;
            image.raycastTarget = false;

            LayoutElement le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth = width;
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;
            return image;
        }

        private TMP_Text CreateText(Transform parent, string name, string text, float fontSize, Color color,
            bool bold, TextAlignmentOptions alignment)
        {
            RectTransform rt = NewRect(name, parent);
            TextMeshProUGUI component = rt.gameObject.AddComponent<TextMeshProUGUI>();
            component.font = _font;
            component.text = text ?? string.Empty;
            component.fontSize = fontSize;
            component.color = color;
            component.alignment = alignment;
            component.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            component.raycastTarget = false;
            component.enableAutoSizing = false;
            component.richText = false;
            return component;
        }

        private static void ConfigureSingleLine(TMP_Text text)
        {
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            RectTransform rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt, float left, float right, float top, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static TMP_FontAsset LoadFont()
        {
            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font == null)
                font = TMP_Settings.defaultFontAsset;
            return font;
        }

        private static Sprite LoadIcon(string iconName)
        {
            if (IconCache.TryGetValue(iconName, out Sprite cached) && cached != null)
                return cached;

            Texture2D texture = Resources.Load<Texture2D>("ImportUiIcons/" + iconName);
            if (texture == null)
                return null;

            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            sprite.name = iconName;
            IconCache[iconName] = sprite;
            return sprite;
        }

        private static Sprite RoundedSprite
        {
            get
            {
                if (_roundedSprite != null)
                    return _roundedSprite;

                const int size = 32;
                const float radius = 8f;
                const float aa = 1f;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    name = "ImportUiRoundedRect",
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                    hideFlags = HideFlags.HideAndDontSave
                };

                var pixels = new Color32[size * size];
                float half = size * 0.5f;
                float inner = half - radius;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float px = Mathf.Abs(x + 0.5f - half) - inner;
                        float py = Mathf.Abs(y + 0.5f - half) - inner;
                        float outsideX = Mathf.Max(px, 0f);
                        float outsideY = Mathf.Max(py, 0f);
                        float distance = Mathf.Sqrt(outsideX * outsideX + outsideY * outsideY) + Mathf.Min(Mathf.Max(px, py), 0f) - radius;
                        float alpha = Mathf.Clamp01(0.5f - distance / aa);
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                _roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                    SpriteMeshType.FullRect, new Vector4(10f, 10f, 10f, 10f));
                _roundedSprite.name = "ImportUiRoundedRect";
                _roundedSprite.hideFlags = HideFlags.HideAndDontSave;
                return _roundedSprite;
            }
        }
    }
}
