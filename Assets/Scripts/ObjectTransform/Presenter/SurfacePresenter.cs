using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SurfacePresenter : TransformPresenter
{
    [SerializeField] private TMP_Dropdown _surfaceDropdown;
    [SerializeField] private SurfaceLayer[] _surfaces;

    private Dictionary<int, int> _layersByIndexBit;

    private int _prevMask = 0;
    private int _indexesSum = 0;

    private bool _autoSelect = false;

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

    protected override void Enable(ITransformable selectedObject)
    {
        if (selectedObject.ObjectToDrag == null) return;

        base.Enable(selectedObject);

        _surfaceDropdown.value = LayersMaskToIndexMask(_transformable.ObjectToDrag.SurfaceLayers);
        _surfaceDropdown.onValueChanged.AddListener(OnLayerSelect);

        _prevMask = _surfaceDropdown.value;
    }

    protected override void Disable()
    {
        if (_transformable?.ObjectToDrag == null) return;

        base.Disable();

        _surfaceDropdown.onValueChanged.RemoveListener(OnLayerSelect);
    }

    private void OnLayerSelect(int valueMask)
    {
        if (_transformable?.ObjectToDrag == null || _autoSelect)
        {
            _prevMask = valueMask;
            _autoSelect = false;
            return;
        }

        var newLayers = _transformable.ObjectToDrag.SurfaceLayers;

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

        var command = new SurfaceCommand(_transformable.ObjectToDrag, newLayers);
        command.Executed += UpdateSurfaceValue;
        command.Undone += UpdateSurfaceValue;

        CommandBuffer.ExecuteCommand(command);

        _prevMask = valueMask;
    }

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

    private void UpdateSurfaceValue()
    {
        if (_transformable.ObjectToDrag != null) 
        {
            _autoSelect = true;
            _surfaceDropdown.value = LayersMaskToIndexMask(_transformable.ObjectToDrag.SurfaceLayers);
        }
    }
}
