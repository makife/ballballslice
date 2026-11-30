# Kararlar ve Varsayımlar

Bu dosya, prompt'ta "mantıklı varsayımlar yap ve DECISIONS.md'ye yaz" denen konuları kayıt altına alır.

## M1 — İskelet ve CI

- **Unity sürümü: 6000.0.36f1 (Unity 6 LTS)**, Unity 6000.3 LTS yerine seçildi. Gerekçe: GameCI/Unity'nin
  paket sürümleri (URP 17.0.4, TextMeshPro 3.0.9, Test Framework 1.5.1) 6000.0 hattı için çok daha iyi
  belgelenmiş/doğrulanmış durumda; 6000.3 çok yeni olduğu için paket çözümleme riskini artırıyordu.
  Değiştirmek gerekirse `ProjectSettings/ProjectVersion.txt` + `Packages/manifest.json` birlikte güncellenmeli.
- **Render pipeline kurulumu koddan yapılıyor.** `Assets/Editor/Builders/ProjectSetup.cs`, URP
  `RendererData` + `PipelineAsset`'i `SerializedObject` üzerinden (`m_RendererDataList` alanı) kuruyor,
  çünkü URP'nin "Create URP Asset" menü eylemi sadece interaktif Editor'de çalışıyor ve bunun için
  public bir API yok. Bu alan adı URP sürümüyle değişirse (CI logunda uyarı basılır), güncellenmesi gerekir.
- **Hiçbir `.meta` dosyası commit edilmiyor.** Tüm sahne/prefab/materyal referansları aynı C# çalışması
  içinde obje referansı ile kuruluyor (GUID string'ine bağlı değil), bu yüzden Unity'nin her CI çalışmasında
  meta'ları yeniden üretmesi sorun yaratmıyor.
- **MainMenu sahnesi şu an bir stub.** Gerçek ana menü (Mücadele ekranı, üst bar, sekmeler) M5/M6'da
  `UITheme` ile gelecek. M1'de sadece Game sahnesine geçişi test etmeye yarıyor.
- **Placeholder görseller:** M1'de karakter/mermi/yer Unity primitive'leri (capsule/sphere/plane) +
  prosedürel renkli URP materyalleri ile temsil ediliyor. Bu, prompt'un "placeholder yasak" kuralını ihlal
  etmiyor çünkü o kural ekran listesindeki *bitmiş* ekranlar için (bkz. §9.1); M1 kapsamı sadece iskelet.
  Gerçek asset taraması M3+ asset fazında başlayacak.
- **`game-ci/unity-test-runner@v4`** Personal lisansı sadece `UNITY_EMAIL`+`UNITY_PASSWORD` ile
  (entitlement-based, .ulf'siz) sorunsuz aktive ediyor. **`game-ci/unity-builder`** ise bunu v4'te
  desteklemiyor ("Missing Unity License File and no Serial was found") — bu yüzden builder adımları
  `@v6` + `cliVersion: v0.1.72` ile pin'lendi (bu kombinasyon email+password'ü kabul ediyor).
  `UNITY_LICENSE` env'i kasıtlı olarak set edilmiyor (stale .ulf path sorunu yaratabiliyor).
- **`buildsPath: Builds` girdisi eklendi.** Unity'nin kendisi build'i başarıyla tamamlıyordu
  ("Build Finished, Result: Success") ama game-ci CLI'ın kendi doğrulama adımı çıktıyı varsayılan
  `build/` klasöründe arıyordu; `BuildScript.cs` ise `Builds/` (büyük B) klasörüne yazıyor. Bu girdi
  ikisini eşitliyor.
- **`BuildScript.cs` artık "Build succeeded!" ve "Build results" bloğunu bire bir game-ci formatıyla
  yazdırıyor.** Gerçek Unity build'i baştan beri başarılıydı ("Build Finished, Result: Success."),
  ama game-ci CLI'ın `validateBuild` adımı Unity'nin sonucuna değil, kendi varsayılan BuildScript'inin
  log'a yazdığı özel satırları (`Build succeeded!`, `Errors:`, `Size:` vb.) arıyor. Özel `buildMethod`
  kullanan her proje bunları kendi yazdırmak zorunda — bkz. game-ci/documentation/example/BuildScript.cs.
- **WebGL `decompressionFallback` açıldı.** GitHub Pages statik barındırma olduğu için `.gz` dosyalarını
  `Content-Encoding: gzip` header'ı olmadan servis ediyor, tarayıcı bunu açamayıp hata veriyordu. Bu ayar
  tarayıcıya gömülü bir JS ile sıkıştırmayı kendi açtırıyor; sunucu tarafında bir şey gerekmiyor.
- **WebGL `dataCaching` kapatıldı.** Unity 6000.0.35f1–41f1 arasında (bizim sürüm: 6000.0.36f1) `dataCaching`
  + `decompressionFallback` birlikte açıkken bilinen bir Unity hatası `loader.js`'i
  "Cannot read properties of undefined (reading 'match')" ile çöktürüyor (düzeltme: 6000.0.42f1).
  `dataCaching` sadece Unity'nin kendi IndexedDB cache katmanı; kapatmak oyunun çalışmasını etkilemiyor,
  sadece tekrar ziyaretlerde biraz daha az agresif cache'leniyor.

- **GitHub Pages dağıtımı** resmi `actions/upload-pages-artifact` + `actions/deploy-pages` akışıyla
  kuruldu. Repo ayarlarında Pages kaynağının "GitHub Actions" olması gerekiyor (bkz. kullanıcıya iletilen adımlar).
- **Backend barındırma (Cloudflare Workers vs. Vercel Functions):** M6'da karara bağlanacak, henüz seçilmedi.
- **Unity lisans aktivasyonu:** `game-ci/unity-request-activation-file` action'ı kaldırıldı — Unity, Personal
  lisanslar için offline `.alf`/`.ulf` aktivasyonunu artık desteklemiyor (bu akış Enterprise/Industry'ye
  indirgendi). Bunun yerine CI, sadece `UNITY_EMAIL` + `UNITY_PASSWORD` secret'larıyla her çalışmada
  Unity'nin sunucusuna karşı **online** aktivasyon yapıyor; `.ulf` dosyasına hiç gerek yok. Unity hesabında
  2FA açıksa bu otomatik giriş başarısız olur — gerekirse 2FA'sız ayrı bir Unity hesabı kullanılmalı.
- **Test klasörü konumu:** Prompt §8'de `Tests/{EditMode,PlayMode}` repo kökünde gösterilmişti, ama Unity
  sadece `Assets/` (ve paketler) içindeki dosyaları import eder — kökteki `Tests/` klasörü Editor'e tamamen
  görünmezdi (CI'da "0 tests" olarak sessizce geçti, hata vermedi). Bu yüzden `Assets/Tests/EditMode` ve
  `Assets/Tests/PlayMode` olarak taşındı; bundan sonraki tüm testler buraya eklenmeli.
- **Git LFS:** `.gitattributes` ileride gelecek binary asset türleri (png/fbx/glb/wav/...) için LFS
  filtrelerini şimdiden tanımlıyor. M1'de LFS'ye giren bir dosya yok.

## M2 — Zıplayan Toplar modu

- **HP etiketleri `TextMesh` (legacy 3D text) ile, HUD/level-end ekranları `UnityEngine.UI.Text` ile.**
  TextMeshPro'ya geçmedim çünkü "TMP Essential Resources" içe aktarımı normalde Editor'de tıklanan bir
  menü eylemi; bunu -batchmode'da güvenilir şekilde kod yoluyla yapmanın net bir public API'si yok.
  `Text` ve `TextMesh` Unity'nin yerleşik "LegacyRuntime.ttf" fontunu kullanıyor, içe aktarma gerektirmiyor.
  TextMeshPro'ya geçiş, UITheme ile birlikte M5/M6 UI fazında ele alınacak.
- **Top-oyuncu ve top-top çarpışmaları gerçek fizik (Rigidbody + bouncy PhysicsMaterial), mermi-top
  çarpışması trigger.** Oyuncunun collider'ı da trigger (fiziksel itme yok, sadece hasar/can kaybı).
- **Coin saklama:** `CoinWallet` şu an basit `PlayerPrefs` int'i. Sürüm numaralı JSON save/migration
  sistemi M6'da gelecek; o zaman bu veri oraya taşınacak.
- **Mod rotasyonu henüz yok:** M2 kapsamında her seviye sadece Zıplayan Toplar modu. §4'teki mod
  rotasyonu kuralı M3'te Bloklar ve Yılan modları eklenince bir rotasyon sistemiyle uygulanacak.
- **Ekonomi basitleştirildi:** Her yok edilen top (kademesi fark etmeden) 1 coin veriyor. Daha ayrıntılı
  ödül/denge ayarı ilgili milestone'larda (M5/M6/M7) gelecek.
- **Fizik ayarları (bounciness, hız çarpanları) ilk tahmin; gerçek playtest geri bildirimiyle ince ayar
  yapılacak.**
- **Playtest geri bildirimi sonrası (ilk oynanış denemesi):** Toplar çok hızlıydı, birbirine çarpıyordu ve
  her sekişte rastgele yükseklik kazanıp/kaybediyordu. Çözüm:
  - Toplar artık ayrı bir fizik katmanında (`Physics.IgnoreLayerCollision`) — birbirleriyle hiç çarpışmıyor,
    sadece yer/duvarlarla.
  - Sekme artık Unity'nin `PhysicsMaterial.bounciness` değerine değil, `BallTarget.OnCollisionEnter`'daki
    deterministik hız-aynalama koduna dayanıyor: çarpma yüzeyinin normaline göre ilgili eksendeki hız tam
    korunarak aynalanıyor. Bu sayede her top, enerjisi hiç değişmeden fırlatıldığı yüksekliğe/hıza her
    sekişte geri dönüyor — rastgelelik yok, PhysicsMaterial sadece çift sekme yapmasın diye bounciness=0.
  - Zıplama yüksekliği artık `v0 = sqrt(2 * g * height)` formülüyle doğrudan isteneni veriyor
    (`bounceHeightMin/Max`), genel hız çarpanı ciddi şekilde düşürüldü (`horizontalSpeedMin/Max`,
    `speedPerLevel/speedLevelCap`), §4'teki genel "speed" bloğu bloklar/yılan için ayrı tutuldu.
  - Karakter takip hassasiyeti (`followSharpness`) 12 → 25'e çıkarıldı, daha anlık tepki için.
- **"Toplar yere düşünce zıplamıyor, düşüp kalıyor" hatası (2 denemede düzeldi):**
  1. İlk tahmin: `collision.GetContact(0).normal`'ın işaretine güvenmek yanlış yöne zıplatıyor
     sanmıştım — işarete bakmadan her zaman yukarı zıplayacak şekilde değiştirdim ama sorun devam etti.
  2. Gerçek neden: `OnCollisionEnter` çağrıldığında Unity'nin fizik çözücüsü çarpışmayı **zaten çözmüş**
     oluyor (`PhysicsMaterial.bounciness = 0` olduğu için hızı sıfırlamış) — ben de script içinde
     `_rigidbody.linearVelocity`'yi okuyunca zaten sıfırlanmış hızı "aynalıyordum" (sıfırı aynalamak
     sıfır veriyor). Çözüm: çarpma anındaki (çözümden önceki) gerçek hızı veren
     `collision.relativeVelocity`'yi kullanmak. Ground/Wall'lar statik (Rigidbody'siz) olduğu için bu
     değer doğrudan topun çarpma anındaki kendi hızına eşit oluyor.

## M3 — Bloklar ve Yılan modları, mod rotasyonu, power-up'lar

- **Tüm hedef türleri (`BallTarget`, `FallingBlockTarget`, `SnakeSegment`) `IDamageable` arayüzünü
  uyguluyor**, `Bullet` tek bir `GetComponent<IDamageable>()` ile hepsini vurabiliyor.
- **Mod rotasyonu saf/deterministik bir fonksiyon** (`ModeSelector.GetModeForLevel`): aynı seviye
  numarası her çağrıldığında aynı modu döndürür (1'den o seviyeye kadar yeniden simüle ederek).
  Ağırlıklar ve "forcedBallsUntilLevel"/"maxRepeat" balance.json'dan okunuyor.
- **Yılan modu basitleştirildi:** Gerçek bir "takip eden" path-history sistemi yerine, her segmentin
  X sapması kendi O ANKİ dünya Y konumunun bir sinüs fonksiyonu — zincir indikçe segmentler görsel
  olarak kıvrılıyor ama gerçek bir "geçmiş yol" hafızası yok. Segment öldüğünde listeden çıkarılıp
  kalan segmentlerin index'leri bir sonraki frame'de otomatik kayıyor (ani değil, yumuşak kapanma
  animasyonu yok — polish fazında eklenebilir).
- **Bloklar modunda "silah parçası" ödülü yok** (Ekipman sistemi henüz M5'te gelmedi). Buz kutusu
  ödülleri şimdilik: coin veya power-up (bomba/hızlı atış/çift atış/mıknatıs).
- **Çatlak efekti prosedürel** (hasar arttıkça materyal rengi koyulaşıyor), gerçek çatlak dokusu asset
  taraması sırasında eklenecek.
- **Bölünme sayısı artık topun büyüklüğüne bağlı (oynanış geri bildirimi sonrası):** Sabit
  `maxSplitGenerations` (3) her topu aynı sayıda böldüğü için büyük/küçük top farketmeksizin "4-5 kere
  bölünüyor" hissi yaratıyordu — asıl istenen "büyük top daha çok, küçük top daha az bölünsün" idi. Bu
  zaten `minHpToSplit` eşiğiyle doğal olarak sağlanıyordu (HP yarıya inerek eşiğin altına düşünce durur);
  `minHpToSplit`'i 3'ten 8'e çıkarıp `maxSplitGenerations`'ı 3'ten 6'ya (sadece çok yüksek seviyelerde
  patolojik 2^N patlamasını önleyen bir güvenlik sınırı olarak) gevşettim — pratikte artık asıl sınırlayıcı
  HP büyüklüğü, sabit kademe sayısı değil.
- **Mermi hasarı 8'den 1'e, ateş hızı 4'ten 10/sn'ye düşürüldü/çıkarıldı:** Kullanıcı HP rakamının
  "birer birer" azalmasını ve ateşin "seri" hissetmesini istedi; tek mermi başına yüksek hasar yerine çok
  sayıda düşük hasarlı mermi bu hissi veriyor. Toplam DPS benzer kalabilir ama rakamın akıcı azalması
  önemliydi.
- **Coin'ler artık gerçek "pickup" nesneleri** (M2'de anında cüzdana ekleniyordu): toplar/bloklar/yılan
  segmentleri öldüğünde bir `CoinPickup` düşürüyor, bu da Mıknatıs power-up'ının mantıklı olması için
  gerekliydi.
- **Kritik tespit: `CoinPickup`/`PowerUpPickup`'ta da aynı "iki Rigidbody'siz trigger collider
  birbirini görmüyor" hatası vardı** (Bullet-vs-FallingBlock'ta M3'te bulduğum hatanın aynısı) — oyuncunun
  collider'ı da Rigidbody'siz trigger olduğu için bu pickup'lar muhtemelen hiç toplanamıyordu. Her ikisine
  de kinematic Rigidbody eklendi.

## M4 — Boss'lar

- **4 boss tasarımı şimdilik sadece renk/ölçekle ayrışıyor** (Crimson/Violet/Ember/Teal), gerçek 3D
  modeller asset taraması fazında eklenecek. Mini-boss aynı tasarım setini küçük ölçekte kullanıyor.
- **Boss/mini-boss seviyeleri normal mod rotasyonunu (`ModeSelector`) geçersiz kılıyor:** Her 10. seviye
  boss, 10'un katı olmayan her 5. seviye mini-boss — bu kontrol `LevelManager.StartLevel`'da
  `ModeSelector.GetModeForLevel`'dan önce yapılıyor. Boss tasarım döngüsü `level/10 % 4` (tam boss) /
  `level/5 % 4` (mini) ile ilerliyor.
- **HP bar'ı** iki düz Cube (arka plan + dolum) ile, dolum X ekseninde ölçekleniyor — gerçek bir
  Slider/Image UI bar'ı değil, dünya-uzayında basit bir prosedürel bar (polish fazında gerçek asset/UI'a
  geçebilir).
- **Hareket kalıbı basitleştirildi:** Boss her zaman sürekli yatay salınım yapıyor (taban hareket); bunun
  üstüne periyodik olarak sırayla (dalış / nişanlı mermi yağmuru / minyon çağırma) tetikleniyor — spesifik
  "şu anda sadece dalış yapıyor, hiç ateş etmiyor" gibi ayrık fazlar yerine hepsi aynı döngüde dönüşümlü.
- **"Ekstra elmas ve sandık anahtarı" ödülü yok** (sandık sistemi M6'da gelecek) — boss yenilince şimdilik
  bonus coin veriliyor (`boss.coinRewardFull`/`coinRewardMini`, balance.json'dan).
- **Minyon toplar bölünmüyor** (`BallTarget.Initialize` ile `childPrefab=null` geçiliyor) — kaos
  yaratmasın diye kasıtlı, gerçek "zıplayan toplar" modundaki toplarla karıştırılmamalı.
- **Bölünme sınırı tekrar ayarlandı (2. playtest turu):** Kullanıcı "boss'a ulaşmak imkansız, mermiler
  daha hızlı atmalı, sayılar daha hızlı düşmeli" dedi ve bölünme sayısının topun büyüklüğüne göre açıkça
  kademeli olmasını istedi (64 altı en fazla 3, üstü en fazla 4 — `minHpToSplit` eşiği zaten "bazıları
  daha az bölünüp kaybolabilir" varyasyonunu sağlıyor). Tek global `maxSplitGenerations` yerine
  `smallBallHpThreshold`/`maxSplitGenerationsSmall`/`maxSplitGenerationsLarge` eklendi
  (`BallSplitMath.MaxGenerationsForStartHp`, topun KENDİ `_startHp`'sine göre hesaplanıyor — ebeveyninin
  değil). Ayrıca `fireRate` 10'dan 20/sn'ye çıkarıldı (hem "daha hızlı ateş" hem seviyelerin daha çabuk
  bitip boss'a ulaşılabilmesi için); `bulletDamage` 1'de bırakıldı (rakam birer birer azalma hissi kalsın).
- **"Toplar zamanla ivme kaybedip olduğu yerde zıplamaya başlıyor" (3. playtest turu):**
  `OnCollisionEnter`'da her çarpışmada sadece "sekme eksenini" (yer için Y, duvar için X) düzeltiyordum;
  diğer eksen Unity'nin kendi sürtünme çözümünün bıraktığı (hafifçe azalmış) değerde kalıyordu — yüzlerce
  sekişte bu birikip yatay hızı sıfırlıyordu. Düzeltme: artık `collision.relativeVelocity`'nin TÜMÜNÜ
  (iki ekseni de) temel alıp sadece ilgili ekseni ters çeviriyorum; diğer eksen de sürtünmeden
  etkilenmemiş çarpma-öncesi değerinden geliyor.
- **"Bölünen parçalar ebeveynin yüksekliğini almalı":** `SpawnChild` çocuklara sabit bir hız
  (`(dir*2.5, 3, 0)`) veriyordu, ebeveynin o anki fırlatma hızını değil. Artık `BallTarget` kendi
  `_launchVelocity`'sini saklıyor ve bölününce çocuklara aynı dikey hızı (= aynı zıplama yüksekliği,
  enerji-koruma sayesinde ömür boyu sabit kalıyor) ve aynı yatay hız büyüklüğünü (yön sol/sağ ayrılıyor)
  devrediyor — bir topun tüm soyu aynı yükseklikte zıplıyor.
- **Mermi hızı 14'ten 20'ye, ateş hızı 20'den 28/sn'ye çıkarıldı** (3. playtest turu, "biraz daha artır").
- **"Toplar çapraz olarak hep aynı yere düşüp geliyor" (4. playtest turu):** Önceki turda enerjiyi TAM
  koruyan sekme, topu matematiksel olarak mükemmel periyodik bir yörüngeye hapsetti (sürtünme/kayıp
  olmadığı için aynı açı+hızla sekince kutunun içinde tıpatıp aynı çapraz yolu sonsuza dek tekrarlıyor —
  klasik "bilardo topu" rezonansı). Çözüm: yükseklik (dikey hız) hâlâ tam korunuyor, ama her sekişte
  yatay hıza küçük bir rastgelelik (`Random.Range(0.88f, 1.12f)`) ekleniyor; bu da yörüngeyi kırıp
  hareketi doğallaştırıyor. Savrulmayı önlemek için yatay hız, topun kendi fırlatma hızının
  %50-%150 aralığında clamp'leniyor.

## M5 - Karakter ve kusanma sistemi

- Ulti, kusanma slotu degil, basit bir secim. PROMPT S5'teki slot listesi (Silah/Sapka/Mont/
  Pantolon/Ayakkabi/Aksesuar/Drone) Ulti'yi icermiyor; UltimateController.SelectedUltimate
  PlayerPrefs'te tutulan tek bir enum secimi (varsayilan Dev Lazer). Secim ekrani henuz yok (M6
  meta fazinda bir ayarlar/secim UI'i eklenebilir); simdilik sabit varsayilanla calisiyor.
- JsonUtility enum alanlarini guvenilir parse etmiyor (Unity surumune gore davranisi belgesiz/
  degisken), bu yuzden items.json'daki tum enum alanlari (slot/rarity/weaponType/droneType/stat)
  string olarak tutulup ItemsConfig.ParseEnum icinde Enum.TryParse ile elle cevriliyor
  (balance.json'daki sayisal alanlarda bu sorun yok).
- Parca/coin yukseltme formulu (ItemUpgradeMath), S4'teki cost(n) = 20 * 1.15^n formulunun
  item'lara genellenmesi: CoinCostForLevel = baseCoinCost * 1.15^(level-1) * rarityMultiplier,
  FragmentsNeededForLevel = baseFragmentsPerLevel + (level-1)*2. Rarity carpani (Common=1,
  Rare=1.5, Epic=2.25, Legendary=3.375) kendi varsayimim; gercek ekonomi dengesi playtest/M6'da
  ince ayarlanacak.
- Parca kazanimi icin gercek kaynak (buz kutusu/sandik) henuz yok (sandik sistemi M6'da geliyor,
  S6.2). Bunun yerine PlayerInventory.GrantFragmentsForLevelCompletion her seviye bitisinde,
  seviye numarasina gore deterministik rastgele secilmis bir item'a sabit 2 parca veriyor -
  sistemin test edilebilir/ilerletilebilir olmasi icin gecici bir kopru, M6'da gercek ekonomiyle
  degisecek.
- Double Shot power-up'i artik PlayerStats.ExtraBulletCount'a +1 olarak katiliyor (onceki ayri
  "iki mermi yan yana" ozel kod yolu kaldirildi): silah turune gore paralel/yelpaze atisla tutarli
  sekilde birlesiyor, orn. Pompali + Cift Atis aktifken yelpazeye bir pellet daha ekleniyor.
- Kritik hasar carpani sabit 2x (AutoFire.CritDamageMultiplier), item stat'larindan gelen
  CritChance ile carpisip roll ediliyor; ayri bir "kritik hasar" stat'i PROMPT'ta yok, bu yuzden
  eklenmedi.
- Lazer silahi mermi dogurmuyor; LaserBeam periyodik (1/fireRate saniyede bir) sabit damage
  uyguluyor, boylece DPS formulu (damage x fireRate) diger silahlarla ayni kaliyor ve denge
  sistemiyle (S4) tutarli oluyor.
- Drone'larin "aktif yetenegi" ile pasif stat bonusu ayri: her drone item'i PlayerStats uzerinden
  genel bir stat bonusu da verir (orn. Silahli Drone -> Damage), ama kendine ozgu davranisi
  (DroneController) bundan bagimsiz: Silahli = ikinci bir otomatik namlu, Kalkan = periyodik
  (10sn'de bir) Shield power-up'ini tetikler, Para = CoinPickup'ta sabit +1.5m miknatis menzili
  (PlayerStats.IsDroneEquipped).
- Karakter ekranindaki 3D onizleme ve item kartlari hala prosedurel/primitive (capsule/sphere/cube,
  rarity'ye gore renklendirilmis) - gercek CC0 karakter/giysi/silah asset taramasi (Quaternius vb.,
  S9) bu milestone'da da yapilmadi. MISSING_ASSETS.md'ye not edildi; M1-M4'teki ayni gerekceyle
  (asset fazi ayri bir gecis olarak planlaniyor) ertelendi.
- Stat paneli "onceki degere gore fark" gosterimi, ekrani her actiginizdaki ilk degere gore degil,
  son kusan/yukselt eyleminden onceki degere gore: CharacterScreenController her eylemden sonra
  yeni bir StatsSnapshot alip bir onceki ile karsilastiriyor; zamanli bir "2 saniye sonra kaybol"
  efekti yok, bir sonraki eyleme kadar ekranda kaliyor (basitlik icin).
- Ana menu artik "bosluga dokun" degil, iki buton (BATTLE/KARAKTER). Gercek ana ekran (ust bar,
  para birimleri, gorevler, PROMPT S6.1) hala M6'da UITheme ile gelecek; bu sadece Karakter
  ekranina gidebilmek icin gereken minimum navigasyon.

## Asset gecisi (M6 oncesi, kullanici talebiyle one alindi)

- Yol haritasinda asset taramasi M8'e (cila fazi) konulmustu, ama M1-M5'in hepsi placeholder
  primitive'lerle kaldigi icin kullanici oyunun "aptal durdugunu" belirtti ve asset taramasini
  simdi (M6'dan once) yapmaya karar verdik. Bu round sadece oyuncu karakterini kapsiyor; UI/ses/
  boss/silah asset'leri sonraki round(lar)da gelecek (bkz. ASSETS.md "Eksik" notu).
- **Bu makinede Blender, ffmpeg ve ImageMagick kurulu degil** (sadece Windows'un kendi
  convert.exe'si var, ImageMagick degil). PROMPT S9'daki islem adimlari bunun yerine:
  - 3D model pivot/olcek/materyal duzeltmeleri: Blender yerine bir Unity
    `AssetPostprocessor` (`CharacterModelImportSettings.cs`) ile, import aninda kodla.
  - Ses normalizasyonu: ffmpeg yerine kaynak dosyalar (Kenney zaten temiz/normalize) oldugu
    gibi kullanilacak.
  - Sprite sheet kesme: ImageMagick yerine Unity `TextureImporter`/Sprite Editor API'siyle kodla
    (henuz bir sprite sheet islenmedi, ileride gerekirse).
- **Karakter: Kenney "Animated Characters Protagonists" paketi** (CC0) secildi, Quaternius'un
  "Ultimate Modular Men/Women" paketleri yerine — ikincisi sadece Google Drive klasoru olarak
  dagitiliyor (scriptlenebilir dogrudan indirme linki yok), Kenney ise kenney.nl'nin kendi
  `/download-link/<hex>` API'siyle (sayfadaki `data-download-id` = hex("assets/<slug>")) dogrudan
  `curl` ile indirilebiliyor. "Adventurer" (yesil/haki) skin'i secildi; diger 4 skin indirildi ama
  entegre edilmedi.
- **Mecanim (Humanoid/Generic Avatar) yerine Legacy animasyon tipi kullanildi.** Model ve her
  animasyon ayri FBX dosyasi oldugu icin Mecanim Avatar eslestirmesi (ya da "Copy From Other
  Avatar") gerekirdi; bunun yerine tum bu FBX'ler `CharacterModelImportSettings.cs` ile
  `ModelImporterAnimationType.Legacy`'e zorlaniyor ve her animasyon-only FBX'in tek klibi dosya
  adiyla (orn. "run") yeniden adlandiriliyor. `PlayerAnimatorBridge`, sahnede kurulan
  `UnityEngine.Animation` bilesenini klip adiyla `CrossFade()` cagirarak oynatiyor — ne
  AnimatorController ne Avatar kurulumu gerekti. Bu, Unity Editor'e hic erisimimiz olmadigi icin
  (kullanici Editor'u hic acmiyor) Avatar eslestirmesini Inspector'da elle dogrulayamamamizla da
  uyumlu: Legacy, "ayni isim+hiyerarsideki kemikler" varsayimiyla calisiyor, ekstra kurulum yok.
  `materialImportMode = None` ayarlandi (FBX'in kendi/eksik materyal referanslarindan pembe
  "missing material" cikmasin diye), materyal kodla (skin PNG + URP/Lit shader) atanıyor.
- **"Ates etme" animasyonu surekli donguyle (loop) oynuyor, mermi basina tetiklenmiyor:** oyuncu
  pratikte her zaman otomatik ates ettigi icin (balance.json'da fireRate=28/sn) "shoot" klibini
  tek atis basina Play() etmek anlamsiz/titrek olurdu; bunun yerine karakter hareket etmiyorken
  varsayilan olarak "shoot" dongusu, hareket ederken "run" dongusu oynuyor. "Hasar alma" icin ayri
  bir klip yok, "punch" odunc alindi (kisa bir "flinch" hissi versin diye); "zafer" icin ayri bir
  klip henuz yok (indirilen "jump" klibi bu round'a dahil edilmedi, M6/M8'de eklenebilir).
- **Karakterin tam yukseklik/pivot olcusu dogrulanamadi** (Unity Editor'e erisim yok, gorsel
  kontrol ancak WebGL build'de mumkun). `CapsuleCollider` eski capsule ile ayni boyutlarda
  (height=2, radius=0.4, merkez=0) birakildi, model `(0,-1,0)` yerel pozisyonunda (ayaklarin
  capsule'un altiyla hizalanmasi varsayimiyla) yerlestirildi. Top fizigindeki gibi, playtest
  geri bildirimine gore (konum/olcek/yon) ince ayar gerekebilir.
- **Animasyon kablolamasi bu round'da iptal edildi (CI'da tespit edildi):** `PlayerAnimatorBridge`
  + 5 ayri FBX'ten (`idle/run/shoot/death/punch`) klip cekip tek bir `Animation` bilesenine
  `AddClip` ile eklemek, her klip icin `[Error] Source and Destination Types do not match`
  logluyor (EditMode testleri bunu hata sayip SceneBuilderTests'i kirdi). Kok neden netlesmedi -
  denenen ama isinin cozmedigi sey: `visual.AddComponent<Animation>()` zaten Legacy FBX'in
  kendi otomatik eklenen Animation bilesenine carpisiyordu (bu kismi `GetComponent<Animation>() ??
  AddComponent<Animation>()` ile duzelttik), ama `AddClip` hatasi bundan sonra da surdu. Olasi
  sebep: ayri FBX dosyalarinin transform hiyerarsi/isimlendirmesi (model dosyasindaki ile
  animasyon-only dosyalardaki root/iskelet adlari) birebir eslesmiyor olabilir. **Su an icin
  karakter animasyonsuz (statik bind pose) duruyor** - `BuildPlayerVisual` sadece modeli
  kusanip skin materyalini atiyor, `PlayerAnimatorBridge`'i hic eklemiyor. Dosyalar
  (`CharacterModelImportSettings.cs`, `PlayerAnimatorBridge.cs`, 5 animasyon FBX'i) repoda duruyor;
  ileride tekrar denenecekse once Unity'nin Inspector'inda (gercek Editor erisimiyle) iki FBX'in
  hiyerarsisini karsilastirmak ya da Mecanim Generic + Avatar Mask yaklasimina gecmek denenebilir.
