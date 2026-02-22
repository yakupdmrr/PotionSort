using System.Collections.Generic;
using PotionSort.Core;
using PotionSort.Data;
using PotionSort.ScriptableObjects;
using UnityEngine;

namespace PotionSort.Gameplay
{
    /// <summary>
    /// Seviye yönetimi. LevelDataSO'dan seviye yükler, şişeleri oluşturur ve yerleştirir.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        [SerializeField] private LevelDataSO[] levels;
        [SerializeField] private PotionColorPalette colorPalette;
        [SerializeField] private GameObject vialPrefab;
        [SerializeField] private Transform vialContainer;

        private List<Vial> currentVials = new List<Vial>();
        private WinConditionChecker winChecker;
        private PourController pourController;

        public PotionColorPalette ColorPalette => colorPalette;

        private void Awake()
        {
            winChecker = GetComponent<WinConditionChecker>();
            if (winChecker == null) winChecker = gameObject.AddComponent<WinConditionChecker>();

            pourController = GetComponent<PourController>();
            if (pourController == null) pourController = gameObject.AddComponent<PourController>();
        }

        private void Start()
        {
            int levelIndex = GameManager.Instance != null
                ? GameManager.Instance.CurrentLevelIndex
                : 0;

            LoadLevel(levelIndex);
        }

        public void LoadLevel(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= levels.Length)
            {
                Debug.LogError($"[LevelController] Geçersiz seviye index: {levelIndex}");
                return;
            }

            ClearCurrentLevel();

            LevelDataSO levelSO = levels[levelIndex];
            LevelData levelData = LevelData.FromScriptableObject(levelSO);

            // Şişeleri oluştur
            for (int i = 0; i < levelData.TotalVials; i++)
            {
                GameObject vialObj = Instantiate(vialPrefab, vialContainer);
                vialObj.name = $"Vial_{i}";

                // Pozisyon hesapla
                Vector3 pos = VialSlot.CalculatePosition(i, levelData.TotalVials);
                vialObj.transform.localPosition = pos;

                Vial vial = vialObj.GetComponent<Vial>();

                // PotionLiquid'e palette ata
                var liquid = vialObj.GetComponentInChildren<PotionLiquid>();
                if (liquid != null) liquid.SetPalette(colorPalette);

                // Renkleri yükle
                if (i < levelData.VialColorStacks.Count)
                {
                    vial.Initialize(levelData.VialColorStacks[i]);
                }
                else
                {
                    vial.Initialize(new List<int>()); // Boş şişe
                }

                // Collider ekle (tıklama için)
                if (vialObj.GetComponent<Collider2D>() == null)
                {
                    var col = vialObj.AddComponent<BoxCollider2D>();
                    col.size = new Vector2(1f, 2f);
                }

                currentVials.Add(vial);
            }

            winChecker.SetVials(currentVials);
            EventBus.TriggerLevelLoaded(levelIndex);

            Debug.Log($"[LevelController] Seviye {levelData.LevelNumber} yüklendi. " +
                      $"{levelData.TotalVials} şişe, {levelData.ColorCount} renk.");
        }

        public void RestartLevel()
        {
            int levelIndex = GameManager.Instance != null
                ? GameManager.Instance.CurrentLevelIndex
                : 0;
            LoadLevel(levelIndex);
        }

        private void ClearCurrentLevel()
        {
            foreach (var vial in currentVials)
            {
                if (vial != null)
                    Destroy(vial.gameObject);
            }
            currentVials.Clear();
        }

        public PourController GetPourController() => pourController;
    }
}
