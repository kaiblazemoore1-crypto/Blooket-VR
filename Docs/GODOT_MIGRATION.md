# Godot migration notes

The active game runtime is now Godot 4.8.

## Project layout

- `project.godot`: Godot project configuration and OpenXR startup.
- `scenes/main.tscn`: XR Origin, camera, and left/right controllers.
- `scripts/game.gd`: offline game loop, world-space quiz UI, controller ray, quiz modes, Fishing Frenzy dock preview, and local progress.
- `export_presets.cfg`: Meta Quest Android/OpenXR/ARM64 export preset.
- `.github/workflows/main.yml`: CI build and artifact upload.

The legacy Unity source is not loaded by Godot and is retained only to make the migration history traceable. The old Unity workflow should stay disabled/removed.

## Quest export configuration

The Android export uses OpenXR and the Gradle build option because Android XR projects need the appropriate headset OpenXR loader. The Quest preset targets ARM64 and selects Quest 3 support. The OpenXR Vendors add-on is downloaded in CI from its official release and inserted into `addons/godotopenxrvendors` before the project is imported.

For Android-based XR, the project uses the Godot Compatibility renderer while the Quest export is being validated. See the official Godot 4.8 Android XR deployment notes before changing that renderer or the vendor plugin.

## Build

A push to `main` triggers the Godot workflow. The runner:
1. Checks out the repository.
2. Installs JDK 17 and the Android SDK/NDK components.
3. Downloads Godot 4.8 stable and matching export templates.
4. Downloads the Godot OpenXR Vendors add-on.
5. Imports the project and exports the `Meta Quest` Android preset.
6. Verifies and uploads `build/Blooket-VR-Godot-Quest3.apk`.

The workflow does not require Unity licenses. A queued job still depends on GitHub assigning a runner.

## Current functional boundary

The prototype is offline. The local quiz, sample set, local token wallet, daily reward, simple character placeholder, controller ray, and dock preview are included in source. Online rooms, voice chat, community question sets, moderation, and production assets are not implemented in Godot yet.
