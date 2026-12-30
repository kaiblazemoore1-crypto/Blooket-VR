# Visible hands on Meta Quest 3

Blooket VR Unofficial now has a visible-hand rendering component.

## What the code does

- When the Quest OpenXR hand-tracking subsystem is running, the game draws a stylized hand from the tracked wrist, palm, finger, and thumb joints. Fingers follow the hand-tracking skeleton.
- When hand tracking is not active but Touch controllers are tracked, the game displays a simple stylized hand model attached to each controller as a fallback.
- The hand visualizer is added automatically by the game runtime.
- Hand joint poses are used locally to render the in-game hands. This code does not record the joint data or send it to a server.

The controller fallback is a simple visual model; it does not infer or animate individual finger curls from controller grip sensors.

## Unity package

The project uses Unity XR Hands **1.4.2**, a released XR Hands version for Unity Editor 2022.3. It also uses the project's OpenXR package.

## Required OpenXR settings

In Unity 2022.3:

1. Open **Edit → Project Settings → XR Plug-in Management**.
2. Under the **Android** tab, enable **OpenXR** as the provider.
3. Open **XR Plug-in Management → OpenXR → Android**.
4. Enable **Hand Tracking Subsystem**.
5. Enable **Meta Quest Support** (or the Meta Quest feature group shown by the installed OpenXR package).
6. Add **Oculus Touch Controller Profile** under Interaction Profiles if controller input is also being used.
7. Run Project Validation and resolve any required Android/OpenXR settings.

The Android manifest in `Assets/Plugins/Android/AndroidManifest.xml` declares optional Quest hand-tracking support and the Quest hand-tracking permission. Optional means the app can still launch and use controllers on a device or in a session where hand tracking is unavailable.

## Quest headset settings and testing

1. On the Quest, make sure Hand Tracking is enabled in the headset's Movement Tracking settings.
2. Build/install the app on the Quest 3.
3. For articulated tracked hands, switch the headset input mode to hands or controllers-and-hands, and set the controllers aside when testing hand tracking. Quest runtimes may switch between tracked hands and controllers rather than tracking both simultaneously.
4. For the controller fallback, switch back to Touch controllers. The simple hand models should follow the controllers.
5. Test both hands, occlusion, tracking loss/reacquisition, and whether the hand models line up with the real hands.

If the tracked hands do not appear, first verify that the OpenXR Hand Tracking Subsystem is enabled for Android, the Quest hand-tracking setting is enabled, and the app's merged manifest contains the two declarations in this folder.

## Important status

This is source integration only. The Unity project has not yet been imported/compiled or tested on a physical Quest 3, so hand visibility must be validated in the headset before release.


## Selecting answers and menu items

With Touch controllers, aim the visible bright laser line at an answer or menu button. A small aim dot appears when the line is over a selectable button. Squeeze the controller's index trigger to select it. The primary face button is not used for selection. This also works for selecting answers during a quiz. The laser pointer is drawn from the tracked controller while the simple visible hand model remains attached to it.
