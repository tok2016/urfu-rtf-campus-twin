using System;
using System.Linq;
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

    /// <value>Ассет, от которого образован объект.</value>
    public GameObject Asset => throw new System.NotImplementedException();


    /// <value>Показан ли объект на сцене или нет.</value>
    public bool IsActive { get; private set; }

    /// <value>Стабильно ли положение объекта на сцене.</value>
    public bool IsStable { get; private set; }


    /// <value>Компонент трансформации объекта на сцене.</value>
    public ITransformable TransformOnScene { get; private set; }

    public Transform AdditionalTransform { get; private set; }


    [SerializeField] private LayerMask _surfaceLayers;
    [SerializeField] private BoxCollider _collider;
    private Material[] _materials;

    //private void Awake()
    //{
    //    var renderers = GetComponentsInChildren<MeshRenderer>();
    //    _materials = renderers.Select(x => x.material).ToArray();

    //    //Временная мера. Все назначения должны идти через Initialize.
    //    AdditionalTransform = transform.GetChild(0);
    //    var binding = new Binding(AdditionalTransform, transform, AdditionalTransform.GetChild(0), _collider, this, _surfaceLayers);
    //    TransformOnScene = new BindableTransform(transform, this, binding);
    //    ObjectsHierarchy.AddObject(this);
    //}

    /// <summary>
    /// Инициализирует важные компоненты.
    /// </summary>
    /// <param name="collider">Коллайдер объекта. Должен быть того же размера, что и модель объекта.</param>
    /// <param name="transformable">Компонент трансформации на сцене.</param>
    /// <param name="additionalTransform">Дополнительный объект, который может быть использован для трансформации модели.</param>
    public void Initialize(BoxCollider collider, ITransformable transformable, Transform additionalTransform)
    {
        var renderers = GetComponentsInChildren<MeshRenderer>();
        _materials = renderers.Select(x => x.material).ToArray();

        _collider = collider;
        TransformOnScene = transformable;
        AdditionalTransform = additionalTransform;

        ObjectsHierarchy.AddObject(this);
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
        IsStable = TransformOnScene.IsStable;
        ObjectsHierarchy.UpdatePanel(this);
        ChangeLayerInChildren(transform, IsStable ? Constants.Instance.StableLayer : Constants.Instance.UnstableLayer);
    }

    private void ChangeLayerInChildren(Transform parent, int layer)
    {
        foreach(Transform child in parent)
        {
            child.gameObject.layer = layer;
            ChangeLayerInChildren(child, layer);
        }
    }

    /// <summary>
    /// Совершает действия при выборе объекта.
    /// </summary>
    public void OnSelect()
    {
        Selected?.Invoke();
    }
}
