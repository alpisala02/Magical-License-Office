# Magical License Office

**Büyüsel Ehliyet Bürosu** is a Turkish-language, 2D decision game. As
Morvannia's magic minister, review applicants and decide whether to approve
their requests. Your decisions affect the next day's news and wanted posters;
the game ends with a score and an assessment of your decisions.

## Gameplay and controls

- Use the mouse to navigate menus, open an applicant's scroll, and approve or
  reject their request. Use the news screen's button to continue to the next day.
- The main menu has separate music and sound-effects volume controls.
- Press **R** to return to the main menu and start over.

The configured roster has nine applicants, presented in groups of three. Each
day includes one applicant whose request is considered a correct approval and
two whose requests are considered correct rejections.

## Requirements

- Unity **6000.0.42f1**, installed through Unity Hub with the build support
  module for your target platform.
- A Git client and access to Unity's package registry to restore the packages in
  `Packages/manifest.json` and `Packages/packages-lock.json`.

## Open and play

1. Clone the repository and add its root folder to Unity Hub.
2. Open it with Unity 6000.0.42f1 and allow Unity to import the assets and
   restore packages.
3. Open `Assets/Scenes/MainMenuScene.unity` and enter Play mode. Starting at the
   main menu initializes the persistent game and audio managers.

## Build

Open **File > Build Profiles**, select the target platform, and build using the
enabled scenes in `ProjectSettings/EditorBuildSettings.asset`. Their order is
`MainMenuScene`, `IntroScene`, `SampleScene`, and `EndScene`. Keep generated
builds and Unity's local cache out of version control.

## Project layout

- `Assets/Scenes`: menu, introduction, gameplay, and ending scenes.
- `Assets/Scripts` and `Assets/MainMenu`: gameplay, UI, and manager scripts.
- `Assets/Prefabs`: character data assets used by the game.
- `Assets/Sprites`, `Assets/Characters`, and other asset folders: artwork,
  audio, and supporting Unity assets.
- `Packages` and `ProjectSettings`: package versions and shared editor settings.

## Release and licensing

No project license has been specified. Do not assume permission to reuse or
redistribute the project or its assets. Verify ownership and third-party asset,
font, and audio licenses and attribution before publishing. The repository
includes license information for some bundled assets; that does not establish
rights for all content.

The project should be tested in the pinned Unity editor, including a clean
build and a complete playthrough, before a public release.
