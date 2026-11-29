# Ball Ball Slice

Dikey mobil arcade shooter. Unity 6 LTS + URP + C#, tamamen kod/editor-script ile kurulu
(sahneler, prefab'lar, materyaller elle düzenlenmiyor — bkz. `Assets/Editor/Builders/`).

- **Oyun tasarımı:** bkz. `BallBallSlice_PROMPT.md` (proje kökünde değil, geliştirme talimatı olarak ayrı tutuluyor).
- **Kararlar/varsayımlar:** `DECISIONS.md`
- **Eksik asset takibi:** `MISSING_ASSETS.md`
- **WebGL build:** her `main` push'unda otomatik build alınır ve GitHub Pages'e deploy edilir
  (bkz. Actions sekmesi / repo Pages ayarı).
- **Android build:** `v*` tag'lerinde otomatik alınır (bkz. Releases).

## CI

- `.github/workflows/ci.yml`: EditMode+PlayMode testleri, WebGL build, Pages deploy.
- `.github/workflows/release-android.yml`: tag'lerde Android AAB build + GitHub Release.
- Unity Personal lisansı: `UNITY_EMAIL` + `UNITY_PASSWORD` secret'larıyla CI içinde otomatik
  online aktive edilir (Unity artık offline `.ulf` aktivasyonunu desteklemiyor). Bkz. DECISIONS.md.

## Klasör yapısı

```
Assets/_Game/Scripts/{Core,Gameplay,Modes,Bosses,Player,Equipment,Meta,UI,Services,Data}
Assets/_Game/Art, Assets/_Game/Audio, Assets/_Game/Rendering (URP, koddan üretilir)
Assets/Editor/Builders   (SceneBuilder, BuildScript, ProjectSetup)
Assets/Tests/{EditMode,PlayMode}
```
