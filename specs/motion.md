# Movement speed

## At a glance

- Movement controls how quickly individual sounds travel.
- Change rate controls when sources are replaced.
- The listener’s movement setting stays active during favorite visits.

## Current behavior since 0.6

The [engine](../Engine.cs) integrates elapsed motion separately from playback time. At 0% angular and distance targets stay fixed. Smoothing remains active so the stereo width and room still respond. At 25% angular travel is one quarter of the original speed. At 100% sources follow the original trajectories. Pitch drift and transition timers continue at normal speed.

The [form](../App.cs) stores movement in field 14. Older settings with 7, 9, 11, 12 or 13 fields default to 25%. Saved scenes require no conversion.

## Verification

[Offline checks](../Check.cs) measured 0, 0.192 and 0.768 radians at 0, 25 and 100 percent over five seconds after settling with seed 123. A previous implementation froze width at zero movement. The corrected version retains stereo separation and responds to width changes. A setting of 37 percent survived reload.

## Current Windows behavior in 0.12.0

The [Windows player](../README.md) previously initialized pan and depth at zero and switched departing voices straight to a distant target. To address abrupt losses of sound, the engine now starts each voice at its own position. This supersedes the historical single-slot button behavior.

| Entry | Audio thread behavior and offline acceptance |
| --- | --- |
| Start | Distribute two to six machines around the listener. Initialize pan, depth and rear filtering before the first audible sample. Check both sides at normal width and mono at zero width. |
| Automatic change | Replace one slot at a time. Keep all other voices running. Glide out from the actual position and in from beyond normal range with individual multi-second durations and smooth gain curves. Retire only at silence. Check identities, distance, overlap, stereo levels and bounded voice count at maximum rate. |
| Movement | Keep the listener's drift control independent of the replacement clock. Zero stops ordinary motion while arrivals and departures still finish. |
| Favorites | Use the same gradual path for entry and restoration, including count differences. Hold once arrival is complete. Smooth changes to shared scene settings. Preserve saved files and listener controls. |
| Change | Only an explicit button request can replace all running slots together. Cancel visits, use a short crossfade and coalesce rapid presses. Check interruption during a transition and during a visit. |
| Pause | Keep the same machines and freeze the settled playback clock, including tray pause. Verify resume without a rebuild. |

Ordinary arrivals take 5–7 seconds and departures take 6–7.5 seconds. The engine selects an open direction among the moving sources, preferring the empty side when all remaining sounds are on one side. Trajectories can still cross. Favorites retain their saved angles. Change uses a 0.4-second crossfade, including when a machine is already leaving.

## Windows verification on 2026-12-29

The offline suite checked 100 combinations of count and seed at startup and after Change. It also checked automatic replacement, interruption, repeated requests, pause, favorites and the sound floor. The 60-second run peaked at 5806 with at most eight simultaneous voices.

In a separate 42-second render of the Windows executable with seed 185, maximum change rate and 25% movement, one voice changed at each of 9.8, 20.1 and 30.5 seconds. Change replaced four at 34.5 seconds. Over the first second of the first departure the outgoing gain fell from 0.286 to 0.252, compared with 0.253 to 0.085 before the fix. This measures the gain of one voice, not perceived loudness. Headphone listening remains unverified.
