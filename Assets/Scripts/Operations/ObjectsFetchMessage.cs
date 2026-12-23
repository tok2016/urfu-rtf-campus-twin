using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ObjectsFetchMessage : MonoBehaviour
{
    [SerializeField] private float _messageTime;

    [Header("Error message")]
    [SerializeField] private GameObject _errorMessage;
    [SerializeField] private TMP_Text _errorMessageText;
    private Coroutine _errorCoroutine;


    [Header("Loading message")]
    [SerializeField] private GameObject _loadingMessage;
    [SerializeField] private TMP_Text _loadingMessageText;
    public event Action LoadingStarted;
    public event Action Loaded;
    public bool IsLoading { get; private set; }


    [Header("Success message")]
    [SerializeField] private GameObject _successMessage;
    [SerializeField] private TMP_Text _successMessageText;
    private Coroutine _successCoroutine;

    public void ShowError(string message)
    {
        if (_errorCoroutine != null)
        {
            StopCoroutine(_errorCoroutine);
            _errorCoroutine = null;
        }

        _errorMessageText.text = message;
        _errorMessage.SetActive(true);

        _errorCoroutine = StartCoroutine(HideError());
    }

    private IEnumerator HideError()
    {
        yield return new WaitForSeconds(_messageTime);
        _errorMessage.SetActive(false);
        _errorCoroutine = null;
    }


    public void ShowSuccess(string message)
    {
        if (_successCoroutine != null)
        {
            StopCoroutine(_successCoroutine);
            _successCoroutine = null;
        }

        _successMessageText.text = message;
        _successMessage.SetActive(true);

        _successCoroutine = StartCoroutine(HideSuccess());
    }

    private IEnumerator HideSuccess()
    {
        yield return new WaitForSeconds(_messageTime);
        _successMessage.SetActive(false);
        _successCoroutine = null;
    }

    public void ShowLoading(string message)
    {
        IsLoading = true;

        _loadingMessageText.text = message;
        _loadingMessage.SetActive(true);

        LoadingStarted?.Invoke();
    }

    public void HideLoading()
    {
        _loadingMessage.SetActive(false);
        IsLoading = false;

        Loaded?.Invoke();
    }
}
