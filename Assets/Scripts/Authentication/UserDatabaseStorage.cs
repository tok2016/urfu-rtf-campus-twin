
using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

public static class UserDatabaseStorage
{
    [Serializable]
    private class DatabaseData
    {
        public List<UserDatabase.User> users;
    }

    // Единый путь для всех скриптов
    public static string FilePath =>
        Path.Combine(Application.persistentDataPath, "UserDatabase.json");

    public static void Save(UserDatabase database)
    {
        DatabaseData data = new DatabaseData
        {
            users = database.users
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);

        Debug.Log("База сохранена: " + FilePath);
    }

    public static bool Load(UserDatabase database)
    {
        if (!File.Exists(FilePath))
        {
            Debug.LogWarning("JSON-файл не найден: " + FilePath);
            return false;
        }

        try
        {
            string json = File.ReadAllText(FilePath);

            DatabaseData data =
                JsonUtility.FromJson<DatabaseData>(json);

            if (data == null || data.users == null)
            {
                Debug.LogError("Не удалось прочитать пользователей из JSON.");
                return false;
            }

            database.users.Clear();
            database.users.AddRange(data.users);

            Debug.Log("Загружено пользователей из JSON: " +
                      database.users.Count);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Ошибка загрузки JSON: " + e.Message);
            return false;
        }
    }
}