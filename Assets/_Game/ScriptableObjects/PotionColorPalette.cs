using UnityEngine;

namespace PotionSort.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PotionColorPalette", menuName = "PotionSort/Potion Color Palette")]
    public class PotionColorPalette : ScriptableObject
    {
        [Tooltip("İksir renkleri. Index sırası LevelDataSO'daki colorIndices ile eşleşir.")]
        public Color[] colors = new Color[]
        {
            new Color(0.9f, 0.2f, 0.2f), // 0: Kırmızı
            new Color(0.2f, 0.5f, 0.9f), // 1: Mavi
            new Color(0.2f, 0.8f, 0.3f), // 2: Yeşil
            new Color(0.95f, 0.85f, 0.1f), // 3: Sarı
            new Color(0.7f, 0.2f, 0.9f), // 4: Mor
            new Color(1f, 0.5f, 0.1f),   // 5: Turuncu
        };

        public Color GetColor(int index)
        {
            if (index < 0 || index >= colors.Length)
            {
                Debug.LogWarning($"[PotionColorPalette] Geçersiz renk index: {index}");
                return Color.white;
            }
            return colors[index];
        }
    }
}
