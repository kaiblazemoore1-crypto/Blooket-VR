# Voice chat in every game mode

Blooket VR Unofficial uses Unity Vivox group voice for match-wide voice chat. The shared voice manager is not specific to Fishing Frenzy: every game mode can join its own match voice room.

## Player experience

- Voice is available in every online game mode, not only Fishing Frenzy.
- Everyone assigned to the same match can hear and speak to everyone else, regardless of where they are standing or which dock, arena, or team they are on.
- Voice is non-positional group audio by design. It is not limited by distance.
- The microphone starts muted.
- Hold the **left controller grip** to talk. Release to mute again.
- In the Unity Editor, hold **V** to test push-to-talk.
- Players can locally mute all other participants or mute individual participants through the voice manager.
- Account-level block/unblock hooks are available for a future player roster and safety UI.

## Fishing Frenzy

Fishing Frenzy keeps its circular layout: players spawn on separate docks around the central pool. All docks in one match share the same group voice channel, so every player can talk to every other player.

## Adding voice to another game mode

Add the `MatchVoiceSession` component to the networked match controller for each mode. Set a stable mode ID such as `quiz-rush`, `treasure-trivia`, or `fishing-frenzy`. After the authoritative lobby creates the match, pass the same unique session ID and the local player's display name on every client:

```csharp
await matchVoiceSession.BeginAsync(sharedMatchId, playerDisplayName);
```

When the player leaves or the round ends:

```csharp
await matchVoiceSession.EndAsync();
```

The lower-level API is also available:

```csharp
await VivoxVoiceChatManager.Instance.JoinMatchVoiceAsync(modeId, sharedMatchId, playerDisplayName);
```

Every player in a match must receive the exact same mode ID and shared match ID from the online lobby/backend. The session ID must be a unique, high-entropy identifier, not the short code players type to join a room. Different matches must never reuse the same session ID.

## Unity service setup

Voice cannot connect until the project is linked to Unity Dashboard and Vivox Voice and Text Chat is enabled.

1. Link the Unity project to a Unity Dashboard project.
2. Enable Vivox Voice and Text Chat in Unity Dashboard.
3. Set the Vivox environment to Automatic in Unity project settings.
4. Resolve the package dependencies in Package Manager.
5. Test with at least two separate authenticated clients.

Do not put Vivox signing keys or service secrets in client code or GitHub. Privileged operations require a trusted backend.

## Permissions and safety

- Android microphone permission is requested before joining voice.
- If permission is denied, the player stays in the game without voice transmission.
- The microphone is muted until the player deliberately holds push-to-talk.
- Local mute and block hooks are available.
- This prototype does not record or store voice audio.

Before enabling public voice rooms, add a visible report flow, clear community rules, moderation procedures, and age-appropriate protections. Players should be able to mute, block, and report others without leaving the match.

## Source files

- `Assets/Scripts/VivoxVoiceChatManager.cs`: Vivox initialization, authentication, generic per-match group channel, microphone permission, push-to-talk, participant tracking, local mute, and block/unblock methods.
- `Assets/Scripts/MatchVoiceSession.cs`: reusable session component for every game mode.
- `Assets/Scripts/FishingFrenzyVoiceRoom.cs`: circular dock layout and Fishing Frenzy voice integration.
- `Assets/Plugins/Android/AndroidManifest.xml`: Android microphone and network permission declarations.

## Current implementation boundary

The generic voice code and per-mode session hook are in the repository. However, the game still does not have its online lobby, authoritative match IDs, or synchronized player spawning. Until that multiplayer backend is built and connected, the voice code cannot automatically place real players into the same room. The source has not yet been compiled or tested on a Quest 3 with multiple clients.
