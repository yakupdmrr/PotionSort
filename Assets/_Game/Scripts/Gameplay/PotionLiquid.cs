using System.Collections.Generic;
using PotionSort.Core;
using PotionSort.ScriptableObjects;
using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Şişe içindeki sıvının görsel renderı.
    /// Her katman için ayrı bir SpriteRenderer kullanır.
    /// </summary>
    public class PotionLiquid : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] liquidLayers = new SpriteRenderer[4];
        [SerializeField] private PotionColorPalette colorPalette;

        private readonly float[] layerHeights = { -0.6f, -0.2f, 0.2f, 0.6f };

        private void Start()
        {
            // Palette henüz atanmamışsa GameManager üzerinden bul
            if (colorPalette == null)
            {
                var levelController = FindFirstObjectByType<LevelController>();
                if (levelController != null)
                {
                    colorPalette = levelController.ColorPalette;
                }
            }
        }

        /// <summary>
        /// Şişe görselini günceller. colorStack alttan üste renk index listesi.
        /// </summary>
        public void UpdateDisplay(List<int> colorStack)
        {
            for (int i = 0; i < liquidLayers.Length; i++)
            {
                if (liquidLayers[i] == null) continue;

                if (i < colorStack.Count && colorPalette != null)
                {
                    liquidLayers[i].enabled = true;
                    liquidLayers[i].color = colorPalette.GetColor(colorStack[i]);
                    liquidLayers[i].transform.localPosition = new Vector3(0, layerHeights[i], 0);
                }
                else
                {
                    liquidLayers[i].enabled = false;
                }
            }
        }

        public void SetPalette(PotionColorPalette palette)
        {
            colorPalette = palette;
        }
    }
}
