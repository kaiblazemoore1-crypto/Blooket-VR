# Fishing Frenzy Voice Chat

Blooket VR Unofficial now includes a Vivox-based voice-chat integration for match rooms and a circular Fishing Frenzy dock-layout helper.

## Open the Fishing Frenzy preview

From the prototype main menu, choose **Play → Fishing Frenzy - Dock Preview**. This generates the circular dock layout and the local mute-others control. It is a layout preview only; voice does not join until a real online match starts and supplies the shared match ID to `BeginMatchAsync`.

## Intended Fishing Frenzy layout

- Players are placed on separate docks around a central pool.
- A match has one shared, non-positional Vivox group voice channel.
- Everyone in the same match can hear everyone else, regardless of which dock they are standing on.
- The docks are visual/player spawn positions; the voice channel is intentionally not distance-based.

Unity documents group channels as the channel type for party/team/lobby-wide audio. Positional channels are intended for proximity-based 3D voice.

## Controls and safety defaults

- The microphone starts muted.
- Hold the **left controller grip** to transmit (push-to-talk).
- In the Unity Editor, hold **V** to test push-to-talk.
- Release the grip/V key to mute again.
- Use the in-world **MUTE OTHER PLAYERS** button to locally mute everyone else in the match. Press it again to unmute everyone.
- The voice manager exposes per-player mute and block/unblock methods for a future player roster. Blocking is per account and should be offered only after a deliberate player action.
- The voice manager also exposes per-participant local mute methods for a future player roster.

Voice chat is audio-only. This prototype does not record or store voice audio. Player blocking hooks are included, but public voice matchmaking still needs an in-game report flow, clear community rules, appropriate moderation and age-aware access controls before it is released.

## Unity packages

The project uses these package versions for Unity 2022.3:

- `com.unity.services.vivox` 16.3.0
- `com.unity.services.authentication` 3.3.3

Vivox 16.11.0 is listed as released for Unity Editor 2022.3. Authentication 3.3.3 is also available for Unity 2022.3.

## Unity Dashboard setup (required)

The code cannot connect to Vivox until the Unity project is linked to a Unity Dashboard project and Vivox is enabled there.

1. Open the project in Unity 2022.3 LTS.
2. In **Edit → Project Settings → Services**, link the Unity project to a Unity Dashboard project (or create one).
3. In the Unity Dashboard, enable **Vivox Voice and Text Chat** for that project.
4. In Unity, open the Vivox project settings and set the environment to **Automatic** so the SDK can load the project's service credentials.
5. Let Unity Package Manager resolve the Vivox and Authentication packages.
6. Check the Console for package/configuration errors before attempting a Quest build.

Do not put Vivox signing keys or service secrets in client code or GitHub. The default UGS Authentication flow is used; privileged server actions such as kicking or server-side muting require a trusted backend and server-issued Vivox access tokens.

## Code entry points

- `Assets/Scripts/VivoxVoiceChatManager.cs`: UGS initialization/authentication, Vivox sign-in, per-match group-channel join/leave, runtime microphone permission, push-to-talk, local mute, and participant tracking.
- `Assets/Scripts/FishingFrenzyVoiceRoom.cs`: creates the circular dock ring and a shared voice status sign; exposes player dock spawn positions and match voice start/end methods.
- `Assets/Plugins/Android/AndroidManifest.xml`: declares microphone, network, Bluetooth audio, and existing Quest hand-tracking permissions.

The match controller should call:

`await fishingFrenzyVoiceRoom.BeginMatchAsync(matchId, displayName);`

and call:

`await fishingFrenzyVoiceRoom.EndMatchAsync();`

when the player leaves the match.

Every client in one match must receive the exact same **unique, high-entropy matchId** from the multiplayer session service. Use a random session identifier, not a short room join code. The host/server must provide it to players after they join the room. The current project does not yet include the network lobby or synchronized player system that supplies this ID, so the voice-room hook is present but not yet connected to real multiplayer matchmaking.

When players spawn, the networked player spawner should call:

`fishingFrenzyVoiceRoom.PlacePlayerAtDock(playerSlot, playerTransform);`

Each match should allocate a unique dock slot to each player.

## Microphone permissions

The Android manifest declares `RECORD_AUDIO` and `BLUETOOTH_CONNECT`. Before joining a voice channel, the client requests microphone permission at runtime and, on Android 12+, also requests Bluetooth Connect permission for Bluetooth audio support.

A player who denies microphone permission cannot transmit voice. The game should leave them in the match without voice chat.

## Current limitations

- Voice chat requires the Unity Dashboard project to be linked and Vivox enabled.
- The project still needs the online lobby/match backend and player synchronization.
- All clients need to receive the same secure matchId from that backend.
- The code has not yet been Unity-compiled or tested on a Quest 3 with two or more players.
- The current mute-all button is local-only: it stops the current player from hearing others but does not mute them for the rest of the match.
