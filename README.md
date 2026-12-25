<p align="center"><img src="Humshift.png" width="104" alt="Humshift turbine"></p>

# Humshift

**A slowly changing soundscape of motors, fans and airflow for stereo headphones.** Humshift synthesizes each sound locally on Windows. A vacuum can drift past while a distant engine keeps running. The mix changes one source at a time.

[Download Humshift for Windows](https://github.com/xewelus/Humshift/releases/latest/download/Humshift.exe) · [Release notes and checksums](https://github.com/xewelus/Humshift/releases/latest) · [Русская инструкция](README.ru.md)

## First listen

1. Save **Humshift.exe** in a writable folder and run it. No installer, account or network connection is required. The executable is unsigned.
2. Select English in the top menu. Russian is the default. Simplified Chinese, Hindi and Spanish are also available.
3. Put on headphones, start at low volume and press **Play**. Try four sources and the Workshop room. For slower motion, turn **Movement** down to 10%.

| Control | What you hear |
| --- | --- |
| Movement | 0% keeps sources in place. The default 25% gives a slow orbit. |
| Change rate | How often one machine leaves and another arrives. **Change** requests the next swap. |
| Sound floor | Lifts quiet passages without adding a separate noise track. Set to 0% to disable. |
| Low hum and Buzz | Balance low engines against dryers, vacuums and airflow. |
| Around you · 5D | Simulated movement using stereo delay, filtering and room reflections. |

## Cathedral in the local 0.8 build

Select **Cathedral** for long, diffuse stereo reflections. Try low movement to hear the space around each motor. The published 0.7.0 build only knows the first four rooms. Use the newer build to open favorites saved with Cathedral.

## Keep a mix

Press **♥ Save mix** to remember the active machines, tuning, positions and room. Select a favorite and press **Listen**, or let Humshift revisit favorites automatically. Each transition replaces one source every eight seconds. The duration starts once the mix is assembled. Set the interval to zero to disable automatic visits.

Minimize to the Windows notification area. Left-click the icon to pause or resume. In local build 0.11, white pause bars appear in a dark badge over the turbine when audio is idle or paused. Right-click to restore the window or exit. Closing the window exits.

Settings and favorites stay beside the executable in `Humshift.ini` and `Humshift.likes.xml`. Keep both files when upgrading. Close the old version before opening another copy.

## Build and verify

Use Windows PowerShell or PowerShell 7 on 64-bit Windows with the .NET Framework 4.x compiler. Run from the repository root.

```powershell
C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /nologo /codepage:65001 /optimize+ /target:winexe /win32icon:Humshift.ico /out:Humshift.exe Engine.cs App.cs Favorites.cs Library.cs Languages.cs Tray.cs
C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /nologo /codepage:65001 /optimize+ /win32icon:Humshift.ico /out:Check.exe Engine.cs App.cs Favorites.cs Library.cs Check.cs Languages.cs Tray.cs /main:Check
./Check.exe
```

The offline checks use disposable folders under `C:/tmp/1d`. Pass a new WAV path to Check.exe to render a one-minute example without opening an audio device.

[Design and verification history](specs/prototype.md) · [Movement](specs/motion.md) · [Tray controls](specs/tray.md) · [Cathedral](specs/reverb.md)
