# Windows notification area

## At a glance

- Minimize hides the window while preserving playback.
- Left-click controls playback. Right-click opens the localized menu.
- The pause overlay appears while idle or paused.

## Windows 0.12.0

The [main window](../App.cs) and [notification area](../Tray.cs) share one playback handler. Restoring the window preserves playback state. Closing the window or choosing Exit releases the icon and saves settings. Hidden audio device failures request a Windows notification.

The application caches 16 and 32 pixel icons. Two white bars on a larger dark circle with a mint outline cover the lower right of the original turbine when idle or paused. The application releases native handles after cloning each icon and disposes cached resources during shutdown.

[Control playback from another Windows process](playback-command.md).

## Verification

[Pause overlay design and local build verification](pause.md).

[Offline checks](../Check.cs) cover simulated minimize and restore, left versus right click, translation in five languages, error state and disposal. Both icon sizes were inspected. Native shell interaction, notifications and physical playback remain manual checks.
