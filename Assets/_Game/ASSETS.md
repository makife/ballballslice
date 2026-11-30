# Asset'ler

Bu dosya kullanılan her gerçek (prosedürel olmayan) asset'in kaynağını, lisansını ve nerede
kullanıldığını listeler (bkz. PROMPT §9). `raw_assets/` içindeki indirilen orijinal paketler
`.gitignore`'da; burada sadece işlenip repoya konan dosyalar listeleniyor.

## Karakter

- **Kaynak:** [Kenney - Animated Characters Protagonists](https://kenney.nl/assets/animated-characters-protagonists)
  (orijinal adıyla "Animated Characters 1", Kenney tarafından güncellenmiş)
- **Lisans:** CC0 1.0 (atıf gerekmiyor, ticari kullanım serbest)
- **Kullanım:** Oyuncu karakteri (`Assets/_Game/Art/Characters/Player/`)
  - `character-medium.fbx` — model/iskelet
  - `Animations/{idle,run,shoot,death,punch}.fbx` — Legacy animasyon klipleri
  - `adventurer.png` — "Adventurer" skin dokusu (yeşil/haki, 5 varyanttan biri)
- **İşleme:** Hiçbir dönüştürme yapılmadı (FBX'ler doğrudan kullanılıyor); import ayarları
  (Legacy animasyon tipi, klip isimlendirme) `Assets/Editor/Builders/CharacterModelImportSettings.cs`
  içinde kodla uygulanıyor (Blender gerekmedi, bkz. DECISIONS.md).
- **Eksik:** Diğer 4 skin (criminal, cyborg, skater erkek/kadın) ve "jump" animasyonu indirilen
  pakette mevcut ama henüz entegre edilmedi; kuşanma/karakter seçim ekranı ileride bunları
  kullanabilir.
- **Animasyonlar henüz bağlı değil:** `Animations/{idle,run,shoot,death,punch}.fbx` repoda duruyor;
  `Animation.AddClip` ile cross-file klip paylaşımı "Source and Destination Types do not match"
  hatası verdi, bunun yerine `AnimationClip.SampleAnimation` ile idle klibinin ilk karesi statik
  poz olarak modele uygulanıyor (T-pose yerine). Koşma/ateş/ölüm animasyonları hâlâ oynamıyor.

## Silahlar

- **Kaynak:** [Kenney - Blaster Kit](https://kenney.nl/assets/blaster-kit) (OpenGameArt aynası
  üzerinden indirildi)
- **Lisans:** CC0 1.0
- **Kullanım:** 6 silah türüne birer model (`Assets/_Game/Art/Weapons/`), hepsi paylaşılan
  `colormap.png` dokusuyla (parçalar UV'de önceden renklendirilmiş):
  - Klasik → `blaster-a.fbx`, Pompalı → `blaster-h.fbx`, Bumerang → `blaster-o.fbx`,
    Testere → `blaster-k.fbx`, Roket → `blaster-b.fbx`, Lazer → `blaster-f.fbx`
  - Oyuncunun sabit bir "WeaponHold" noktasında, kuşanılan silaha göre `WeaponVisual` ile
    gösteriliyor (karakterin eli/kemiği olmadığı için gerçek bir ele tutuşturma yok).

## Desenler (ball/blok/yılan/zemin dokuları)

- **Kaynak:** [Kenney - Pattern Pack](https://kenney.nl/assets/pattern-pack)
- **Lisans:** CC0 1.0
- **Kullanım:** `Assets/_Game/Art/Textures/` — siyah-beyaz desenler mevcut materyal renklerinin
  üzerine çarpılıyor (ayrı bir shader/transparanlık gerekmedi):
  - `ball_hex.png` (petek) → toplar, `block_brick.png` (tuğla) → düşen bloklar,
    `snake_scale.png` (baklava deseni) → yılan segmentleri, `ground_checker.png` (dama) → zemin.

## UI

- **Kaynak:** [Kenney - UI Pack](https://kenney.nl/assets/ui-pack)
- **Lisans:** CC0 1.0
- **Kullanım:** Henüz entegre edilmedi — `raw_assets/kenney/ui-pack.zip` içinde indirildi,
  bir sonraki asset geçişinde (mağaza/HUD giydirmesi) işlenip kullanılacak.
