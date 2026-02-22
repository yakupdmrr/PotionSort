using System.Collections.Generic;
using PotionSort.Core;
using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Aktarma mekaniği. Şişeler arası renk aktarımını yönetir.
    /// Undo desteği ile son hamleyi geri alma imkanı sunar.
    /// </summary>
    public class PourController : MonoBehaviour
    {
        private Vial selectedVial;
        private List<MoveRecord> moveHistory = new List<MoveRecord>();

        private struct MoveRecord
        {
            public Vial source;
            public Vial target;
            public int colorIndex;
            public int count;
        }

        private void OnEnable()
        {
            EventBus.OnVialSelected += HandleVialSelected;
            EventBus.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            EventBus.OnVialSelected -= HandleVialSelected;
            EventBus.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void HandleLevelLoaded(int levelIndex)
        {
            selectedVial = null;
            moveHistory.Clear();
        }

        private void HandleVialSelected(Vial vial)
        {
            if (selectedVial == null)
            {
                // İlk seçim: kaynak şişe
                if (vial.IsEmpty) return; // Boş şişe seçilemez

                selectedVial = vial;
                vial.SetSelected(true);
            }
            else if (selectedVial == vial)
            {
                // Aynı şişeye tıklama: seçimi iptal et
                selectedVial.SetSelected(false);
                selectedVial = null;
            }
            else
            {
                // İkinci seçim: hedef şişe, aktarma dene
                TryPour(selectedVial, vial);
                selectedVial.SetSelected(false);
                selectedVial = null;
            }
        }

        /// <summary>
        /// Kaynak şişeden hedef şişeye aktarma yapar.
        /// Kurallar:
        /// - Hedef boşsa her zaman aktarılabilir
        /// - Hedef doluysa aktarılamaz
        /// - Hedefin en üst rengi kaynak ile aynıysa aktarılabilir
        /// </summary>
        private void TryPour(Vial source, Vial target)
        {
            if (source.IsEmpty) return;
            if (target.IsFull) return;

            int sourceTopColor = source.TopColor;

            // Hedef boş değilse, üst renk eşleşmeli
            if (!target.IsEmpty && target.TopColor != sourceTopColor) return;

            // Kaç katman aktarılabilir?
            int sourceTopCount = source.TopColorCount;
            int targetFreeSpace = target.FreeSpace;
            int pourCount = Mathf.Min(sourceTopCount, targetFreeSpace);

            if (pourCount <= 0) return;

            EventBus.TriggerPourStarted();

            // Hamleyi kaydet (undo için)
            moveHistory.Add(new MoveRecord
            {
                source = source,
                target = target,
                colorIndex = sourceTopColor,
                count = pourCount
            });

            // Aktarım
            for (int i = 0; i < pourCount; i++)
            {
                source.Pop();
                target.Push(sourceTopColor);
            }

            EventBus.TriggerPourComplete();
        }

        /// <summary>
        /// Son hamleyi geri alır.
        /// </summary>
        public void Undo()
        {
            if (moveHistory.Count == 0) return;

            // Seçimi temizle
            if (selectedVial != null)
            {
                selectedVial.SetSelected(false);
                selectedVial = null;
            }

            var lastMove = moveHistory[moveHistory.Count - 1];
            moveHistory.RemoveAt(moveHistory.Count - 1);

            // Tersine aktarım
            for (int i = 0; i < lastMove.count; i++)
            {
                lastMove.target.Pop();
                lastMove.source.Push(lastMove.colorIndex);
            }

            EventBus.TriggerMoveUndone();
        }

        public bool HasMoves => moveHistory.Count > 0;
    }
}
