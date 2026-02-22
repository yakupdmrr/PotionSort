using System;
using System.Collections.Generic;
using UnityEngine;

namespace PotionSort.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Level_", menuName = "PotionSort/Level Data")]
    public class LevelDataSO : ScriptableObject
    {
        public int levelNumber;
        public int totalVials;
        public int emptyVials;
        public int colorCount;
        public List<VialSetup> vialSetups = new List<VialSetup>();
    }

    [Serializable]
    public class VialSetup
    {
        [Tooltip("Şişedeki renkler (alttan üste). Boş şişe için listeyi boş bırakın.")]
        public List<int> colorIndices = new List<int>();
    }
}
