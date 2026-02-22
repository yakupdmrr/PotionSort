# Potion Sort

Water Sort Puzzle tarzı bir mobil oyun. Unity ile C# kullanılarak geliştirilmiştir.

## Oyun Mekaniği
Renkli iksirler şişeler arasında aktarılarak her şişede tek renk elde edilmeye çalışılır.

### Kurallar
- Sadece aynı renk üste eklenebilir veya boş şişeye aktarılabilir
- Her şişe maksimum 4 katman sıvı alabilir
- Tüm şişeler tek renk veya boş olduğunda seviye tamamlanır

## Tasarım Desenleri
- **Singleton**: GameManager (DontDestroyOnLoad)
- **Observer / EventBus**: Bileşenler arası iletişim
- **State Machine**: Oyun durumu yönetimi (Loading, MainMenu, Playing, Win)
- **Service Locator**: Servis erişim noktası

## Proje Yapısı
```
Assets/_Game/
├── Scripts/
│   ├── Core/          → GameManager, GameStateManager, EventBus, ServiceLocator
│   ├── Gameplay/      → Vial, VialSlot, PotionLiquid, PourController, LevelController, WinConditionChecker
│   ├── Data/          → LevelData, PotionColorData, PlayerProgressData
│   ├── UI/            → UIManager, MainMenuUI, GameplayUI, WinScreenUI
│   └── Utils/         → SaveSystem, ExtensionMethods
├── ScriptableObjects/ → LevelDataSO, PotionColorPalette
├── Prefabs/
└── Scenes/            → Bootstrap, MainMenu, Gameplay
```

## Seviyeler
| Seviye | Şişe | Boş Şişe | Renk | Zorluk |
|--------|------|----------|------|--------|
| 1      | 3    | 1        | 2    | Çok kolay |
| 2      | 4    | 1        | 3    | Kolay |
| 3      | 5    | 1        | 4    | Orta |
| 4      | 6    | 2        | 4    | Orta-Zor |
| 5      | 7    | 2        | 5    | Zor |

## Kurulum
1. Unity Hub'dan yeni 2D proje oluşturun
2. `Assets/_Game` klasörünü projenize kopyalayın
3. 3 sahne oluşturun: Bootstrap, MainMenu, Gameplay
4. ScriptableObject asset'leri oluşturun (Create > PotionSort > ...)
5. Prefab ve UI panellerini bağlayın
