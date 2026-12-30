# Blooket VR Unofficial

An unofficial, fan-made educational quiz game concept for standalone VR, initially targeting Meta Quest 3.

> **Unofficial project:** This is an independent project and is not affiliated with, endorsed by, or sponsored by Blooket. It will use original code, original 3D assets, and an original interface. It will not use Blooket's private services, accounts, or proprietary assets.

## Project goal

Build a playable standalone VR quiz game with the familiar broad workflow of choosing or creating question sets, selecting a game mode, playing with others, and reviewing results. The VR experience will be designed around hands-on controllers and comfortable room-scale interfaces.

## Target platform

- Meta Quest 3 standalone
- Unity Android build
- Android ARM64 (arm64-v8a)
- Installable APK as the intended release format

## Planned features

- VR lobby, player profiles, and room browser
- Host and join multiplayer rooms using room codes
- Create, browse, and publish community question sets
- Multiple original quiz game modes
- 3D quiz boards, interactions, and game feedback
- Original block-style characters and cosmetic customization
- Earnable tokens for match participation and wins
- Cosmetic marketplace using earned in-game currency
- A free daily reward wheel with cosmetic/gameplay rewards; no paid random-reward purchases
- Event modifiers and visual celebrations, such as bonus-token rounds
- Match history, stats, and leaderboards

Feature descriptions are goals, not claims that these systems are already implemented.

## Development status

**Initial repository foundation.** The repository currently contains the project brief. The Unity game, online services, and signed Quest APK still need to be implemented, configured, built, and tested on-device.

## Technical direction

- Unity with OpenXR / Meta Quest support
- Android ARM64 player build
- Separated systems for questions, match flow, rooms, profiles, inventory, rewards, and community content
- A separately hosted backend for real online accounts and multiplayer; local prototype functionality can be developed before the online service is ready
- GitHub for source control and, once Unity project and build credentials are configured, automated build artifacts

## Build and release

The intended release artifact is:

\`Builds/Blooket-VR-Unofficial-Quest3.apk\`

A GitHub Actions workflow cannot produce a valid Unity APK until the Unity project, Android build settings, Unity license configuration, and Android signing configuration are in place. Signing secrets should be stored in GitHub Actions secrets, never committed to this repository.

## Intellectual property and service boundaries

The project may take inspiration from the general idea of educational quiz games, but it must not copy Blooket's logo, proprietary art, exact interface, characters, or source code. It will use its own game modes, names, assets, and backend. It will not attempt to connect to or impersonate private Blooket servers.

## Roadmap

1. Establish the Unity Quest project and a working VR lobby.
2. Implement question-set data, quiz flow, and a first playable original game mode.
3. Add room hosting/joining and a real multiplayer backend.
4. Add the creator, browser, character customization, and earnable rewards.
5. Add further game modes, events, progression, and polish.
6. Configure Android signing, build the Quest APK, and test on Meta Quest 3.
