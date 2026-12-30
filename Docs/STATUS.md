# Development status

Last updated: Godot 4.8 migration started

## Active Godot project

- Godot 4.8 stable project at the repository root
- OpenXR enabled for standalone XR startup
- Meta Quest Android export preset with Gradle build, OpenXR mode, ARM64 only, and Quest 3 feature target
- Compatibility renderer selected for Android-based XR
- Runtime-generated world-space quiz panel and simple 3D lobby
- XR Origin with left/right tracked controllers
- Visible controller-attached hand placeholder meshes
- Right-controller ray line and trigger-click selection
- Mouse-ray fallback for desktop preview
- Quiz Rush and Treasure Trivia local rounds
- Five sample questions with answer explanations
- Fishing Frenzy preview with a central pool and six separate docks
- Local token wallet, personal best, and daily reward saved to user storage
- GitHub Actions workflow is being changed to download Godot and its export templates, fetch the Meta OpenXR vendor add-on, install Android build tools, and export a Quest APK

## Not implemented / not verified

- A successfully exported, installed, or Quest-tested APK
- Actual articulated optical hand tracking
- Online accounts, room codes, matchmaking, hosted lobbies, or synchronized multiplayer
- Working voice chat in Godot; the older Vivox scripts are Unity-only and are not connected to this project
- Match-wide voice rooms, push-to-talk, participant mute/block, and reporting in the Godot version
- Question-set creator, import/export, and public question library
- Production character models, animations, sound, maps, cosmetics, inventory, and shop
- Server-authoritative tokens, profiles, and leaderboards
- Public voice moderation and safety systems

## Migration note

The old Unity `Assets/`, `Packages/`, and `ProjectSettings/` content is retained for reference during migration. Godot's active entry point is `project.godot`, with the main scene at `scenes/main.tscn`. The Godot workflow must not invoke Unity or require Unity license secrets.

No Godot APK has been verified yet. Do not describe the game as online or voice-enabled until those systems are implemented, connected to a real backend, and tested with multiple clients on Quest hardware.
