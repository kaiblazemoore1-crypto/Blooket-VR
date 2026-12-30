# Quiz Realms VR

An original, standalone VR quiz-game project targeting Meta Quest 3 / Android ARM64. It takes broad inspiration from classroom quiz games, but uses original branding, UI, code, characters, levels, and reward presentation.

## Current repository status

This repository starts with a **local playable prototype foundation**, not a finished online game. The first milestone is a VR-ready quiz loop: menu, sample question set, laser-pointer answer selection, visible controller-following hands, match results, bonus-event feedback, a local token wallet, and a daily reward wheel. These local systems are prototypes and are not secure multiplayer economy services.

Online hosting/joining, published level browsing, cross-device accounts, voice chat, moderation, server-authoritative rewards, and a production marketplace require a deployed backend and service credentials. They must not be represented as working until implemented and tested.

## Target

- Meta Quest 3 (Android ARM64 / arm64-v8a)
- Unity 2022.3 LTS
- Android APK output
- OpenXR / XR Interaction support (enable the Android OpenXR loader in Unity Project Settings before a device build)

## Build

1. Open this project in Unity **2022.3.22f1**.
2. Install Android Build Support (SDK/NDK + OpenJDK) through Unity Hub.
3. In **Project Settings → XR Plug-in Management**, enable **OpenXR** for Android, then configure the Meta Quest feature group / controller interaction profile as appropriate for your installed OpenXR package version.
4. Switch the build platform to Android and set the architecture to **ARM64**.
5. Build the project. The editor build helper also generates a bootstrap scene and configures the Android package identifier.

### GitHub Actions APK build

The workflow at `.github/workflows/android-apk.yml` builds an APK when manually dispatched. Add the following repository Actions secrets from a Unity license you are authorized to use:

- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

Then open **Actions → Build Android APK → Run workflow**. The APK is uploaded as a workflow artifact. A successful CI compile is not proof of Quest runtime compatibility; install and test on the target headset.

## Controls

- Aim with the right controller; a visible laser ray points at UI choices.
- Press the right trigger to select.
- Both tracked controller positions are represented by simple visible in-game hand models.

## Current prototype features

- Quick local quiz round with four answer choices.
- Built-in sample questions.
- Quiz Sprint and Treasure Run prototype rule variants.
- Random Gold Rush / Double Gold / Triple Gold style bonus announcements.
- Match result and local Block Token reward.
- Local daily reward wheel (once per device-local calendar day).
- Basic local market screen and level browser placeholders.

## Not yet implemented

Real multiplayer rooms, join codes, user accounts, cloud question-set publishing, trusted public level discovery, synchronized game modes, voice chat, anti-abuse moderation, and server-authoritative currency / marketplace transactions. These need backend services, privacy and safety controls, and integration testing. Local PlayerPrefs data is only for prototyping and can be edited or reset by the device owner.

## Project identity

The project name is **Quiz Realms VR**. It is not affiliated with or endorsed by Blooket. Do not use Blooket's logos, proprietary art, private APIs, or server infrastructure without permission.
