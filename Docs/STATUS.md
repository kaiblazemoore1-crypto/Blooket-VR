# Development status

Last updated: Quest hand rendering, trigger selection, and match voice-chat source added

## Implemented in source

- Unity 2022.3 baseline with XR Plugin Management 4.4.0 and OpenXR 1.11.0 package references
- Runtime-generated lobby and original 3D panel/button UI
- Two local quiz variants: Quiz Rush (100 points per correct answer) and Treasure Trivia (150 points per correct answer)
- Five sample general-knowledge questions with answer explanations
- Mouse-based Editor interaction
- XR controller pose conversion, visible controller laser line with aim reticle and trigger-only selection
- Quest hand-rendering component: articulated tracked-joint hands via XR Hands, plus simple visible hand models attached to controllers as fallback
- XR Hands 1.4.2 dependency for Unity 2022.3
- Android manifest declares optional Quest hand-tracking support
- Local PlayerPrefs token wallet and personal-best score
- Tokens awarded after a completed match
- One free daily token reward claim, with no paid spins or paid random rewards
- Vivox 16.11.0 and Unity Authentication 3.3.3 packages for Unity 2022.3
- Generic Vivox match-wide group voice API usable by every game mode (all players in the same match hear one another equally)
- Reusable MatchVoiceSession component for per-mode lobby/match controllers
- Fishing Frenzy dock mode wired through the generic all-mode voice API
- Push-to-talk on left controller grip, muted by default, with Android microphone permission request
- Local mute-all and per-participant mute methods
- Per-player block/unblock hooks using Vivox account-level block methods
- Fishing Frenzy mode-menu preview with circular dock/pool layout, player spawn points, voice status sign, and in-world mute-others button
- Android manifest includes Vivox microphone, network, audio settings, and Bluetooth permission declarations
- Unity menu command to create a starter scene and add it to Build Settings
- GitHub Actions APK workflow is manual-only and uses non-cancelling per-run concurrency
- Quest setup notes and Unity .gitignore

## Required before a first headset test

- Verify the GitHub Actions runner starts and configure required Unity licensing secrets
- Open the repository in Unity 2022.3 LTS and allow Package Manager to resolve
- Run **Blooket VR Unofficial → Create Starter Scene**
- Configure and enable OpenXR for Android in Project Settings
- Add/configure a Quest-compatible XR Origin and tracked Main Camera
- Enable the Meta Quest controller interaction profile
- Enable Hand Tracking Subsystem and Meta Quest Support in Android OpenXR settings
- Link the Unity project to Unity Dashboard and enable Vivox Voice and Text Chat
- Confirm Vivox Environment is set to Automatic in Project Settings
- Build the Fishing Frenzy multiplayer backend so every client receives the same unique matchId
- Confirm merged Android manifest contains the Quest hand-tracking permission and optional feature
- Set Android ARM64 build target and Quest-compatible player settings
- Resolve any compile/runtime issues discovered by Unity and test controller laser pointers, trigger selection, and both hand-rendering modes on a physical Quest 3

## Not implemented yet

- A validated Quest APK or release signing
- Original production-quality 3D avatar models, cosmetics, animations, environment art, and audio
- Multiplayer room integration for all game modes: voice-session hooks exist, but no network lobby yet supplies shared match IDs or synchronized player spawns
- Question-set editor, JSON import/export, and persistent user-created sets
- Online accounts, room codes, host/join, matchmaking, and synchronized multiplayer
- Community level browsing and publishing
- Cloud profiles, leaderboards, and authoritative server-side reward balances
- Cosmetic shop, inventory equip flow, special event schedules, and animated daily wheel

No APK has been built or tested yet. The source, Vivox connection, and dock interactions have not been Unity-compiled or tested on a Quest 3. Public voice matchmaking still requires an in-game report flow, moderation, community rules, and age-aware access controls.
