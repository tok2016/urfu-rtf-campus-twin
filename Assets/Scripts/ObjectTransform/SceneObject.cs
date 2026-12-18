using System;
using System.Linq;
using UnityEngine;

public class SceneObject : MonoBehaviour
{
    public event Action Enabled, Disabled;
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
    

    public SceneTransform Transform { get; private set; }
    public Binding Binding { get; private set; }


    [SerializeField] private LayerMask _surfaceLayers;
    [SerializeField] private BoxCollider _collider;
    private Material[] _materials;

    private void Awake()
    {
        var renderers = GetComponentsInChildren<MeshRenderer>();
        _materials = renderers.Select(x => x.material).ToArray();

        var bindingTransform = transform.GetChild(0);
        Binding = new Binding(bindingTransform, transform, bindingTransform.GetChild(0), _collider, this);
        Transform = new SceneTransform(transform, this, Binding);

        Binding.SurfaceLayers = _surfaceLayers;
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

    public void CheckStability(bool checkBinding = true)
    {
        IsStable = Binding.IsStable(checkBinding);
        foreach(var material in _materials)
            material.SetColor("_EmissionColor", IsStable ? Color.black : Constants.Instance.ObjectWarningHighlight);
    }
}
