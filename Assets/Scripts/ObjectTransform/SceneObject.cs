using System;
using System.Linq;
using UnityEngine;

public class SceneObject : MonoBehaviour
{
    public event Action Enabled, Disabled, Selected;
    public event Action<string> NameChanged;

    public string Name 
    { 
        get => gameObject.name; 
        set
        {
            gameObject.name = value;
            NameChanged?.Invoke(value);
        } 
    }
    public GameObject Asset => throw new System.NotImplementedException();


    public bool IsActive { get; private set; }
    public bool IsStable { get; private set; }
    

    public ITransformable Transform { get; private set; }


    [SerializeField] private LayerMask _surfaceLayers;
    [SerializeField] private BoxCollider _collider;
    private Material[] _materials;

    private void Awake()
    {
        var renderers = GetComponentsInChildren<MeshRenderer>();
        _materials = renderers.Select(x => x.material).ToArray();

        var bindingTransform = transform.GetChild(0);
        var binding = new Binding(bindingTransform, transform, bindingTransform.GetChild(0), _collider, this, _surfaceLayers);
        Transform = new BindableTransform(transform, this, binding);
    }

    public void Initialize(BoxCollider collider, ITransformable transformable)
    {
        _collider = collider;
        Transform = transformable;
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

    public void Delete()
    {
        IsActive = false;
        gameObject.SetActive(false);
    }

    public void Destroy()
    {
        try
        {
            Destroy(gameObject);
        }
        catch
        {
            Debug.Log("Object has already been destroyed");
        }
    }

    public void Recover()
    {
        IsActive = true;
        gameObject.SetActive(true);
    }

    public void CheckStability()
    {
        IsStable = Transform.IsStable;
        foreach(var material in _materials)
            material.SetColor("_EmissionColor", IsStable ? Color.black : Constants.Instance.ObjectWarningHighlight);
    }

    public void Select()
    {
        Selected?.Invoke();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(_collider.bounds.center, _collider.bounds.size);
    }
}
