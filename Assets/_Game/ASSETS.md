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
- **Animasyonlar henüz bağlı değil:** `Animations/{idle,run,shoot,death,punch}.fbx` repoda duruyor
  ama karakter şu an statik (bind pose) duruyor — `Animation.AddClip` sırasında çözülemeyen bir
  hata alındı, bkz. DECISIONS.md.

## UI

- **Kaynak:** [Kenney - UI Pack](https://kenney.nl/assets/ui-pack)
- **Lisans:** CC0 1.0
- **Kullanım:** Henüz entegre edilmedi — `raw_assets/kenney/ui-pack.zip` içinde indirildi,
  bir sonraki asset geçişinde (mağaza/HUD giydirmesi) işlenip kullanılacak.
