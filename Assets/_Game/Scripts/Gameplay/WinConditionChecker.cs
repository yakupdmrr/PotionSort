using System.Collections.Generic;
using PotionSort.Core;
using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Kazanma koşulu kontrolü.
    /// Tüm şişeler ya tamamlanmış (tek renk, dolu) ya da boş olmalı.
    /// </summary>
    public class WinConditionChecker : MonoBehaviour
    {
        private List<Vial> vials;

        private void OnEnable()
        {
            EventBus.OnPourComplete += CheckWinCondition;
        }

        private void OnDisable()
        {
            EventBus.OnPourComplete -= CheckWinCondition;
        }

        public void SetVials(List<Vial> vialList)
        {
            vials = vialList;
        }

        private void CheckWinCondition()
        {
            if (vials == null || vials.Count == 0) return;

            foreach (var vial in vials)
            {
                // Her şişe ya tamamlanmış ya da boş olmalı
                if (!vial.IsEmpty && !vial.IsComplete)
                {
                    return; // Henüz kazanılmadı
                }
            }

            // Tüm şişeler uygun → Kazandık!
            Debug.Log("[WinConditionChecker] Seviye tamamlandı!");
            GameManager.Instance.OnLevelComplete();
        }
    }
}
