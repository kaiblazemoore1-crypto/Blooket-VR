# GitHub Actions Android APK workflow

The workflow file is `.github/workflows/build-quest-apk.yml`.

## What triggers a build

- A manual run from the repository's **Actions** tab (**Actions → Build Blooket VR Unofficial APK → Run workflow**)

The workflow is intentionally manual-only while the Unity project and Quest runtime are being validated. New commits do not automatically queue or cancel an APK build.

The job uses GameCI Unity Builder to run the Unity Editor in CI, configure the Android ARM64/OpenXR player, generate the startup scene, and build an IL2CPP APK. The APK is uploaded as an artifact named `Blooket-VR-Unofficial-Quest3-APK` and is retained for 14 days.

## Configure Unity credentials (required)

GitHub Actions cannot activate Unity without a valid license. Add the appropriate values to the repository's Actions secrets:

1. Open this repository on GitHub.
2. Go to **Settings → Secrets and variables → Actions**.
3. Choose **New repository secret** for each required value.
4. Never place license contents, account passwords, or serial keys in source files or chat messages.

### Unity Personal license

Add these three secrets:

- `UNITY_LICENSE`: the full contents of your activated Unity `.ulf` license file
- `UNITY_EMAIL`: the email address for the Unity account
- `UNITY_PASSWORD`: the password for the Unity account

GameCI's current activation guide explains how to activate Unity locally and locate the `.ulf` file: https://game.ci/docs/github/activation/

### Unity Professional license

For a Professional license, add:

- `UNITY_SERIAL`: your Unity serial
- `UNITY_EMAIL`: the email address for the Unity account
- `UNITY_PASSWORD`: the password for the Unity account

Use the method matching the license type. Do not post these values in an issue, commit, or chat.

## Download the APK

After a successful run:

1. Open the repository's **Actions** tab.
2. Select the completed **Build Blooket VR Unofficial APK** run.
3. Under **Artifacts**, download `Blooket-VR-Unofficial-Quest3-APK`.
4. Extract the artifact archive to get `Blooket-VR-Unofficial-Quest3.apk`.

The artifact is a development APK. It is not a verified release until the build is Unity-compiled and tested on a physical headset. Vivox voice also requires the Unity project to be linked to a Dashboard project with Vivox enabled.

## Build troubleshooting

- **Missing secrets:** configure the three secrets for the matching license type above.
- **Unity activation failure:** confirm the license file is active and matches the account credentials. Follow GameCI's activation guide.
- **Package or compile failure:** open the project in Unity 2022.3 LTS and resolve compile/import errors; the CI log contains the failing step and Unity editor output.
- **XR not active in headset:** verify OpenXR Android loader and Meta Quest features are enabled by the build entry point; a successful Android compile alone does not prove VR functionality.
- **Vivox is not connecting:** link the Unity project to a Unity Dashboard project, enable Vivox Voice and Text Chat, and set its Environment to Automatic. See [VOICE_CHAT.md](VOICE_CHAT.md).
