# Magical License Office

**Büyüsel Ehliyet Bürosu** is a decision game. As
Morvannia's magic minister, review applicants and decide whether to approve
their requests. Your decisions affect the next day's news and wanted posters;
the game ends with a score and an assessment of your decisions.

## Gameplay and controls

- Use the mouse to navigate menus, open an applicant's scroll, and approve or
  reject their request. Use the news screen's button to continue to the next day.

The configured roster has nine applicants, presented in groups of three. Each
day includes one applicant whose request is considered a correct approval and
two whose requests are considered correct rejections.

## Requirements

- Unity **6000.0.42f1**, installed through Unity Hub with the build support
  module for your target platform.

## Open and play

1. Clone the repository and add its root folder to Unity Hub.
2. Open it with Unity 6000.0.42f1 and allow Unity to import the assets and
   restore packages.
3. Open `Assets/Scenes/MainMenuScene.unity` and enter Play mode. Starting at the
   main menu initializes the persistent game and audio managers.

## Project layout

- `Assets/Scenes`: menu, introduction, gameplay, and ending scenes.
- `Assets/Scripts` and `Assets/MainMenu`: gameplay, UI, and manager scripts.
- `Assets/Prefabs`: character data assets used by the game.
- `Assets/Sprites`, `Assets/Characters`, and other asset folders: artwork,
  audio, and supporting Unity assets.
- `Packages` and `ProjectSettings`: package versions and shared editor settings.

