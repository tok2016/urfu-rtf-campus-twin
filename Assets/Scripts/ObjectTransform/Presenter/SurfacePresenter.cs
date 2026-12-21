using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Посредник между меню настройки поверхностей, на которых объект может быть размещён, и привязкой этого объекта.
/// Не включается, если у объекта нет привязки.
/// </summary>
public class SurfacePresenter : TransformPresenter
{
    [SerializeField] private TMP_Dropdown _surfaceDropdown;
    [SerializeField] private SurfaceLayer[] _surfaces;

    private Dictionary<int, int> _layersByIndexBit;

    private int _prevMask = 0;
    private int _indexesSum = 0;

    private Binding _binding;

    private void Awake()
    {
        var layersOptions = new List<TMP_Dropdown.OptionData>();
        _layersByIndexBit = new Dictionary<int, int>();

        for (int i = 0; i < _surfaces.Length; i++)
        {
            layersOptions.Add(new TMP_Dropdown.OptionData(_surfaces[i].Name));
            _layersByIndexBit.Add(1 << i, 1 << _surfaces[i].Layer);
            _indexesSum |= 1 << i;
        }

        _surfaceDropdown.options = layersOptions;
    }

    protected override void Enable(SceneObject selectedObject)
    {
        if (selectedObject.TransformOnScene is BindableTransform bindTransform)
            _binding = bindTransform.Binding;
        else
        {
            Disable();
            return;
        }

        _surfaceDropdown.SetValueWithoutNotify(LayersMaskToIndexMask(_binding.SurfaceLayers));
        _surfaceDropdown.onValueChanged.AddListener(OnLayerSelect);

        _prevMask = _surfaceDropdown.value;

        _binding.SurfaceLayersChnaged += OnLayersChanged;
        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _surfaceDropdown.onValueChanged.RemoveListener(OnLayerSelect);

        if(_binding != null)
            _binding.SurfaceLayersChnaged -= OnLayersChanged;

        _binding = null;
        base.Disable();
    }

    /// <summary>
    /// Обновляет значения дропдауна поверхностей при изменении слоёв поверхностей у привязки. 
    /// </summary>
    /// <param name="surfaceLayers">Новая маска слоёв поверхностей.</param>
    private void OnLayersChanged(LayerMask surfaceLayers)
    {
        _surfaceDropdown.SetValueWithoutNotify(LayersMaskToIndexMask(surfaceLayers));
    }

    /// <summary>
    /// Переназначает привязке слои поверхности при выборе нового слоя.
    /// При множественном выборе дропдаун возвращает маску индексов выбранных вариантов ответов.
    /// Метод переводит маску индексов в маску слоёв поверхностей перед её назначением привязке.
    /// </summary>
    /// <param name="valueMask">Новое значение маски индексов поверхностей.</param>
    private void OnLayerSelect(int valueMask)
    {
        if (_binding == null) return;

        var newLayers = _binding.SurfaceLayers;

        if (valueMask == 0)
        {
            newLayers = 0;
        }
        else if (valueMask == _indexesSum)
        {
            newLayers = 0;
            for (int i = 0; i < _surfaces.Length; i++)
                if (Constants.Instance.DoesHaveTheLayer(valueMask, i))
                    newLayers |= 1 << _surfaces[i].Layer;
        }
        else
        {
            var changed = _prevMask ^ valueMask;
            if (_layersByIndexBit.ContainsKey(changed)) 
            {
                if ((changed & valueMask) != 0)
                    newLayers |= _layersByIndexBit[changed];
                else
                    newLayers &= ~_layersByIndexBit[changed];
            }
        }

        var command = new SurfaceCommand(_binding, newLayers);
        CommandBuffer.ExecuteCommand(command);

        _prevMask = valueMask;
    }

    /// <summary>
    /// Переводит маску слоёв в маску индексов вариантов ответов дропдауна.
    /// </summary>
    /// <param name="surfaceMask">Маска слоёв поверхностей.</param>
    /// <returns>Маска индексов вариантов ответа.</returns>
    private int LayersMaskToIndexMask(LayerMask surfaceMask)
    {
        var indexMask = 0;

        for(int i = 0; i < _surfaces.Length; i++)
        {
            if(Constants.Instance.DoesHaveTheLayer(surfaceMask, _surfaces[i].Layer))
                indexMask |= 1 << i;
        }

        return indexMask;
    }
}
