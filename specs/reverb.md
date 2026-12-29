# Cathedral in Humshift for Windows

## At a glance

- Cathedral is the fifth room, using index 4 in all five languages.
- Older room IDs and saved mixes retain their meanings.
- The [engine](../Engine.cs) blends the new room in without resetting the machines.

## Current design

The earlier rooms use cross-fed delays. Cathedral uses four staggered delay lines with orthogonal feedback, high-frequency damping and per-line decay. The network runs continuously to avoid stale reflections. The direct signal drops by 18 percent as the diffuse stereo field fades in. The sound floor and master gain follow the room mix.

The form and [favorites](../Favorites.cs) accept indices 0 through 4. Build 0.7 cannot load a library containing a Cathedral favorite.

## Verification

2026-12-25, local build Humshift-08.exe based on 9d7d6d9. GPT-6.1 Terra implemented the bounded code and test change. [Check.exe](../Check.cs) passed the impulse, running transition, translations, settings reload, mixed library visit and earlier regressions. The Cathedral impulse falls approximately 60 dB in 4.3 seconds by interpolation of one-second energy measurements. The Hangar tail was already below that threshold at four seconds.

Run `./Check.exe --compare example.wav` with a new path for 12 seconds of Hangar followed by 12 seconds of Cathedral. Independent FFmpeg measurements showed mean levels of -31.3 and -31.7 dBFS in the seconds immediately before and after the switch. Physical headphone listening remains unverified. Next step is to compare the two rooms by ear.
