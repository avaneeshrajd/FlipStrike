# Flip Strike: Level 1

A bottle flip target game for a flat, table-style screen (1920×1080). Built with Unity 6000.3.19f1.

## Controls

| Input | Action |
|---|---|
| Space | Start, or play again |
| Left-click on the target | Correct flip (+100) |
| Left-click on the water | Miss |

## How it works

Everything is in one scene: `Assets/Scenes/Game.unity`.

| Script | Job |
|---|---|
| `GameManager` | Input, timer, flips, score, and when the level ends |
| `Target` | Drifts and bobs; decides whether a click is on the target |
| `Effects` | Ripples, splashes, popups, camera shake |
| `Hud` | Level, flips, score and timer display |
| `StartScreen` | Logo and start prompt |
| `LevelCompleteScreen` | Plays the result sequence step by step |
| `Sfx` | One sound method per game event |
| `Tween` | Small helper that runs every code animation with easing |

Flow: `Ready → Playing → Ending → Complete → Playing`.

Score: 100 per correct flip, plus 10 per second left when both flips are done.

The water is one quad with a hand-written shader (`Assets/Shaders/Water.shader`). `Effects` sends it ripple positions.

## Build

Use the **Flip Strike** menu in the Unity Editor. Builds go to the `Builds` folder.
A WebGL build must be opened through a web server, not by double-clicking `index.html`.

## Design notes

- **Clarity:** a red and white bullseye is the strongest contrast against blue water. Yellow arrows point at it.
- **Layout:** the HUD stays at the top and bottom edges, so the bottle does not cover it. Effects spread outward, so they stay visible around the bottle.
- **Style:** slanted panels, heavy italic type, and a navy, yellow and red palette give a sports broadcast look.
- **Font:** Barlow Condensed Black Italic (Google Fonts, SIL Open Font License).
- **Art and sound:** original vector art (sources in `ArtSource`) and synthesised sounds. No Asset Store content.
- **AI tools:** I built the target hit animation myself in Unity with an Animator. I used Claude Code (Anthropic) for the rest of the code and animation, and for the art, sounds and scene setup.
