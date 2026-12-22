using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RuntimeModelImport
{
    /// <summary>Сохранённый локально ассет: папка, файл модели и настройки.</summary>
    public sealed class SavedAsset
    {
        public string Directory;
        public string ModelPath;
        public AssetSettings Settings;
    }

    /// <summary>Локальное хранение настроек ассета рядом с файлом модели.</summary>
    public static class AssetStorage
    {
        public const string SettingsFileName = "settings.json";

        public static string GetSettingsPath(string assetDirectory) =>
            Path.Combine(assetDirectory, SettingsFileName);

        public static void SaveSettings(string assetDirectory, AssetSettings settings)
        {
            Directory.CreateDirectory(assetDirectory);
            File.WriteAllText(GetSettingsPath(assetDirectory), JsonUtility.ToJson(settings, true));
        }

        public static bool TryLoadSettings(string assetDirectory, out AssetSettings settings)
        {
            settings = null;
            string path = GetSettingsPath(assetDirectory);
            if (!File.Exists(path))
                return false;

            try
            {
                settings = JsonUtility.FromJson<AssetSettings>(File.ReadAllText(path));
                return settings != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[{nameof(AssetStorage)}] не удалось прочитать {path}: {exception.Message}");
                return false;
            }
        }

        /// <summary>Сканирует папку локальной библиотеки и возвращает сохранённые ассеты.</summary>
        public static List<SavedAsset> LoadLibrary()
        {
            var result = new List<SavedAsset>();
            string root = ModelStorage.RootFolder;
            if (!Directory.Exists(root))
                return result;

            string[] directories = Directory.GetDirectories(root);
            Array.Sort(directories, StringComparer.OrdinalIgnoreCase);

            foreach (string directory in directories)
            {
                if (!TryLoadSettings(directory, out AssetSettings settings))
                    continue;

                string modelPath = FindModelPath(directory, settings);
                if (string.IsNullOrEmpty(modelPath))
                    continue;

                result.Add(new SavedAsset
                {
                    Directory = directory,
                    ModelPath = modelPath,
                    Settings = settings
                });
            }

            return result;
        }

        public static string FindModelPath(string assetDirectory, AssetSettings settings)
        {
            if (settings != null && !string.IsNullOrWhiteSpace(settings.modelFile))
            {
                string candidate = Path.Combine(assetDirectory, settings.modelFile);
                if (File.Exists(candidate))
                    return candidate;
            }

            if (!Directory.Exists(assetDirectory))
                return null;

            string[] files = Directory.GetFiles(assetDirectory);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);

            string fallback = null;
            foreach (string file in files)
            {
                switch (Path.GetExtension(file).ToLowerInvariant())
                {
                    case ".glb":
                        return file;
                    case ".gltf":
                    case ".obj":
                        if (fallback == null)
                            fallback = file;
                        break;
                }
            }

            return fallback;
        }
    }
}
