# Blooket VR Unofficial

An unofficial, fan-made educational quiz game project for standalone VR, initially targeting Meta Quest 3.

> **Unofficial project:** This is an independent project and is not affiliated with, endorsed by, or sponsored by Blooket. It uses original code and is intended to use original 3D assets, game modes, and interface design. It does not connect to private Blooket services or use Blooket accounts.

## Current build status

The first Unity prototype foundation is committed. It includes a runtime-generated lobby, a game-mode picker, a five-question local quiz, answer feedback, score tracking, and a results screen. It supports mouse interaction for Editor testing and includes a first-pass XR controller ray input path.

This is source code, not a finished APK. The Unity project has not yet been opened, compiled, or tested on a physical Quest headset.

## Target platform

- Meta Quest 3 standalone
- Unity 2022.3 LTS baseline
- Android ARM64 (arm64-v8a)
- Installable APK as the intended release format

## Quick start

1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository and open it in Unity Hub.
3. Allow Unity Package Manager to resolve `Packages/manifest.json`.
4. Choose **Blooket VR Unofficial → Create Starter Scene** from the Unity menu.
5. Press Play to test the local quiz using the mouse.

See [Docs/QUEST_SETUP.md](Docs/QUEST_SETUP.md) for Quest XR setup and controller testing notes.

## Planned game features

- VR lobby, player profiles, and room browser
- Host and join multiplayer rooms using room codes
- Create, browse, and publish community question sets
- Multiple original quiz game modes
- 3D quiz boards, interactions, and game feedback
- Original block-style characters and cosmetic customization
- Earnable tokens for match participation and wins
- Cosmetic marketplace using earned in-game currency
- A free daily reward wheel; no paid random-reward purchases
- Special event modifiers and bonus-round effects
- Match history, stats, and leaderboards

Planned features are not claims that the systems are already implemented. See [Docs/STATUS.md](Docs/STATUS.md).

## Build and release

The intended release artifact is:

`Builds/Blooket-VR-Unofficial-Quest3.apk`

A valid Quest APK still requires XR project configuration, Android ARM64 build settings, a Unity build environment/license, signing configuration, and physical-device testing. No APK has been built yet. Signing secrets should be stored in GitHub Actions secrets, never committed to this repository.

## Intellectual property and service boundaries

This is an unofficial fan project. It may use the broad concept of educational quiz games, but it must not copy Blooket's logo, proprietary art, exact interface, characters, or source code. It will use its own game modes, names, assets, and backend. It will not attempt to access or impersonate private Blooket servers.
