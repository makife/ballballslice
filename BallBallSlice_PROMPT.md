# Ball Ball Slice — Claude Code Geliştirme Prompt'u

> Bu dosyayı Claude Code'a ilk mesaj olarak ver (ya da repoya `CLAUDE.md` olarak koy).

---

## 0. Rolün ve çalışma kuralların

Sen bu projenin tek geliştiricisisin. Ben Unity Editor'ü **hiç açmayacağım** ve bilgisayarıma hiçbir oyun motoru kurmayacağım. Bu yüzden:

- Repo: GitHub'da açacağım **`ballballslice`** reposu. Adresini sana vereceğim. Tüm kod, CI ve dokümanlar orada olacak.
- Projeyi **Unity 6 LTS + URP + C#** ile, tamamen kodla kur.
- Sahneleri, prefab'ları, materyalleri ve ScriptableObject'leri elle düzenleme. Hepsini **Editor script'leriyle** (`Assets/Editor/Builders/*.cs`) üret. Script'ler `-batchmode -executeMethod` ile çalışabilmeli ve tekrar çalıştırıldığında aynı sonucu vermeli (idempotent).
- Build'leri **GitHub Actions + GameCI** (`game-ci/unity-builder`) ile al:
  - Her push'ta **WebGL** build (tarayıcıda test edeceğim) + GitHub Pages'e deploy.
  - Tag'lerde (`v*`) **Android APK/AAB** build.
  - EditMode ve PlayMode testleri `game-ci/unity-test-runner` ile çalışsın.
- Unity lisansı için gerekenleri (`UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD` secret'ları) bana adım adım söyle. GameCI dokümanındaki güncel yöntemi kullan.
- Build kırılırsa Actions log'unu oku, düzelt, tekrar push'la. Bana "editörde şunu yap" deme.
- Her milestone bittiğinde bana WebGL linkini ver ve neyi test etmem gerektiğini 3-5 madde halinde yaz.
- Kod İngilizce, oyundaki metinler **Türkçe + İngilizce** (localization tablosu üzerinden).

---

## 1. Oyunun özeti

**Ball Ball Slice**: Dikey (portrait) bir mobil arcade shooter. Ball Blast türünden esinleniyor, ama isim, karakter ve asset'lerin hepsi bize ait ve özgün olacak.

- Oyuncu ekranın altında **sağa sola koşan 3D bir karakteri** kontrol ediyor. Parmağını sürükledikçe karakter yatayda hareket ediyor.
- Karakter yukarı doğru **otomatik ateş ediyor**.
- Üstünde HP sayısı yazan hedefleri vurup parçalıyorsun.
- Seviyeler **sonsuz**, zorluk seviyeyle artıyor, belli seviyelerde **boss** geliyor.
- Kamera sabit. Karakter ve hedefler 3D, oynanış 2.5D: hareket yalnızca X/Y düzleminde.

---

## 2. Oyun modları

Her seviye aşağıdaki 3 moddan birini kullanıyor. Mod seçimi kurallarını §4'teki zorluk sistemi belirliyor.

### 2.1 Zıplayan Toplar (ana mod)
- Ekranın yanlarından toplar giriyor, yerçekimiyle zıplıyor ve duvarlara çarpıp sekiyor.
- Her topun üstünde HP yazıyor. Topun boyutu HP'ye göre değişiyor.
- HP 0'a düşünce top **2 küçük topa bölünüyor**. Her yeni topun HP'si, ana topun başlangıç HP'sinin yaklaşık %50'si. Belirli bir boyutun altına inen toplar bölünmeden yok oluyor (en fazla 3 bölünme kademesi).
- Top karaktere değerse oyuncu 1 can kaybediyor (varsayılan 1 can). Sonra kısa bir dokunulmazlık süresi başlıyor.
- Seviye, tüm toplar yok olunca bitiyor.

### 2.2 Yılan
- Numaralı top segmentlerinden oluşan bir zincir, yılan gibi zikzak yaparak aşağı iniyor.
- Her segmentin kendi HP'si var. Bir segment yok olunca zincir kapanıyor ve kalan segmentler birbirine yaklaşıyor.
- Başı ya da herhangi bir segmenti zemine değerse oyuncu kaybediyor.
- Zaman zaman zincirin içinde özel segmentler çıkıyor: bomba (çevresine hasar verir), elmas, power-up.

### 2.3 Düşen Bloklar
- Yukarıdan, üstünde HP yazan farklı boyutlarda bloklar yavaşça aşağı kayıyor (gönderdiğim ekran görüntülerindeki gibi). Boyutlar: 1x1, 2x1, 1x2, 2x2.
- Bir blok zemindeki **tehlike çizgisine** ulaşırsa oyun bitiyor.
- Hasar aldıkça bloklarda **çatlak efekti** büyüyor.
- Bloklar arasında **buz kutusuna hapsolmuş ödüller** var: bomba, mermi boost'u, silah parçası, coin. Ödülü almak için kutuyu kırmak gerekiyor, kırılınca ödül aşağı düşüyor ve karakter toplayabiliyor.
- Seviye, hedef sayıda blok kırılınca ya da ilerleme çubuğu %100'e ulaşınca bitiyor.

### 2.4 Boss seviyeleri
- **Her 10. seviye boss seviyesi.** Her 5. seviyede de bir mini-boss çıkıyor.
- Boss büyük bir 3D yaratık. Üstünde HP bar'ı var.
- Hareket kalıpları:
  - yatay salınım
  - aşağı dalış
  - oyuncunun yerine nişan alan mermi yağmuru
  - minyon toplar çağırma
- HP %66 ve %33'e düşünce boss bir sonraki faza geçiyor ve daha hızlı hareket ediyor.
- En az 4 farklı boss tasarla. Seviye ilerledikçe bunlar dönüşümlü gelsin ve her döngüde HP çarpanı artsın.
- Boss'u yenmek ekstra elmas ve sandık anahtarı kazandırıyor.

---

## 3. Oynanış detayları

- **Kontrol:** Parmağı sürükledikçe karakter parmağın X konumunu yumuşak bir şekilde (lerp) takip ediyor. Parmak ekrandan kalkarsa oyun duraklıyor ve "Devam etmek için dokun" yazısı çıkıyor.
- **Ateş:** Otomatik. Mermi sayısı, atış hızı ve hasar, kuşanılan silaha ve yapılan yükseltmelere göre belirleniyor.
- **Seviye içi düşen ödüller:**
  - Coin: Mıknatıs etkisiyle karaktere doğru çekiliyor.
  - Elmas: Nadiren düşüyor.
  - Power-up'lar (geçici):
    - Çift Atış
    - Hızlı Atış
    - Delici Mermi
    - Kalkan
    - Bomba
    - Mıknatıs
- **Ulti:** Hasar verdikçe dolan bir bar. Dolunca bir butona basarak süper saldırı yapılıyor.
- **Drone:** Karakterin yanında uçan ve otomatik ateş eden yardımcı. Envanterden kuşanılıyor.
- **Seviye sonu ekranı:**
  - Kazanılan coin, sonra "Bonus Paralar" ekranı.
  - "2x Al (reklam)" ve "Devam" seçenekleri.
  - Sonraki seviyeye ilerleme çubuğu (ekran görüntüsündeki "27% Tamamlandı" gibi).
- **Kaybedince:**
  - "Devam et": reklam izleyerek ya da elmas harcayarak, seviyede bir kez.
  - "Yeniden dene".
- **His (game feel):**
  - hit flash
  - hasar sayıları (floating text)
  - parçalanma partikülleri
  - ekran sarsıntısı
  - coin toplama sesi
  - haptic (titreşim)
  - slow-motion bitiriş

---

## 4. Zorluk ve denge

Tüm denge değerleri koda gömülü olmasın, `Assets/Resources/Config/balance.json` dosyasından okunsun. Aşağıdakiler başlangıç değerleri. Simülasyonla test edip ince ayarı sen yap.

- `L` = seviye numarası.
- **Toplam hedef HP:**
  - `TotalHP(L) = 60 * L^1.45`
  - Boss seviyelerinde ×3, mini-boss seviyelerinde ×1.8.
- **Hedef sayısı:**
  - Toplar: `min(2 + L/4, 7)`
  - Yılan segmentleri: `min(8 + L/2, 40)`
  - Bloklar: `min(10 + L, 60)`
- **Hız:**
  - Blok kayma hızı ve yılan hızı: `base * (1 + 0.02*L)`, üst sınır ×2.5.
- **Mod rotasyonu:**
  - L 1–3: sadece Zıplayan Toplar.
  - Sonrası ağırlıklı rastgele: Toplar %50, Bloklar %30, Yılan %20.
  - Aynı mod üst üste en fazla 2 kez gelebilir.
- **Oyuncu gücü (DPS):**
  - Yükseltme maliyeti: `cost(n) = 20 * 1.15^n`
  - DPS kazancı: seviye başına yaklaşık +%8
- **Denge hedefi:**
  - Ortalama yükseltme yapan bir oyuncu normal seviyeleri 30–60 saniyede bitirmeli.
  - Boss seviyelerinde ilk deneme başarı oranı yaklaşık %50 olmalı.
  - Bunu doğrulamak için bir **EditMode simülasyon testi** yaz.
- **Rastgelelik:**
  - Seed seviye numarasından gelsin.
  - Böylece aynı seviye her oynanışta aynı şekilde başlar (deterministik spawn).

---

## 5. Karakter ve kuşanma sistemi

- **3D karakter:** Özelleştirilebilir, low-poly ve modüler bir karakter.
- **Animasyonlar:** idle, koşma (sol/sağ), ateş etme, hasar alma, zafer, yenilgi.
- **Kuşanma slotları:**
  - Silah
  - Şapka/kask
  - Mont/üst
  - Pantolon
  - Ayakkabı
  - Aksesuar (sırt çantası/pelerin)
  - Drone
- **Stat bonusları:** Her item bir stat bonusu veriyor:
  - hasar
  - atış hızı
  - mermi sayısı
  - kritik şansı
  - hareket hızı
  - coin bonusu
  - mıknatıs menzili
  - can
- **Nadirlik:** Sıradan / Nadir / Epik / Efsanevi. Kartların çerçeve renkleri buna göre değişiyor.
- **Parça sistemi:**
  - Itemler parça (fragment) toplayarak açılıyor ve yükseltiliyor (ekran görüntüsündeki 0/10 sayaçları gibi).
  - Yükseltme coin + parça harcıyor.
- **Silah türleri:** Her silahın görseli ve mermi davranışı farklı olmalı.
  - Klasik tabanca: düz atış
  - Pompalı: yelpaze atış
  - Bumerang: geri dönen mermi
  - Testere: delici mermi
  - Roket: alan hasarı
  - Lazer: sürekli ışın
- **Ultiler:** En az 2 tane.
  - Dev lazer
  - Mermi yağmuru
- **Drone'lar:** En az 3 tane. Her birinin kendine özgü bir yeteneği olsun.
- **Karakter ekranı:**
  - 3D önizleme: dönen karakter, kuşanılan itemler üstünde görünüyor.
  - Stat paneli: toplam değerler ve önceki değere göre farklar (yeşil/kırmızı).
  - "Yükselt" butonları.

---

## 6. Meta sistemler ve ekranlar

Alt menüde 5 sekme var: **Mağaza / Lig / Mücadele (ana) / Etkinlik (kilitli, ileride) / Envanter.**

### 6.1 Ana ekran (Mücadele)
- Seviye numarası ve en yüksek puan.
- Ortada karakter.
- "BATTLE" butonu.
- Hızlı silah yükseltme kartı.
- Görevler butonu (rozetli).
- Zaman ödülü (idle/offline coin).
- Reklamsız teklif kısayolu.
- Üst barda para birimleri: coin, elmas, skip bileti, altın anahtar, gümüş anahtar.

### 6.2 Mağaza
1. **Elmas Üyelik (abonelik):**
   - Zorunlu reklam yok, banner yok.
   - Günlük ödül veriyor.
   - Ücretsiz deneme sunuyor.
2. **Günlük Ödül Zinciri:** Sıralı ödüller (coin → elmas → coin → parça), her biri reklamla açılıyor.
3. **Günlük Teklifler:**
   - 4 slot: biri ücretsiz, diğerleri elmasla alınıyor.
   - Yenilenme geri sayımı gösteriliyor.
4. **Ekstralar:** Kalıcı satın alımlar, örneğin "Her seviyeye ekstra canla başla".
5. **Sandıklar:**
   - Ücretsiz sandık (reklamla).
   - Premium sandık (elmasla).
   - "i" butonu düşme oranlarını gösteriyor.
6. **Reklamsız paketi.**
7. **Elmas paketleri:** 6 kademe, gerçek para ile. En iyi fiyat/performans paketinde rozet var.
8. **Skip'its:** Reklam izlemeden ödül almayı sağlayan biletler.
9. **Coin paketleri:** Elmasla alınıyor, bir tanesi reklamla ücretsiz.

### 6.3 Lig (liderlik)
- Lig kademeleri: Ahşap → Bronz → Gümüş → Altın → Elmas → Şampiyon.
- **Haftalık yapı:**
  - 30 kişilik gruplar.
  - İlk 5 oyuncu bir üst lige çıkıyor, son 5 oyuncu düşüyor.
  - Kupa, seviye kazanınca geliyor.
- **Rütbe atlama ödülü:** sandık.
- **Avatarlar:** Oyuncu adı + avatar.
- **Online lig:** Veritabanı olarak **Neon (Postgres)** kullanılacak, hesabı ben vereceğim. Supabase kullanma. Detaylar §8.1'de.
- Grup 30 kişiye dolmuyorsa boş yerler botlarla doldurulsun. Bot isimleri deterministik olsun, puanları zamanla artsın.
- Lig servisi `ILeagueService` arayüzünün arkasında olsun. Offline'da yerel bot implementasyonuna düşsün.

### 6.4 Görevler ve başarımlar
- **Günlük görevler (3 adet):** Örnekler: "50 top parçala", "2 seviye geç", "1 reklam izle". Ödül olarak coin/elmas veriyor.
- **Haftalık görevler.**
- **Başarımlar.**

### 6.5 Diğer
- **Ayarlar:**
  - ses
  - müzik
  - titreşim
  - dil
  - grafik kalitesi
  - verileri sıfırla
  - gizlilik politikası linki
- **İlk açılış tutorial'ı:** Elle sürükleme animasyonuyla kısa bir anlatım.
- **Profil:** İsim ve avatar seçimi.

---

## 7. Para kazanma (monetizasyon)

- **Reklam:** Google AdMob (Unity plugin).
  - **Ödüllü reklam:**
    - 2x ödül
    - devam et
    - ücretsiz sandık
    - günlük zincir
    - ücretsiz coin/elmas
  - **Geçiş reklamı (interstitial):**
    - Seviye 5'ten sonra başlıyor.
    - En az 3 seviyede bir gösteriliyor.
    - İki geçiş reklamı arasında en az 90 saniye olmalı.
  - **Banner:** Sadece ana menüde.
  - Abonelik ya da "Reklamsız" paketi alındıysa zorunlu reklamlar (geçiş + banner) kapanıyor. Ödüllü reklamlar isteğe bağlı olarak kalıyor.
  - Geliştirme sürecinde **test reklam ID'leri** kullan. Gerçek ID'leri `config` dosyasına ben gireceğim.
- **IAP (uygulama içi satın alma):** Unity IAP.
  - Elmas paketleri, abonelik, reklamsız paketi, ekstra can.
  - Ürün ID'leri tek bir config dosyasında dursun.
  - WebGL build'de satın alımlar mock (sahte) olarak çalışsın, böylece test edebilirim.
- Tüm reklam ve IAP çağrıları `IAdsService` / `IPurchaseService` arayüzlerinin arkasında olsun. Editor ve WebGL'de mock implementasyon kullanılsın.

---

## 8. Teknik mimari

- **Klasör yapısı:**
  - `Assets/_Game/Scripts/{Core, Gameplay, Modes, Bosses, Player, Equipment, Meta, UI, Services, Data}`
  - `Assets/_Game/Art`
  - `Assets/_Game/Audio`
  - `Assets/Editor/Builders`
  - `Tests/{EditMode, PlayMode}`
- **Sahneler:** `Boot` → `MainMenu` → `Game`. Hepsi `SceneBuilder.cs` ile üretilecek.
- **Veri:**
  - Item, silah, boss ve mod tanımları **JSON config** dosyalarında dursun (elle düzenlemesi kolay olsun).
  - Runtime'da bu JSON'lar ScriptableObject cache'ine yüklensin.
- **Kayıt:**
  - Yerel JSON save dosyası, sürüm numaralı (migration desteği olsun).
  - Coin/elmas manipülasyonuna karşı basit bir checksum.
- **Performans:**
  - Mermi, top, partikül ve hasar yazıları için **object pooling**.
  - Draw call'ları azaltmak için GPU instancing / SRP Batcher.
  - Hedef: orta seviye Android'de 60 FPS.
- **UI:**
  - uGUI + TextMeshPro, tamamen kodla kurulacak.
  - Safe area desteği.
  - 1080×2400 referans çözünürlük.
- **State machine'ler:**
  - `GameState`: Menu, Playing, Paused, LevelComplete, GameOver
  - Boss fazları
- **Event bus:** UI ile gameplay arasında doğrudan bağımlılık olmasın.
- **Bulut kayıt ve hesap:** Oyuncu ilk açılışta anonim bir ID alsın. Kaydı Neon'a yedeklensin (cloud save), cihaz değişince geri yüklenebilsin.
- **Testler:**
  - Zorluk formülleri
  - Ekonomi (maliyetler, ödüller)
  - Kayıt/yükleme
  - Top bölünme mantığı
  - Lig botları

### 8.1 Backend (Neon)

- **Veritabanı:** Neon serverless Postgres. Bağlantı bilgisini sana ben vereceğim.
- **Güvenlik kuralı:** Oyun istemcisi veritabanına **asla doğrudan bağlanmasın**. Connection string oyunun içine gömülmesin.
- Arada küçük bir **API katmanı** olsun:
  - TypeScript ile yaz, `@neondatabase/serverless` sürücüsünü kullan.
  - Repoda `backend/` klasöründe dursun.
  - Barındırma için Cloudflare Workers ya da Vercel Functions'tan birini seç ve gerekçesini `DECISIONS.md`'ye yaz.
  - Deploy'u da GitHub Actions'tan yap.
- **Endpoint'ler:**
  - `POST /auth/anon`: anonim oyuncu ID'si ve token üretir.
  - `GET/PUT /save`: bulut kayıt.
  - `POST /league/score`: seviye kazanınca kupa ekler.
  - `GET /league/group`: oyuncunun lig grubunu ve sıralamayı getirir.
  - `POST /league/rollover`: haftalık lig yenileme. Zamanlanmış (cron) olarak çalışır, ligde yükselme ve düşmeleri yapar.
- **Hile önlemi:** Skor gönderimleri sunucuda doğrulansın:
  - Seviye süresi ve kazanılan kupa makul aralıkta mı kontrol edilsin.
  - İstek sınırı (rate limit) uygulansın.
  - İstekler imzalı olsun.
- **Veritabanı şeması:** Migration dosyaları `backend/migrations/` klasöründe olsun. Tablolar:
  - `players`
  - `saves`
  - `leagues`
  - `league_groups`
  - `league_members`
  - `score_events`
- **Gizli bilgiler:** Neon connection string ve API anahtarları sadece GitHub Secrets ve barındırma platformunun secret'larında dursun. Repoya hiçbir zaman commit'lenmesin.
- **Backend testleri:** Neon'un branch özelliğiyle test için ayrı bir veritabanı dalı kullan. Production verisine dokunma.

---

## 9. Asset'ler

- Asset'lerin **tamamını sen bul, araştır ve hazırla.** Ben asset vermeyeceğim. İnternette ara, uygun olanları indir, kes, kırp, dönüştür ve klasörlere yerleştir. Sadece **CC0** lisanslı kaynaklar kullan, örneğin:
  - **Quaternius:** modüler karakterler, silahlar, düşmanlar
  - **Kenney.nl:** UI, ikonlar, ses efektleri, partiküller
  - **Poly Haven:** gökyüzü ve dokular
- Modeller gerekiyorsa Blender'ı headless (arayüzsüz) çalıştırarak FBX/GLB'ye dönüştür ve ölçekle.
- Toplar, bloklar, çatlak efektleri, coin ve elmas **prosedürel** üretilsin: shader + mesh kodla oluşturulsun.
- Görsel tarz: parlak renkler, toon/cel shading, yumuşak gölgeler, mavi gökyüzü + dağ arka planı. Gönderdiğim ekran görüntülerindeki gibi neşeli bir mobil görünüm, ama birebir kopya değil.
- **Font:** Kalın, oyunsu, ücretsiz ve Türkçe karakterleri (ğ, ş, İ, ı) destekleyen bir font.
- Asset dokümantasyonu:
  - Her asset'i `Assets/_Game/ASSETS.md` dosyasına yaz: kaynak, lisans, kullanıldığı yer.
  - Atıf gerekenleri oyundaki "Krediler" ekranına ekle.
- **Asset seçim süreci:**
  - Her kategori için (karakter, silahlar, boss'lar, UI, ses, müzik) birkaç aday bul.
  - Görsellerine bakarak tarz uyumunu kontrol et.
  - Hepsi aynı görsel dilde olsun diye mümkünse tek bir paket ailesinden seç.
- **İşleme:**
  - Sprite sheet'leri böl, görselleri kırp ve yeniden boyutlandır (ImageMagick/Python).
  - Sesleri kes, normalize et ve OGG'ye çevir (ffmpeg).
  - 3D modellerin ölçeğini, pivot noktasını ve materyallerini Blender CLI ile düzelt.
- **İndirme güvenliği:**
  - İndirilen dosyaları `raw_assets/` altında ayrı bir klasörde tut.
  - İçlerindeki script ya da executable dosyaları asla çalıştırma.
  - Repoya sadece işlenmiş asset'leri koy. `raw_assets/` `.gitignore`'da olsun.
- **Erişim sorunu:** Bir siteye erişemezsen bana hangi alan adına (domain) izin vermem gerektiğini söyle.

---

## 9.1 Kabul kriterleri (Definition of Done)

Bir milestone ancak aşağıdakilerin **hepsi** sağlanınca bitmiş sayılır. "Bitti" demeden önce bu listeyi tek tek kontrol et.

### Ekran ve asset şartları
- **Placeholder yasak:**
  - Hiçbir ekranda gri kutu, varsayılan Unity sprite'ı, beyaz kare, pembe "missing material" ya da varsayılan Arial/LiberationSans font kalmamalı.
  - Her buton, panel, ikon, arka plan ve sayaç gerçek bir asset ya da prosedürel olarak tasarlanmış bir görsel kullanmalı.
- **Ekran listesi:** Aşağıdaki her ekran giydirilmiş, çalışır ve birbirine bağlı (navigasyon tamam) olmalı:
  - Boot/Splash
  - Tutorial
  - Ana ekran (Mücadele)
  - Oyun içi HUD
  - Duraklatma
  - Seviye sonu + Bonus Paralar
  - Kaybetme / Devam et
  - Boss intro + boss HP bar
  - Mağaza (§6.2'deki tüm bölümler)
  - Sandık açma animasyonu
  - Lig
  - Envanter
  - Karakter / kuşanma + stat paneli
  - Item detay + yükseltme popup'ı
  - Görevler
  - Günlük ödül
  - Zaman ödülü
  - Profil / avatar seçimi
  - Ayarlar
  - Krediler
  - Satın alma onay/başarı/hata popup'ları
  - İnternet yok uyarısı
- **Tutarlılık:**
  - Tüm ekranlar aynı renk paleti, köşe yuvarlaklığı, gölge stili ve font ailesini kullanmalı.
  - Bunları `UITheme` adlı tek bir tema dosyasından al.
- **Türkçe karakterler:** ğ, ü, ş, ı, İ, ö, ç her ekranda doğru render edilmeli. Hiçbir metin taşmamalı ya da kesilmemeli.
- **Animasyon ve ses:**
  - Her buton basılınca küçülüp büyüme (scale) animasyonu yapsın ve ses çıkarsın.
  - Ekran geçişleri animasyonlu olsun.
  - Para birimi sayaçları artarken sayarak yükselsin.
- **Çözünürlük:** Ekranlar 3 farklı en-boy oranında düzgün görünmeli:
  - 9:16
  - 9:19.5
  - 9:21

### Kanıt (her milestone sonunda)
- **Otomatik ekran görüntüleri:**
  - Bir PlayMode testi ya da editor script'i her ekranı açıp yukarıdaki 3 çözünürlükte ekran görüntüsü alsın.
  - Görüntüler `docs/screens/<milestone>/` klasörüne kaydedilsin.
- **`SCREENS.md`:** Her ekran için görüntü linki + "tamam / eksik" durumu. Eksik olanlar için nedeni yazılsın.
- **`ASSETS.md`:** Her asset'in kaynağı, lisansı ve kullanıldığı ekran.
- **Kendi kontrolün:**
  - Ekran görüntülerine kendin bak.
  - Placeholder, taşan metin ya da uyumsuz görsel görürsen düzelt.
  - Ancak bundan sonra bana "bitti" de.

### Bulunamayan asset kuralı
- Uygun bir CC0 asset bulamazsan **sessizce geçme** ve placeholder bırakma. Sırasıyla şunları dene:
  1. Prosedürel üret: shader, mesh, SVG→PNG, kodla çizim.
  2. Mevcut bir asset'i uyarla: renk, ölçek, birleştirme.
  3. Bunlar da olmuyorsa `MISSING_ASSETS.md` dosyasına neyin eksik olduğunu, nerelere baktığını ve önerini yaz, bana da bildir.
- **Asset sayıları:** Kuşanma slotlarında item sayısı asset bulunabildiği kadar olsun, ama her slotta **en az 3 görsel olarak farklı item** bulunsun. Renk varyasyonları ayrıca sayılmaz.

---

## 10. Yol haritası (milestone'lar)

Her milestone sonunda: build yeşil, testler geçiyor, WebGL linki hazır.

1. **M1 – İskelet ve CI:**
   - Unity projesi, GameCI workflow'ları, SceneBuilder.
   - Boş sahnede koşan karakter ve otomatik ateş.
2. **M2 – Zıplayan Toplar modu:**
   - Bölünme, HP, coin düşürme, seviye sonu ekranı.
   - Sonsuz seviye + zorluk config'i.
3. **M3 – Bloklar ve Yılan modları:**
   - Mod rotasyonu, power-up'lar, buz kutuları.
4. **M4 – Boss'lar:** 4 boss + mini-boss, faz sistemi.
5. **M5 – Karakter ve envanter:**
   - Kuşanma, stat'lar, parça sistemi.
   - Silahlar, ulti, drone'lar.
6. **M6 – Meta ve backend:**
   - Mağaza, sandıklar, günlük ödüller, görevler.
   - Neon + API katmanı.
   - Online lig (boş yerler botla dolu), bulut kayıt.
7. **M7 – Monetizasyon:** AdMob + IAP (test modunda), abonelik ve reklamsız paketi mantığı.
8. **M8 – Cila ve yayın:**
   - Game feel, ses/müzik, tutorial, localization, performans optimizasyonu.
   - Android release build.
   - Store açıklaması ve ekran görüntüleri.

**M1 ile başla.** Başlamadan önce bana sadece gerçekten gerekli soruları sor: Unity hesabı, `ballballslice` repo adresi, Neon bağlantı bilgisi (M6'da gerekecek). Geri kalan her konuda mantıklı varsayımlar yap ve bu varsayımları `DECISIONS.md` dosyasına yaz.
