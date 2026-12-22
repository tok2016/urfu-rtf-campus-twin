
using System;
using TMPro;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginSystem : MonoBehaviour
{
    public TextMeshProUGUI ErrorText;

    [SerializeField] private UserDatabase userDatabase;
    [SerializeField] private string enteredUsername;
    [SerializeField] private string enteredPassword;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject loginMenu;

    private void Awake()
    {
        LoadUserDatabase();
    }

    private void LoadUserDatabase()
    {
        // Проверяем и загружаем JSON в ScriptableObject
        bool loaded = UserDatabaseStorage.Load(userDatabase);

        if (loaded)
        {
            Debug.Log("Пользователи успешно загружены из JSON.");
            Debug.Log("Количество пользователей: " + userDatabase.users.Count);
        }
        else
        {
            Debug.LogWarning("JSON не найден или не удалось загрузить данные.");
            Debug.Log("Используются данные из ScriptableObject.");

            // Создаём JSON на основе существующей базы,
            // если файл ещё не существует.
            UserDatabaseStorage.Save(userDatabase);
        }

        // Выводим загруженных пользователей в Console
        foreach (var user in userDatabase.users)
        {
            Debug.Log($"Login: {user.username}, Role: {user.role}");
        }
    }

    public void CheckLogin()
    {
        ErrorText.gameObject.SetActive(false);

        if (string.IsNullOrWhiteSpace(enteredUsername) ||
            string.IsNullOrEmpty(enteredPassword))
        {
            ShowError();
            return;
        }

        bool isLoggedIn = false;
        UserRole userRole = UserRole.Regular;

        // Проверяем данные из загруженного UserDatabase
        foreach (var user in userDatabase.users)
        {
            if (user.username == enteredUsername.Trim() &&
                user.password == enteredPassword)
            {
                isLoggedIn = true;
                userRole = user.role;
                break;
            }
        }

        if (isLoggedIn)
        {
           /* if (userRole == UserRole.Admin)
            {
                SceneManager.LoadScene("AdminTestScene");
            }
            else
            {
                SceneManager.LoadScene("MovementTest");
            }*/
            playerController.setRole(userRole);
            loginMenu.SetActive(false);
        }
        else
        {
            ShowError();
        }
    }

    public void SetUsername(string username)
    {
        enteredUsername = username;
    }

    public void SetPassword(string password)
    {
        enteredPassword = password;
    }

    public void ShowError()
    {
        ErrorText.gameObject.SetActive(true);
    }
}
