# Pip platformer (Unity)
2D platformer for the Applied AI class. Unity 6 (6000.6), C# 9.

## Commands (through the Coplay MCP tools)
- Compile check: read_console. 0 errors, 0 warnings.
- Test: run_tests (EditMode), then get_test_job until it finishes.
  Activate the testing group first: manage_tools, action activate, group testing.
- Never run Unity from the command line (no -batchmode) and never use dotnet.
  The Editor is already open: use the MCP tools.
- Play: a human presses Play.

## Map
- Assets/Scripts/Tuning.cs        all game numbers (Unity units and seconds, Y points up)
- Assets/Scripts/                 game code (assembly LanternHollow)
- Assets/Tests/EditMode/          NUnit tests (assembly LanternHollow.Tests.EditMode)
- Assets/Scenes/SampleScene.unity the level

## Rules
- All game numbers live in Assets/Scripts/Tuning.cs.
- Never edit a test to make it pass.
- Keep changes small. Touch only files named in the task. Ask before adding a package.
- Unity compiles C# 9. Never use file-scoped namespaces (namespace X;).
- Values the code changes part by part (Position, Velocity) are public fields, not properties.
- After every change: read_console, then run the EditMode tests.
- If the Console shows a compile error, read it and report it. Never wait with terminal commands.
- If the same Console error appears after two fixes, stop and report it.
- Never delete assets or scenes. Keep every .meta file next to its asset.
- Do not run git commit: a human commits.
- Never run terminal commands (ls, echo, dotnet). To explore files use the file tools; for Unity use the MCP tools.

## Game
2D jungle runner, one level of 3 stages (easy 0-100, medium 100-200, hard 200-300), finish line at x 300, about 2-3 minutes. The adventurer (Pip) runs right by himself and jumps. Stamina drains and controls his speed. A werewolf chases him. Logs slow him, thorns kill him, coins add score, energy gifts refill stamina.

## Not now
No endless mode, no menus beyond the result screen, no multiplayer.