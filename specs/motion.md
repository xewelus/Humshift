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
