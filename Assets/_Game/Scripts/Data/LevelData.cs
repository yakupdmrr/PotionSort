using System.Collections.Generic;
using PotionSort.ScriptableObjects;
using UnityEngine;

namespace PotionSort.Data
{
    /// <summary>
    /// Runtime seviye verisi. LevelDataSO'dan yüklenir ve oyun sırasında kullanılır.
    /// </summary>
    public class LevelData
    {
        public int LevelNumber { get; private set; }
        public int TotalVials { get; private set; }
        public int EmptyVials { get; private set; }
        public int ColorCount { get; private set; }
        public List<List<int>> VialColorStacks { get; private set; }

        public static LevelData FromScriptableObject(LevelDataSO so)
        {
            var data = new LevelData
            {
                LevelNumber = so.levelNumber,
                TotalVials = so.totalVials,
                EmptyVials = so.emptyVials,
                ColorCount = so.colorCount,
                VialColorStacks = new List<List<int>>()
            };

            foreach (var setup in so.vialSetups)
            {
                data.VialColorStacks.Add(new List<int>(setup.colorIndices));
            }

            return data;
        }
    }
}
