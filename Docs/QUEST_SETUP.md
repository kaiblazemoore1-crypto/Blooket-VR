# Unity and Meta Quest 3 setup

## Open the project

1. Install Unity Hub and Unity Editor **2022.3 LTS** with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository and open the project folder in Unity Hub.
3. Let Unity resolve the packages listed in `Packages/manifest.json`.
4. In Unity, choose **Blooket VR Unofficial → Create Starter Scene**.
5. Open `Assets/Scenes/Main.unity` if it is not already open, then press Play.

The prototype generates its lobby and quiz UI at runtime. In the Editor, click buttons with the mouse.

## Configure Quest XR before building

The scripts include controller-pose ray input using Unity's XR input devices, but a headset runtime and XR camera rig still need to be configured in the Unity project.

1. Install/configure the Meta Quest support package or Unity OpenXR support for Meta Quest.
2. In Project Settings → XR Plug-in Management, enable OpenXR for Android.
3. In OpenXR settings, enable the Meta Quest feature group and controller interaction profiles appropriate for the headset.
4. Add an XR Origin / tracked camera rig to the startup scene, with the Main Camera tagged as MainCamera.
5. Set the Android package identifier, minimum API level, ARM64 architecture, and Quest-compatible graphics settings.
6. Build and test on a physical Meta Quest 3. The prototype's ray input should be validated against the final controller bindings.

The runtime creates a fallback camera only for basic Editor testing. A real Quest build needs a properly configured XR camera rig; this repository does not yet include a configured Meta XR scene rig.

## Current prototype controls

- Editor: point the Game view at the panel and click the 3D buttons.
- Quest: point either controller at a 3D button and use the configured trigger or primary button.
- The first playable flow is a local five-question quiz with score feedback and results.

## Not implemented yet

Online rooms, room codes, accounts, cloud saves, community publishing, player-to-player networking, leaderboards, token persistence, shop transactions, a daily reward timer, and the final character/animation assets are not implemented. The UI marks online play as coming soon rather than pretending it is available.
