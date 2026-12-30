# Blooket VR Unofficial

An unofficial, fan-made educational quiz game project for standalone VR, initially targeting Meta Quest 3.

> **Unofficial project:** This is an independent project and is not affiliated with, endorsed by, or sponsored by Blooket. It uses original code and is intended to use original 3D assets, game modes, and interface design. It does not connect to private Blooket services or use Blooket accounts.

## Current development build

The first playable prototype source is now in the repository:

- Runtime-generated 3D lobby and menu
- Quiz Rush and Treasure Trivia local quiz variants
- Five sample questions with answer explanations
- Mouse interaction for Editor testing
- XR controller pose conversion, visible laser line, aim marker, and trigger-only selection
- Visible articulated Quest hand tracking, with controller-attached hand visuals as a fallback
- Local token wallet and personal-best score
- Match completion token rewards
- One free daily token reward claim
- Fishing Frenzy dock-circle preview in the game-mode menu, plus Vivox match voice-chat integration with push-to-talk, local mute controls, and player block hooks

This is an early source-code milestone, not a finished APK. The project has **not yet been opened or compiled in Unity**, and controller alignment has **not yet been tested on a Quest headset**.

## Target platform

- Meta Quest 3 standalone
- Unity 2022.3 LTS
- Android ARM64 (arm64-v8a)
- Installable APK as the intended release format

## Quick start

1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository and open it in Unity Hub.
3. Allow Unity Package Manager to resolve `Packages/manifest.json`.
4. Choose **Blooket VR Unofficial → Create Starter Scene** from the Unity menu.
5. Configure OpenXR for Android and add a Quest-compatible XR Origin/tracked camera rig as described in [Docs/QUEST_SETUP.md](Docs/QUEST_SETUP.md).
6. Press Play to test the local quiz using the mouse, then build and test on a physical Quest after XR setup.

See [Docs/HAND_TRACKING.md](Docs/HAND_TRACKING.md) for Quest hand-tracking setup and testing, and [Docs/VOICE_CHAT.md](Docs/VOICE_CHAT.md) for Vivox setup and Fishing Frenzy match voice.

## Planned game features

- Online rooms, room codes, host/join, and synchronized multiplayer
- Create, browse, and publish question sets
- More original quiz game modes and special event rounds
- Original block-style characters, cosmetics, and player customization
- Earnable tokens, cosmetic shop, and a free daily reward wheel
- Match history, profiles, stats, and leaderboards

See [Docs/STATUS.md](Docs/STATUS.md) for what is implemented and what remains.

## GitHub Actions build workflow

The repository includes a manual-only Android ARM64 build workflow. Start it from the **Actions** tab when you are ready to test a build. Before a build can pass, configure Unity license secrets as explained in [Docs/GITHUB_ACTIONS.md](Docs/GITHUB_ACTIONS.md). A successful run uploads the APK as a 14-day Actions artifact.

The current output is an Android prototype, not a verified VR release; OpenXR and the tracked Quest camera rig still need to be configured and tested.

## Build and release

The intended release artifact is:

`Builds/Blooket-VR-Unofficial-Quest3.apk`

A valid Quest APK still requires XR project configuration, Android ARM64 build settings, a Unity build environment/license, signing configuration, and physical-device testing. **No APK has been built yet.** Signing secrets should be stored in GitHub Actions secrets, never committed to this repository.

## Intellectual property and service boundaries

This is an unofficial fan project. It may use the broad concept of educational quiz games, but it must not copy Blooket's logo, proprietary art, exact interface, characters, or source code. It will use its own game modes, names, assets, and backend. It will not attempt to access or impersonate private Blooket servers.
