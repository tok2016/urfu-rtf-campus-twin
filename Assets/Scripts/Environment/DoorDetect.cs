using UnityEngine;
using UnityEngine.InputSystem;

public class DoorDetect : MonoBehaviour
{
    [SerializeField] private GameObject _massage;
    [SerializeField] private InputActionReference _openAction;

    private Door _door;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Door"))
        {
            var door = other.GetComponent<Door>();
            if(door && !door.Opened)
            {
                _door = door;

                if(_massage)
                    _massage.SetActive(true);

                _openAction.action.performed += OpenTheDoor;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Door"))
        {
            Close();
        }
    }

    private void OpenTheDoor(InputAction.CallbackContext context)
    {
        if (_door)
        {
            _door.Open();
            Close();
        }
    }

    private void Close()
    {
        if (_massage)
            _massage.SetActive(false);
        _openAction.action.performed -= OpenTheDoor;
    }
}
