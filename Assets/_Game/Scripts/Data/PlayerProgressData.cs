using UnityEngine;

namespace PotionSort.Data
{
    /// <summary>
    /// Oyuncu ilerleme verisi. PlayerPrefs ile kaydedilir/yüklenir.
    /// </summary>
    [System.Serializable]
    public class PlayerProgressData
    {
        private const string SaveKey = "PlayerProgress";

        public int currentLevel;

        public PlayerProgressData()
        {
            currentLevel = 0;
        }

        public void Save()
        {
            string json = JsonUtility.ToJson(this);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public static PlayerProgressData Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                return JsonUtility.FromJson<PlayerProgressData>(json);
            }
            return new PlayerProgressData();
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(SaveKey);
        }
    }
}
