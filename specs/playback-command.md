# Windows playback command

Status: Verified in the 0.13.0 Windows build.

Humshift 0.12.0 has a button and a tray action for playback. Both use the same form handler, which pauses and resumes the current scene. It has no external transport command.

Humshift.exe --toggle asks the existing player in the same interactive desktop to perform that action once. The receiver runs on the form thread. A Windows message-only window carries the request, with no GUI created by the command process and no focus or tray changes. Discovery and command completion are bounded. The command cannot launch a player when one is absent. Ordinary launches must not create another player while a controller already owns the desktop. Use the existing playback handler and retain settings, favorites, volume, and transition state.

Humshift.exe --status reports playing (exit 0) or idle/paused (exit 4). Toggle returns 0 when delivered. Both commands return 1 for an unavailable receiver and 3 for a failed or unacknowledged request. Invalid arguments return 2. A separate --start-in-tray launch retains the minimized presentation during an upgrade while starting paused. AutoHotkey owns the user-specific keyboard gesture outside this project.

| Scenario | Expected verification |
| --- | --- |
| Missing player and invalid arguments | No player, visible window, device opening, or settings writes. |
| Toggle with player present | Existing form receives one action, status tracks both directions, scene and sound settings remain intact. |
| Existing player in tray | Command never presents or activates a window. Verify same PID and foreground owner. |
| Second normal launch | Existing player remains sole owner. |
| Existing player controls | Full Windows offline suite passes. |
| Windows release | Embedded file version 0.13.0.0, EXE and SHA256SUMS.txt match the public tag. |

The automated gate can use the actual window-command receiver with a test-mode form to avoid opening the user's audio device. Interactive deployment and physical keyboard checks remain separate evidence.

The Windows offline suite passed. The release executable's command process produced paused / toggle accepted / playing / toggle accepted / paused against a separate test-mode player. An isolated launch with `--start-in-tray` reported paused. Another GUI invocation exited while the original instance stayed alive. The hidden launch and command processes produced no observed window-show events and retained the foreground window during the process checks.
