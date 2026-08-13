# JAMPALIA 2D VEA

2D-платформер (Unity 6). Репозиторий: `C:\git\2DPlatformerAV`.

| | |
|--|--|
| Имя на лаунчере (`productName`) | **JAMPALIA 2D VEA** |
| Android application id | `com.densappstudio.jampalia2dvea` |
| Файл APK | `com.densappstudio.jampalia2dvea.apk` (корень проекта) |
| C# namespace | `Jumpalia2DVEA` |
| Меню Unity | **JAMPALIA2DVEA** |
| Версия (после последней сборки) | `5.1.11`, Bundle Version Code `11` |
| Сцены в билде | `MainMenu` + `Level1`…`Level7` |

После ребрендинга это **новое** приложение на Android. Старый пакет `com.densappstudio.jumpalia2d` не обновляется — его можно удалить вручную.

## Документация

- [Мультиязычность](Docs/I18N.ru.md) — языки, JSON, шрифты, как добавить язык или строку
- Релизный APK: [`C:\git\pipeline\2dplatformerav\RELEASE_PIPELINE.ru.md`](file:///C:/git/pipeline/2dplatformerav/RELEASE_PIPELINE.ru.md) · [EN](file:///C:/git/pipeline/2dplatformerav/RELEASE_PIPELINE.en.md)
- Установка по USB: [`ADB_PIPELINE.ru.md`](file:///C:/git/pipeline/2dplatformerav/ADB_PIPELINE.ru.md)
- Отправка по Bluetooth: [`BLUETOOTH_DEPLOY_PIPELINE.ru.md`](file:///C:/git/pipeline/2dplatformerav/BLUETOOTH_DEPLOY_PIPELINE.ru.md)

## Сборка и установка

Unity Editor должен быть **закрыт** (нет `Temp\UnityLockfile`). Нужен `Tools/keystore.local.ps1` с `$KeystorePassword`. Debug-подпись запрещена.

```powershell
# Только APK в корень проекта
powershell -ExecutionPolicy Bypass -File Tools\build_apk.ps1

# Сборка + установка по USB (adb install -r)
powershell -ExecutionPolicy Bypass -File Tools\install_apk_adb.ps1
powershell -ExecutionPolicy Bypass -File Tools\install_apk_adb.ps1 -Phone pova
powershell -ExecutionPolicy Bypass -File Tools\install_apk_adb.ps1 -Phone camon

# Уже собранный APK
powershell -ExecutionPolicy Bypass -File Tools\install_apk_adb.ps1 -SkipBuild
```

Агент Cursor: «собери APK», «установи APK», «отправь APK» — см. `.cursor/rules/`.

## Меню Unity

```
JAMPALIA2DVEA
├── Build Release APK (project root)
├── Create Main Menu Scene
├── Sync Campaign Build Settings
└── Android
    ├── Install APK via ADB (USB)
    ├── Build and Install APK via ADB (USB)
    ├── Deploy APK via Bluetooth
    └── Build and Deploy APK via Bluetooth
```
