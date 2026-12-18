using System;
using UnityEngine;

public interface ISceneObject
{
    public event Action Enabled, Disabled, Selected;
    public event Action<string> NameChanged;

    public string Name { get; set; }
    public GameObject Asset { get; }


    public bool IsActive { get; }
    public bool IsStable { get; }


    public ITransformable Transform { get; }


    public void Delete();

    public void Destroy();

    public void Recover();


    public void CheckStability();
    public void Select();
}
