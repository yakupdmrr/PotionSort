using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Şişe pozisyonu. Grid layout içinde şişelerin yerleşimini yönetir.
    /// </summary>
    public class VialSlot : MonoBehaviour
    {
        [SerializeField] private int slotIndex;
        private Vial currentVial;

        public int SlotIndex => slotIndex;
        public Vial CurrentVial => currentVial;
        public bool IsOccupied => currentVial != null;

        public void SetVial(Vial vial)
        {
            currentVial = vial;
            if (vial != null)
            {
                vial.transform.SetParent(transform);
                vial.transform.localPosition = Vector3.zero;
            }
        }

        public void ClearSlot()
        {
            currentVial = null;
        }

        /// <summary>
        /// Şişeleri yatay olarak eşit aralıklı yerleştirir.
        /// </summary>
        public static Vector3 CalculatePosition(int index, int totalVials, float spacing = 1.5f)
        {
            float totalWidth = (totalVials - 1) * spacing;
            float startX = -totalWidth / 2f;

            // 7'den fazla şişe varsa 2 sıraya böl
            if (totalVials > 6)
            {
                int topRow = (totalVials + 1) / 2;
                int bottomRow = totalVials - topRow;

                if (index < topRow)
                {
                    float rowWidth = (topRow - 1) * spacing;
                    return new Vector3(-rowWidth / 2f + index * spacing, 1f, 0f);
                }
                else
                {
                    int bottomIndex = index - topRow;
                    float rowWidth = (bottomRow - 1) * spacing;
                    return new Vector3(-rowWidth / 2f + bottomIndex * spacing, -1.5f, 0f);
                }
            }

            return new Vector3(startX + index * spacing, 0f, 0f);
        }
    }
}
