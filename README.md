# Blooket VR Unofficial

An independent educational quiz game prototype for standalone VR, targeting Meta Quest 3.

> **Unofficial project:** This is an independent fan project and is not affiliated with, endorsed by, or sponsored by Blooket. It uses original code and original game assets/interface design. It does not connect to private Blooket services or use Blooket accounts.

## Current engine

The active project has been migrated to **Godot 4.8 stable** with OpenXR and an Android ARM64 export preset for Meta Quest 3. The old Unity source files remain in the repository temporarily as migration reference; they are not used by the Godot build.

## Current Godot prototype

- World-space VR quiz panel in a simple 3D lobby
- OpenXR XROrigin, tracked Quest controllers, visible controller-attached hand models, and a right-controller ray
- Trigger-based selection with mouse-click fallback for desktop preview
- Quiz Rush and Treasure Trivia local modes
- Five general-knowledge sample questions with explanations
- Fishing Frenzy preview with a central pool and six separate docks
- Local token wallet, best score, and one free daily reward
- Android export preset for Meta Quest 3 (OpenXR, Gradle build, ARM64)

This is an early playable prototype foundation, not a finished multiplayer game. It has not yet been successfully exported, installed, or tested on physical Quest hardware.

## Build a Quest APK

The repository workflow is:

`.github/workflows/main.yml`

A push to `main` or a manual run from GitHub Actions downloads Godot 4.8, the matching export templates, the Meta OpenXR vendor add-on, and Android build tools, then exports:

`build/Blooket-VR-Godot-Quest3.apk`

No Unity license secrets are required for the Godot build. The Android export uses the Godot 4.8 OpenXR/Gradle path and the Meta Quest 3 preset. A successful workflow uploads the APK as an Actions artifact.

## Current limitations

- Multiplayer rooms, room codes, matchmaking, synced players, and cross-play are not implemented.
- Voice chat is not yet ported to Godot. The old Vivox integration is Unity-only and is not active in this build.
- Question-set authoring and online browsing/publishing are not implemented.
- Cosmetics, shop, inventories, online profiles, and leaderboards are not connected.
- The visible hand meshes are controller-attached placeholders, not articulated optical hand tracking.
- OpenXR export and Quest controller interaction still require an actual APK build and physical Quest 3 test.

## Safety and moderation

Before enabling public multiplayer or voice, add reliable report, mute, block, and moderation systems, clear community rules, and age-appropriate protections. Do not ship public voice rooms until those controls are operational.

## Intellectual property boundaries

This project uses the broad idea of educational quiz games while keeping original assets, names, and interface design. Do not copy Blooket logos, proprietary art, characters, exact screens, or source code, and do not attempt to access private Blooket servers.
