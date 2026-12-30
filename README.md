# Blooket VR Unofficial

An independent educational quiz-game prototype for standalone VR, targeting Meta Quest 3.

> **Unofficial project:** This is not affiliated with, endorsed by, or sponsored by Blooket. It uses original code, art, characters, and interface design. It does not connect to private Blooket services or use Blooket accounts.

## Active engine and Quest target

The active game is **Godot 4.8 stable** with OpenXR and an Android ARM64 export preset for Meta Quest 3. The repository also contains legacy Unity source files under `Assets/`; those are not used by the Godot build.

## Current playable prototype

- World-space VR quiz panel in a generated 3D lobby.
- OpenXR XROrigin, tracked Quest controllers, visible controller-attached hand models, and a right-controller ray.
- Trigger selection with a mouse-click fallback for desktop preview.
- Quiz Rush and Treasure Trivia local game modes.
- Five general-knowledge sample questions with explanations.
- Fishing Frenzy dock-and-pool preview.
- Local token wallet, personal best, and one free daily reward.
- Meta Quest Android export preset (OpenXR, Gradle, ARM64, Quest 3 feature).

This is an early offline prototype, not the full online game. It has not yet been successfully exported, installed, or tested on physical Quest hardware.

## Build the Quest APK

Workflow: `.github/workflows/main.yml`

A push to `main` or a manual run from GitHub Actions downloads Godot 4.8, its matching Android export templates, the Meta OpenXR vendor add-on, and Android build tools, then exports:

`build/Blooket-VR-Godot-Quest3.apk`

No Unity license secrets are required. A successful build uploads the APK and SHA-256 checksum as a GitHub Actions artifact. The build must still be installed and tested on a physical Quest 3 before calling it verified.

## Not implemented yet

- Multiplayer rooms, room codes, matchmaking, synchronized players, and cross-platform play.
- Working voice chat; the older Vivox code is Unity-only and is not active in Godot.
- Question-set authoring, importing, online browsing, and publishing.
- Production character/hand models, animations, maps, cosmetics, inventory, and shop.
- Server-authoritative tokens, accounts, and leaderboards.
- Public voice moderation and safety tools.

Do not represent these systems as working until they are implemented and tested. Public voice needs reporting, blocking, muting, moderation, and age-appropriate safeguards before release.

## Intellectual-property boundaries

The game uses broad educational-quiz mechanics with original assets and presentation. Do not copy Blooket logos, exact screens, proprietary art, or source code, and do not attempt to access private Blooket servers.
