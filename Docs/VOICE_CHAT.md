# Voice chat migration status

## Current Godot status

Voice chat is **not active in the Godot build yet**. The previous `VivoxVoiceChatManager.cs` and `MatchVoiceSession.cs` files are Unity-specific and are retained only as migration reference. They do not provide voice inside the Godot APK.

The intended behavior remains:
- Voice rooms are shared by everyone in the same match, across docks, teams, and arenas.
- Fishing Frenzy shows separate docks around one pool, with all players in that match intended to share the same group voice room.
- A microphone should start muted and use push-to-talk.
- Players need local mute, block, and report controls.

## Work still required

A Godot-compatible voice transport and trusted matchmaking/session service must be selected and implemented. The online lobby must provide a unique shared match ID to every client in the same room. A secure backend is needed for account identity and session authorization; client code must not contain privileged service secrets.

Before public voice is enabled, add a visible player report flow, clear community rules, moderation procedures, and age-appropriate protections. Test voice permissions and push-to-talk with at least two separate Quest clients.

## Current preview

The Godot Fishing Frenzy screen is only a visual dock/pool preview. Its voice status button explicitly reports that no Godot voice backend is connected. No players are simulated and no audio is transmitted.
