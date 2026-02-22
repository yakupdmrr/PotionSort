using System;
using UnityEngine;

namespace PotionSort.Data
{
    [Serializable]
    public struct PotionColorData
    {
        public int colorIndex;
        public Color color;

        public PotionColorData(int colorIndex, Color color)
        {
            this.colorIndex = colorIndex;
            this.color = color;
        }

        public static readonly PotionColorData Empty = new PotionColorData(-1, Color.clear);

        public bool IsEmpty => colorIndex < 0;

        public override bool Equals(object obj)
        {
            if (obj is PotionColorData other)
                return colorIndex == other.colorIndex;
            return false;
        }

        public override int GetHashCode() => colorIndex.GetHashCode();

        public static bool operator ==(PotionColorData a, PotionColorData b) => a.colorIndex == b.colorIndex;
        public static bool operator !=(PotionColorData a, PotionColorData b) => a.colorIndex != b.colorIndex;
    }
}
