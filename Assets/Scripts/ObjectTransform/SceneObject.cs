using System;
using UnityEngine;

/// <summary>
/// Объект на сцене редактора. Анаог GameObject в Unity.
/// </summary>
public class SceneObject : MonoBehaviour
{
    public event Action Enabled, Disabled, Selected;
    public event Action<string> NameChanged;


    /// <value>Название объекта на сцене.</value>
    public string Name 
    { 
        get => gameObject.name; 
        set
        {
            gameObject.name = value;
            ObjectsHierarchy.UpdatePanel(this);
            NameChanged?.Invoke(value);
        } 
    }


    private string _modelPath;
    public string ModelPath
    {
        get => _modelPath;
        set
        {
            _modelPath = value;
        }
    }

    /// <value>Показан ли объект на сцене или нет.</value>
    public bool IsActive { get; private set; }

    /// <value>Стабильно ли положение объекта на сцене.</value>
    public bool IsStable { get; private set; }


    /// <value>Компонент трансформации объекта на сцене.</value>
    public ITransformable TransformOnScene { get; private set; }


    private Transform _additionalTransform;
    public Transform AdditionalTransform => _additionalTransform;


    private Vector3 _shift = Vector3.zero;
    public Vector3 ModelShift => _shift;


    private string _builtInName = "";
    public string BuiltInName
    {
        get => _builtInName;
        set
        {
            _builtInName = value;
        }
    }


    [SerializeField] private LayerMask _surfaceLayers;
    [SerializeField] private BoxCollider _collider;
    public BoxCollider Collider => _collider;

    private void Awake()
    {
        //Временная мера. Все назначения должны идти через Initialize.
        _additionalTransform = transform.GetChild(0);
        var binding = new Binding(AdditionalTransform, transform, AdditionalTransform.GetChild(0), _collider, this, _surfaceLayers);
        TransformOnScene = new BindableTransform(transform, this, binding);
        ObjectsHierarchy.AddObject(this);
    }

    /// <summary>
    /// Инициализирует важные компоненты.
    /// </summary>
    /// <param name="collider">Коллайдер объекта. Должен быть того же размера, что и модель объекта.</param>
    /// <param name="transformable">Компонент трансформации на сцене.</param>
    /// <param name="additionalTransform">Дополнительный объект, который может быть использован для трансформации модели.</param>
    /// <param name="asset">Ассет объекта.</param>
    public void Initialize(BoxCollider collider, ITransformable transformable, Transform additionalTransform, string modelPath)
    {
        _collider = collider;
        TransformOnScene = transformable;
        _additionalTransform = additionalTransform;
        _modelPath = modelPath;

        ObjectsHierarchy.AddObject(this);
    }

    
    public void Initialize(BoxCollider collider, LayerMask surfaceLayers, Vector3 shift, string modelPath)
    {
        _collider = collider;
        _modelPath = modelPath;
        _surfaceLayers = surfaceLayers;
        _shift = shift;
    }


    private void OnEnable()
    {
        Enabled?.Invoke();
    }

    private void OnDisable()
    {
        Disabled?.Invoke();
    }

    private void OnDestroy()
    {
        Enabled = null;
        Disabled = null;
    }

    /// <summary>
    /// Удаляет объект со сцены, отключая его.
    /// </summary>
    public void Delete()
    {
        IsActive = false;
        gameObject.SetActive(false);
        ObjectsHierarchy.RemoveObject(this);
    }

    /// <summary>
    /// Полностью удаляет объект со сцены без возможности восстановления.
    /// </summary>
    public void Destroy()
    {
        try
        {
            ObjectsHierarchy.RemoveObject(this);
            Destroy(gameObject);
        }
        catch
        {
            Debug.Log("Object has already been destroyed");
        }
    }

    /// <summary>
    /// Восстанавливает объект на сцене, включая его.
    /// </summary>
    public void Recover()
    {
        IsActive = true;
        gameObject.SetActive(true);
        ObjectsHierarchy.AddObject(this);
    }

    /// <summary>
    /// Проверяет стабильность положения объекта на сцене.
    /// Сохранение невозможно, пока положение нестабильно.
    /// Стабильность объекта определяет трансформация.
    /// </summary>
    public void CheckStability()
    {
        if (ObjectLoader.Editor)
        {
            IsStable = TransformOnScene.IsStable;
            ObjectsHierarchy.UpdatePanel(this);
            ChangeChildrenLayer(transform, IsStable ? Constants.Instance.StableLayer : Constants.Instance.UnstableLayer);
        }
    }

    private void ChangeChildrenLayer(Transform parent, int layer)
    {
        parent.gameObject.layer = layer;
        foreach (Transform child in parent)
            ChangeChildrenLayer(child, layer);
    }

    /// <summary>
    /// Совершает действия при выборе объекта.
    /// </summary>
    public void OnSelect()
    {
        Selected?.Invoke();
    }

    private void OnDrawGizmos()
    {
        if (_collider && AdditionalTransform) 
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(new Vector3(-16.69f, 0.37f, -6.09f), -transform.up);
        }
    }
}
