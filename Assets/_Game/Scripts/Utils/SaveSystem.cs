using System.IO;
using UnityEngine;

namespace PotionSort.Utils
{
    /// <summary>
    /// JSON tabanlı kayıt sistemi. Genel amaçlı veri kaydetme/yükleme.
    /// </summary>
    public static class SaveSystem
    {
        private static string GetPath(string fileName)
        {
            return Path.Combine(Application.persistentDataPath, fileName + ".json");
        }

        public static void Save<T>(string fileName, T data)
        {
            string json = JsonUtility.ToJson(data, true);
            string path = GetPath(fileName);
            File.WriteAllText(path, json);
            Debug.Log($"[SaveSystem] Kaydedildi: {path}");
        }

        public static T Load<T>(string fileName) where T : new()
        {
            string path = GetPath(fileName);
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<T>(json);
            }
            Debug.Log($"[SaveSystem] Dosya bulunamadı, yeni oluşturuluyor: {path}");
            return new T();
        }

        public static bool Exists(string fileName)
        {
            return File.Exists(GetPath(fileName));
        }

        public static void Delete(string fileName)
        {
            string path = GetPath(fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
