using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.IO;
using System.Linq;
using System;

public class RegisterNewUser : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Dropdown roleDropdown;

    [SerializeField] private UserDatabase userDatabase;
    [SerializeField] private UserListManager userListManager;

    public void RegisterUser()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        // Проверка заполнения полей
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrEmpty(password))
        {
            Debug.LogWarning("Заполните логин и пароль!");
            return;
        }

        // Проверка на существующего пользователя
        foreach (var user in userDatabase.users)
        {
            if (string.Equals(
                user.username,
                username,
                StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning(
                    "Пользователь с таким логином уже существует!"
                );
                return;
            }
        }

        // Проверка корректности выбранной роли
        if (roleDropdown.value < 0 ||
            roleDropdown.value >= Enum.GetValues(typeof(UserRole)).Length)
        {
            Debug.LogWarning("Выбрана некорректная роль!");
            return;
        }

        // Получение роли из Dropdown
        UserRole newRole = (UserRole)roleDropdown.value;

        // Создание пользователя
        UserDatabase.User newUser = new UserDatabase.User
        {
            username = username,
            password = password,
            role = newRole
        };

        // Добавление пользователя
        userDatabase.users.Add(newUser);

        // Сохранение в JSON
        UserDatabaseStorage.Save(userDatabase);

        // Обновление списка пользователей
        if (userListManager != null)
        {
            userListManager.UpdateUserList();
        }

        // Очистка полей
        usernameInput.text = "";
        passwordInput.text = "";

        Debug.Log("Пользователь " + username + " успешно зарегистрирован!");
    }
}