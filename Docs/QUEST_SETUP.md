# Unity and Meta Quest 3 setup

## Open the project

1. Install Unity Hub and Unity Editor **2022.3 LTS** with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository and open the project folder in Unity Hub.
3. Let Unity resolve the packages listed in `Packages/manifest.json`.
4. In Unity, choose **Blooket VR Unofficial → Create Starter Scene**.
5. Open `Assets/Scenes/Main.unity` if it is not already open, then press Play.

The prototype generates its lobby and 3D quiz interface at runtime. In the Editor, click buttons with the mouse.

## Configure Quest XR before building

The scripts include controller-pose ray input using Unity XR input devices, but a headset runtime and XR camera rig still need to be configured in the Unity project.

1. Install/configure Meta Quest support or Unity OpenXR support for Meta Quest.
2. In Project Settings → XR Plug-in Management, enable OpenXR for Android.
3. In OpenXR settings, enable the Meta Quest feature group and add the Meta Quest Touch controller interaction profile.
4. Add a Quest-compatible XR Origin / tracked camera rig to the startup scene, with the tracked camera tagged as MainCamera.
5. Make sure the XR camera rig's tracking origin and controller poses are configured by the XR provider.
6. Set the Android package identifier, minimum API level, ARM64 architecture, and Quest-compatible graphics settings.
7. Build and test on a physical Meta Quest 3. The controller trigger mapping and pointer alignment must be validated on the headset.

The runtime creates a fallback camera only for basic Editor testing. A real Quest build needs a properly configured XR camera rig; this repository does not yet include a configured Meta XR scene rig. Unity's OpenXR package must also be enabled for the Android target in Project Settings; adding the package to the manifest alone does not enable the provider.

## Visible VR hands

See [HAND_TRACKING.md](HAND_TRACKING.md) for setup. The runtime displays articulated hand joints when Quest hand tracking is active, and a simple hand model attached to each tracked Touch controller as a fallback. Enable the Android OpenXR Hand Tracking Subsystem and Meta Quest Support feature group before building to use real tracked hands.

## Prototype controls

- Editor: click the 3D buttons in the Game view.
- Quest: point either controller's visible laser line at a 3D button and squeeze that controller's index trigger. A small aim dot appears when the ray is over a selectable button.
- Quiz Rush: 100 points per correct answer.
- Treasure Trivia: 150 points per correct answer.
- Finish a round to earn local tokens; a completed perfect round receives a small bonus.
- The main menu offers one free daily token reward claim. It uses local device storage and is not server-validated.

## Fishing Frenzy voice chat

See [VOICE_CHAT.md](VOICE_CHAT.md) for Unity Dashboard setup, Vivox configuration, match-channel behavior, and Quest microphone permissions. Fishing Frenzy uses one shared group voice channel per match. The microphone starts muted; hold the left controller grip to talk. The center button in the dock area mutes/unmutes other players locally. The multiplayer room backend must pass the same unique matchId to every player before the channel can connect the whole group.

## Current data and persistence

The starter question set is stored in `Assets/Scripts/QuizQuestionData.cs`. Local tokens, personal-best score, and daily reward claim date are saved using Unity PlayerPrefs on the device.

## Not implemented yet

Online rooms, room codes, accounts, cloud saves, community publishing, player-to-player networking, leaderboards, persistent cross-device inventory, a cosmetic marketplace, and the final character/animation assets are not implemented. The online-play button is marked as coming soon rather than pretending it is available.
