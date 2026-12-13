# Jungle Runner (Unity)

Applied AI final project (W14), by Muhammad Yahya.
A 2D side-scrolling jungle runner set at night. The adventurer runs on his own, you jump over logs and thorns, collect coins and stamina bottles, and try to reach the lantern before the stone guardian catches you.
Most of the code was built with an AI coding agent (Cline in VS Code, connected to Unity through the Coplay "MCP for Unity" package). All in-game images were made with an AI image tool.

## How to play
- **Space**: jump
- **R**: restart (after winning or losing)
- The runner moves by himself. Stamina drains over time, and a tired runner is slower.
- **Coins** add score. **Stamina bottles** refill stamina.
- **Logs**: hitting one costs stamina and brings the guardian right behind you. If you stay clean for 5 seconds, he drops back.
- **You lose** if you hit two logs close together, touch thorns, or run out of stamina for too long.
- **You win** if you reach the lantern at distance 300.
- There are three stages: Easy (0-100), Medium (100-200) and Hard (200-300). Obstacles get closer together and the runner gets faster each stage.
- One run takes about 2-3 minutes.

## Run steps

### Option A: packaged build (Windows)
1. Unzip `Build/Build.zip` (in the submission folder).
2. Open the `Jungle Runner` folder and double-click `AI CLASSWORK.exe`. If the window is small, press **Alt+Enter** for fullscreen.

### Option B: from a clean clone
1. Install **Unity 6000.6.7f1** (Unity 6.6) with Unity Hub. You also need **Git**, because Unity downloads the Coplay MCP package from GitHub.
2. Run `git clone https://github.com/yahyajutt1987-oss/jungle-runner-unity.git`.
3. In Unity Hub, choose **Add → Add project from disk** and pick the cloned folder. Open it with 6000.6.7f1. The first open takes a few minutes while Unity rebuilds `Library/`.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.
5. To run the tests, open **Window → General → Test Runner → EditMode → Run All**. 40 tests should pass.

## Starting point
I started from the **class game**: the teacher's *Lantern Hollow* starter project (https://github.com/cssr/lantern-hollow-unity), with Pip, platforms and the guard built step by step with the class prompts. I then changed it to **my own game briefing**, a "Temple Run" style night-jungle runner with a monster chasing the adventurer.
- The first prompts (setup, movement, platforms, guard) are the class prompts adapted to my project.
- The later prompts (R1-R3, chaser, level, art) are my own, written in the same five-slot format (Goal / Context / Constraints / Done / Not now).
- My game briefing: [Escape the Ruins – Game References and Design Analysis](Docs/Escape_the_Ruins-game-briefing.pdf). It planned a Temple Run style runner in ancient ruins with a chasing monster, three levels that get harder and a clear finish instead of an endless run. My slice keeps that: one level with three stages (Easy, Medium, Hard), a guardian chasing the adventurer, faster speed in later stages and a lantern finish. To keep the slice small I left out the lane switching and sliding from the briefing.

## Agent-built system and its agent type
**ChaserBrain** (`Assets/Scripts/ChaserBrain.cs`) controls the stone guardian that chases the runner. It is a **model-based reflex agent**: it keeps an internal state (a danger level, a calm timer and a tired timer built from past log hits and the runner's stamina), and uses fixed rules on that state to choose how close to follow and when to catch the runner.

There is also an older **GuardBrain** (simple reflex: patrol, chase when the player is in sight). It is kept, with its tests, from the class game.

## A test that can fail
All numbers are in `Assets/Scripts/Tuning.cs`, and the EditMode tests in `Assets/Tests/EditMode/` check them (40 tests in total).
For example, `ChaserBrainTests.HitThenFiveSeconds_DangerBackToZero` checks that the guardian drops back after 5 clean seconds. If you change `DangerDecayTime` from `5f` to `10f` in `Tuning.cs`, that test turns red. Change it back and it is green again.
Earlier break checks: `JumpSpeed = 100` made the Player test fail, and emptying `Restart()` made the restart test fail (expected 0, was 4.7).

## Files
- `AGENTS.md`: the game, the file map and the rules for the coding agent
- `.clinerules/rules.md`: always-on rules for Cline
- `Assets/Scripts/`: game code (`Tuning.cs` holds every number)
- `Assets/Tests/EditMode/`: NUnit EditMode tests
- `Assets/Art/`: the AI images used in the game (padding cropped and resized with a script)
- `Assets_generated/`: every AI image the image tool made, kept and rejected (`_v1`, `_v2`)

## Placeholders (known rough or missing parts)
- **No running animation.** The player is one still image that slides along the ground.
- **Platforms** are plain stone-coloured rectangles from the class game, not AI art.
- The **background does not scroll** (it is fixed to the camera, so there is no parallax).
- **Guard and Guard2** (class-game patrol guards) are still in the scene but switched off.
- **No sound or music.**
- **No main menu.** The game starts at once. The HUD and the win/lose messages are plain text (OnGUI).
- The ground is an invisible floor; there is no ground art.
- The object in the scene is still named **"Werewolf"**, but it shows the stone guardian art (the werewolf design was rejected).

## AI tools used
- **Cline** (VS Code) with the free Nemotron 3.5 Super VL model (Nemotron 3.5 Lightning for the last prompt only), connected to Unity through **Coplay MCP for Unity**. It wrote the game code and tests. Every prompt that changed code has its own commit; plan-only and failed prompts point to the commit they led to. See `Vibe_coding_log.pdf`.
- **ChatGPT image generation** for all images; see `Image_log.pdf`.
- **Claude** (chat assistant) helped write and check prompts, checked the agent's work, cropped and resized the images, and drafted this README; see `AI_chat_log.pdf`.
