using UnityEngine;

public class Door : MonoBehaviour
{
    private Transform _anchor;
    public bool Opened { get; private set; } = false;

    private void Start()
    {
        var anchor = new GameObject(gameObject.name);
        anchor.transform.SetParent(transform, false);
        anchor.transform.localPosition = Vector3.zero;

        anchor.transform.SetParent(transform.parent, true);
        transform.SetParent(anchor.transform, true);

        _anchor = anchor.transform;
    }

    public void Open()
    {
        _anchor.Rotate(new Vector3(0, -90, 0), Space.Self);
        Opened = true;
    }
}
