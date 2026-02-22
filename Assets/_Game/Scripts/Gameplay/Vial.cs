using System.Collections.Generic;
using PotionSort.Core;
using PotionSort.Data;
using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Şişe (Vial) davranışı. Renkleri stack olarak tutar.
    /// Her şişe maksimum 4 katman sıvı alabilir.
    /// </summary>
    public class Vial : MonoBehaviour
    {
        public const int MaxCapacity = 4;

        private List<int> colorStack = new List<int>(); // alttan üste renk index'leri
        private PotionLiquid potionLiquid;
        private bool isSelected;

        [SerializeField] private SpriteRenderer selectionIndicator;
        [SerializeField] private SpriteRenderer glassRenderer;

        public int Count => colorStack.Count;
        public bool IsFull => colorStack.Count >= MaxCapacity;
        public bool IsEmpty => colorStack.Count == 0;

        /// <summary>
        /// Şişe tamamlanmış mı? (Dolu ve tüm renkler aynı)
        /// </summary>
        public bool IsComplete
        {
            get
            {
                if (colorStack.Count != MaxCapacity) return false;
                int first = colorStack[0];
                for (int i = 1; i < colorStack.Count; i++)
                {
                    if (colorStack[i] != first) return false;
                }
                return true;
            }
        }

        /// <summary>
        /// En üstteki renk index'i. Boşsa -1 döner.
        /// </summary>
        public int TopColor => colorStack.Count > 0 ? colorStack[colorStack.Count - 1] : -1;

        /// <summary>
        /// En üstten itibaren aynı renkteki katman sayısı.
        /// </summary>
        public int TopColorCount
        {
            get
            {
                if (IsEmpty) return 0;
                int topColor = TopColor;
                int count = 0;
                for (int i = colorStack.Count - 1; i >= 0; i--)
                {
                    if (colorStack[i] == topColor) count++;
                    else break;
                }
                return count;
            }
        }

        public int FreeSpace => MaxCapacity - colorStack.Count;

        public List<int> GetColors() => new List<int>(colorStack);

        private void Awake()
        {
            potionLiquid = GetComponentInChildren<PotionLiquid>();
        }

        /// <summary>
        /// Şişeyi başlangıç renkleriyle doldurur.
        /// </summary>
        public void Initialize(List<int> colors)
        {
            colorStack = new List<int>(colors);
            UpdateVisuals();
        }

        /// <summary>
        /// Üste renk ekler.
        /// </summary>
        public void Push(int colorIndex)
        {
            if (IsFull)
            {
                Debug.LogWarning("[Vial] Şişe dolu, renk eklenemez!");
                return;
            }
            colorStack.Add(colorIndex);
            UpdateVisuals();
        }

        /// <summary>
        /// Üstten renk çıkarır.
        /// </summary>
        public int Pop()
        {
            if (IsEmpty)
            {
                Debug.LogWarning("[Vial] Şişe boş, renk çıkarılamaz!");
                return -1;
            }
            int lastIndex = colorStack.Count - 1;
            int color = colorStack[lastIndex];
            colorStack.RemoveAt(lastIndex);
            UpdateVisuals();
            return color;
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            if (selectionIndicator != null)
            {
                selectionIndicator.enabled = selected;
            }

            // Seçim animasyonu: hafif yukarı kaldır
            Vector3 pos = transform.localPosition;
            pos.y = selected ? 0.3f : 0f;
            transform.localPosition = pos;
        }

        private void UpdateVisuals()
        {
            if (potionLiquid != null)
            {
                potionLiquid.UpdateDisplay(colorStack);
            }
        }

        private void OnMouseDown()
        {
            EventBus.TriggerVialSelected(this);
        }
    }
}
