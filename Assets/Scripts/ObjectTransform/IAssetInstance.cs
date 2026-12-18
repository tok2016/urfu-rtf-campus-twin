using UnityEngine;

public interface IAssetInstance
{
    public string Name { get; set; }
    public GameObject Asset { get; }
    public ITransformable2 Transformable { get; }
    public bool IsActive { get; }
    public void Delete();
    public void Recover();
    public void Destroy();
}
