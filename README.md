# Roman Arena

Unity 6 (`6000.6.4f1`, 2D URP) ile geliştirilmiş üstten görünüm (top-down) **Roma Kolezyumu okçuluk ve hayatta kalma arena oyunu**.

## Özellikler

- **Üstten Görünüm Arena Oynanışı:** Akıcı `WASD` hareketi, 360° fare nişanı, şarjlı yay mekaniği ve kısa süreli dokunulmazlık veren kaçınma (`Dash`).
- **Şarjlı Ok Fiziği:** Sol tıkı basılı tutarak ok gücünü artırın. Tam şarjlı oklar yüksek hasar, altın iz efekti ve **kalkan delici** güç kazanır.
- **3 Farklı Gladyatör Düşman Tipi:**
  - **Velites:** Hızlı hareket eden çevik öncü gladyatörler.
  - **Murmillo:** Ön tarafındaki *Scutum* kalkanı ile hızlı atışları bloke eden zırhlı gladyatör (tam şarjlı oklarla kalkanı kırılabilir veya yandan vurulabilir).
  - **Secutor (Ağır Gladyatör):** Yüksek canlı ve uyarı işaretinin ardından hızlı hücum (charge lunge) yapan arena şampiyonu.
- **Dalga Sistemi ve İyileşme:** 4 Kolezyum kapısından telegraphed (uyarılı) olarak gelen artan zorlukta dalgalar, düşmanlardan düşen Roma şifa amforaları ve dalga sonu can yenilenmesi.
- **Kombo ve Rekor Kaydı:** Arka arkaya isabetli yenilgilerle `x2`–`x4` kombo çarpanı ve `PlayerPrefs` tabanlı kalıcı en yüksek skor / en iyi dalga kaydı.
- **Prosedürel Görsel ve Ses:** Kolezyum arenası, sütunlar, meşaleler, gladyatör sprite'ları, parçacık efektleri ve ses efektleri çalışma zamanında kodla üretilir.
- **Tam Türkçe Arayüz:** Ana Menü, Can/Kaçınma/Dalga/Skor HUD'u, Duraklatma Menüsü (`ESC`) ve Oyun Bitti ekranı.

## Kontroller

| Tuş | İşlev |
| --- | --- |
| `W` `A` `S` `D` / Yön Tuşları | Hareket |
| Fare | 360° Nişan Alma |
| Sol Tık (Basılı Tut & Bırak) | Şarjlı Ok Atma (Tam şarj kalkan deler) |
| `Space` / Sağ Tık | Kaçınma (Dash) |
| `ESC` | Duraklat / Devam Et |
| `M` | Sesleri Aç / Kapat |

## Klasör Yapısı

```text
roman-arena/
├── Assets/
│   ├── Editor/
│   │   └── RomanArenaMenu.cs         # Unity Editor hızlı başlatma ve skor sıfırlama menüsü
│   ├── Prefabs/
│   │   └── Arrow.prefab              # Ok prefab'ı
│   ├── Scenes/
│   │   └── SampleScene.unity         # Ana oyun sahnesi
│   ├── Scripts/
│   │   ├── BowController.cs          # Yay nişan alma, şarj barı ve ok atışı
│   │   ├── Audio/
│   │   │   └── AudioManager.cs       # Prosedürel PCM ses sentezleyici
│   │   ├── Combat/
│   │   │   ├── ArrowProjectile.cs    # Ok fiziği, çarpışma ve delme mekaniği
│   │   │   ├── CombatEffects.cs      # Parçacık efektleri ve yüzen hasar yazıları
│   │   │   └── HealthPickup.cs       # Şifa amforası
│   │   ├── Core/
│   │   │   ├── ArenaBootstrap.cs     # Otomatik sahne kurulumu
│   │   │   ├── ArenaBuilder.cs       # Kolezyum zemini, duvarlar, kapılar, sütunlar, meşaleler
│   │   │   ├── CameraController.cs   # Kamera takibi ve vuruş titreşimi
│   │   │   └── GameManager.cs        # Oyun durumları, skor, kombo ve kayıtlar
│   │   ├── Enemies/
│   │   │   ├── EnemyController.cs    # Gladyatör yapay zekâsı, kalkan ve hücum mantığı
│   │   │   ├── EnemyType.cs          # Düşman tipleri ve istatistik dengesi
│   │   │   └── WaveManager.cs        # Dalga yöneticisi ve kapı spawn sistemi
│   │   ├── Player/
│   │   │   └── PlayerController.cs   # Hareket, kaçınma, can ve hasar geri bildirimi
│   │   ├── UI/
│   │   │   └── UIManager.cs          # Ana menü, HUD, duraklatma ve Game Over arayüzü
│   │   └── Visuals/
│   │       └── ProceduralSprites.cs  # Prosedürel 2D sprite üreteci
│   └── Settings/                     # URP 2D ve Input System ayarları
├── Packages/                         # Unity paket bağımlılıkları
├── ProjectSettings/                  # Unity proje ayarları
├── .gitignore
└── README.md
```

## Kurulum ve Çalıştırma

1. **Unity Hub** üzerinden Unity **`6000.6.4f1`** (veya uyumlu Unity 6 sürümü) kurulu olduğundan emin olun.
2. Bu projeyi Unity Hub ile açın (`Add project from disk` → `roman-arena`).
3. `Assets/Scenes/SampleScene.unity` sahnesini açın.
4. Üstteki **Play (▶)** butonuna basın — arena, görseller, sesler ve arayüz otomatik olarak kurulup **Ana Menü** ile başlar.

### Windows Derlemesi (Build)
Unity içinde **File → Build Profiles → Windows → Build** adımlarıyla bağımsız `.exe` derlemesi alabilirsiniz (`SampleScene.unity` build listesinde hazırdır).
