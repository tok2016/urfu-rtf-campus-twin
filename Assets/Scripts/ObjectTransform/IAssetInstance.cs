using UnityEngine;

public interface IAssetInstance
{
    public string Name { get; set; }
    public GameObject Asset { get; }
}
