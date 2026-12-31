![Humshift — Evolving soundscapes for headphones](docs/media/hero-en.png)

<p align="center">
  <strong><a href="https://xewelus.github.io/Humshift/">▶ Play in your browser</a></strong> ·
  <strong><a href="https://github.com/xewelus/Humshift/releases/latest/download/Humshift.exe">Download for Windows</a></strong> ·
  <a href="https://raw.githubusercontent.com/xewelus/Humshift/main/docs/media/humshift.mp3">Listen to 24 seconds of Humshift</a> ·
  <a href="README.ru.md">По-русски</a>
</p>

A fan hums nearby. A vacuum drifts past and fades into the distance. A low engine keeps running in the background. **Humshift** generates these sounds as you work, changing one machine at a time so you never hear the same short loop on repeat.

The [stereo preview](https://raw.githubusercontent.com/xewelus/Humshift/main/docs/media/humshift.mp3) plays the same mix in two spaces. At 12 seconds, Hangar gives way to Cathedral. Listen for the longer reflections in the second half.

![Humshift running in English with four sources in Workshop, slow movement and three saved mixes](docs/media/workshop-en.png)

## Listen in your browser

Open [Humshift Web](https://xewelus.github.io/Humshift/), put on headphones and press **Play** at low volume. Watch sources drift past and fade as they move out of range. Automatic transitions replace one source at a time. Press **Change** to refresh the entire mix immediately.

The browser generates the stereo mix on your device. Settings and saved mixes stay in that browser. Use the Windows app for tray controls and scheduled visits to favorites.

## Get started on Windows

1. Save **[Humshift.exe](https://github.com/xewelus/Humshift/releases/latest/download/Humshift.exe)** in a folder you can write to and open it. No installation, account or internet connection required. The executable is unsigned. [Release notes and checksums](https://github.com/xewelus/Humshift/releases/latest)
2. Choose **English** in the top menu. The app starts in Russian and also supports Simplified Chinese, Hindi and Spanish.
3. Put on stereo headphones, start at low volume and press **Play**. Try **Workshop**, **4 sources** and **10% movement** for a gentle drift.

## Find your mix

| If you want… | Try this |
| --- | --- |
| A deeper background | Raise **Low hum** and ease back **Buzz**. For more hair dryers and vacuums in the mix, bring **Buzz** back up. |
| Less movement between changes | Set **Movement** to 0% to stop the drift. Machines still approach and recede one at a time. **Change rate** sets how often this happens. Press **Change** for a fresh mix right away. |
| Fewer quiet dips | Start with **Sound floor** at 65%. It lifts quiet passages without adding a noise track. |
| A wider space | Turn on **Around you · 5D** for simulated movement with stereo delays, filtering and reflections. Adjust **Stereo width** to taste. |

**Save a moment.** Press **♥ Save mix** to keep the machines, tuning, positions and room. Select a favorite and press **Listen**, or let Humshift bring it back every few minutes. The machines return one at a time. **Mix duration** starts when the whole mix is in place. Set **Between visits** to zero for manual recall only.

**Keep working.** Minimize to the Windows tray. Left-click the turbine to pause or resume. Right-click to restore the window or exit. Closing the window exits.

**Control playback from a shortcut.** Run `Humshift.exe --toggle` from your shortcut or automation to pause or resume the running player without opening its window. [Windows command reference](specs/playback-command.md)

**Keep your settings.** Close the app before upgrading. Replace only the executable and keep `Humshift.ini` and `Humshift.likes.xml` beside it. If you save a Cathedral mix, use version 0.12.0 or later to open the library. Version 0.7.0 supports only the original four rooms.

<details>
<summary><strong>Build and verify on Windows</strong></summary>

Use Windows PowerShell or PowerShell 7 on 64-bit Windows with the .NET Framework 4.x compiler. Run from the repository root.

```powershell
C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /nologo /codepage:65001 /optimize+ /target:winexe /win32icon:Humshift.ico /out:Humshift.exe Engine.cs App.cs Favorites.cs Library.cs Languages.cs Tray.cs PlaybackCommand.cs
C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /nologo /codepage:65001 /optimize+ /win32icon:Humshift.ico /out:Check.exe Engine.cs App.cs Favorites.cs Library.cs Check.cs Languages.cs Tray.cs PlaybackCommand.cs /main:Check
./Check.exe
```

The offline checks use disposable folders under `C:/tmp/1d`. Pass a new WAV path to Check.exe to render a one-minute example without opening an audio device.

[Design and verification history](specs/prototype.md) · [Movement](specs/motion.md) · [Tray controls](specs/tray.md) · [Cathedral](specs/reverb.md)

</details>

[How the web player works](specs/web.md) · [Report a bug or suggest a sound](https://github.com/xewelus/Humshift/issues)
