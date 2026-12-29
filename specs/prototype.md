# Humshift 01 — evolving machine ambience

## At A Glance

- [Windows startup, source travel, favorite transitions and manual changes](motion.md)

- [Browser player architecture and verification](web.md)

- Start with quiet headphones and four moving sources.
- Compare four environments in the one-minute preview.
- Use the acceptance table to distinguish offline checks from listening feedback.

## Historical baseline

The first prototype started as an offline Windows application. See [the current controls and build instructions](../README.md) for the release behavior.

## Historical local prototype 01

The owner accepted a headphone prototype for long work sessions. Repeating the same machine becomes irritating. Both bass and airy motors should come and go independently. Keep the room choice open. [Build and launch instructions](../README.md).

The Windows desktop process runs as the interactive user. The form owns start, pause, replacement and controls. Save one bounded settings snapshot beside the executable on exit. No network, service, recording or account. The audio thread owns voices, transition state and stereo buffers. Windows waveOut receives queued stereo PCM at 44.1 kHz. A failed device open must leave controls usable.

Synthesize original motor harmonics, filtered airflow and speed drift continuously. Alternate low and high slots, avoid recent voices, overlap replacements and sometimes hold a retiring motor far away. Use ear delay, head shadow, distance filtering and stereo reflections. This is approximate binaural rendering without measured ear profiles.

## Acceptance and evidence

Run the offline check before delivery to catch silent, overloaded or static output without playing into the owner's headphones. Include accelerated changes, all rooms, manual refresh, bounded voice count and stereo difference. Inspect form defaults and settings round trip without opening a device.

| Scenario | Expected | Result |
| --- | --- | --- |
| Start and pause | Silent until requested, ramp output, resume | Passed offline, device listening not run |
| Work session | Both bands, automatic departures, distant tails and no immediate repeats | Passed for the seeded minute with 11 departures including 4 tails, unique active types, recent queue reviewed in Engine.cs |
| Refresh | All active identities replaced, rapid requests bounded | Passed at 23.5 seconds and under repeated requests for 15 seconds, 12 voice limit |
| Compare spaces | Workshop, hangar, outdoors and cocoon differ | Partial, four 15-second sections rendered, listening pending |
| Adjust | Volume, low, high, width, count and rate persist | Partial, form settings round trip and invalid range passed, disk persistence not exercised |
| Headphones | Comfortable movement and variety over a work session | Not run |

## Historical local build 02

Owner feedback supersedes full refresh. Keep all other voices running when a timer or button replaces one slot. Coalesce rapid presses and separate transitions by at least eight seconds. Count reduction is a separate explicit control. Keep settings compatible with seven fields.

Add a headphone orbit toggle with opposed trajectories, rear filtering and varying delay. Prioritize three dryer and three vacuum profiles with distinct rotor, blade and airflow resonances. Offer a dedicated appliance mix. Test identity continuity, overlap bounds, both directions, settings migration, profile selection and stereo output offline. Listening remains subjective.

The [source image](../Humshift.png) was generated with gpt-image-2 and converted into a [multi-size Windows icon](../Humshift.ico). The program runs entirely offline.

Prompt: Square Windows app icon for spatial machine ambience. A single bold sculptural turbine made of three curved satin mint and turquoise ribbons twisting around a small luminous warm amber hub, like air spiraling around a listener. Front view, elegant rounded blades, crisp negative space, soft dimensional highlights, deep midnight navy full bleed background. Centered, fills 82 percent of canvas, readable at 24px. No text, border, outer tile, scenery, fine lines or watermark.

## Historical evidence 01

The [engine](../Engine.cs) serves the [offline check](../Check.cs) and [Windows output](../App.cs). Initial peak 4973.

## Historical local build 03 — liked combinations

The owner wants short repeat visits with adjustable frequency and duration. Build 02 writes only on normal close. Add immediate atomic settings writes on user edits, accept seven and nine legacy fields. Keep likes in a separate local file. No network or new permissions.

The audio thread publishes a stable snapshot of active slots, motor tuning, current angles, room, orbit, width and tone balance. Exclude fading tails, output volume and schedule. The form owns persistence, selection, deletion and immutable list publication. Auto visits rotate through likes after 1–30 minutes of ordinary playback, zero disables them. Manual visits work independently. Hold for 10–180 seconds after arrival. Stage entry and restoration one slot every eight seconds. Pause freezes time. Skip cancels a visit. Preserve the listener's master volume throughout.

Test a disk round trip with separate form instances and disposable state, old settings migration, manual and scheduled visits across counts, stable hold, cancellation, one-at-a-time restoration and existing audio checks. Hardware listening remains separate.

## Historical handoff 02

2026-12-25. Humshift-02.exe uses the existing output path and settings file. The two optional switches default on for legacy settings. Appliance selection applies on arrival. At four sources the initial upper slots include both families. Orbit changes angular velocity and rear coloration continuously. No measured head transfer functions or tracking.

| Check | Result and boundary |
| --- | --- |
| Check.exe, 60 seconds at maximum rate | Passed. Six changes, three tails, five appliance profiles, both orbit directions, peak 6103, mean stereo difference 476. At most one active identity lost per block, including manual at second six. |
| Rapid presses and legacy controls | Passed. Fifteen seconds at six slots, bounded overlap, pause and resume, seven to nine fields and toggle round trip. |
| Icon | Passed. One API generation, 1024 square PNG, ten ICO sizes, mint three-blade rotor with amber center verified at 256 and extracted from the compiled application at 32 pixels. Dependencies isolated in temporary storage. |
| Physical playback and comfort | Not run. The older process was left running. |

## Historical local build 04 — steady background

The listener reports simultaneous dips. Independent distance attenuation and replacement fades can coincide. Remove the appliance checkbox and keep all six profiles in normal rotation alongside other motors. Retain the old settings field for backwards compatibility. Append a persistent minimum level control defaulting to 65 percent, zero for bypass.

Measure combined stereo energy after room processing and before master volume. Raise only quiet passages with one smoothed gain for both ears. Bound gain to avoid sudden amplification. Preserve deliberate silence, startup fade, pause, overall volume and favorite settings. Compare seeded quiet one-second windows with and without assistance, exercise silence and legacy settings, then rerun the existing offline suite.

## Historical handoff 03

2026-12-25. [Library controls](../Library.cs) and [visit logic and storage](../Favorites.cs) preserve combinations for later use. Default interval five minutes and hold thirty seconds. Automatic visits follow list order. Controls remain at baseline during visits. Live volume stays independent. Normal playback resumes eight seconds after restoration.

| Acceptance | Result |
| --- | --- |
| Persistence | Passed in Check.Visits with a fresh disposable directory, two writes and a second form. Volume 19, interval 1, duration 12 and two likes recovered. Legacy seven and nine fields passed. |
| Automatic return | Passed with accelerated clock and periodic stereo rendering. Two to six to two, one identity per step, 120 tenths held, baseline slots, types and motor frequencies restored. Initial identity assertion sampled at 180 seconds after the next ordinary change. Corrected the observation to 170 seconds inside the restoration window. |
| Manual visit and cancellation | Passed with scheduling disabled, skip and continued ordinary playback. |
| Regression | Check.exe passed the original minute and rapid replacement. Peak 6103, six changes, three tails. |
| Listening | Not run on physical headphones. No exact replay of noise or retiring tails. |

## Historical handoff 04

2026-12-25. Humshift-04.exe removes the appliance switch. Linked stereo compensation starts after four seconds and is capped at 3x. It adds no noise. The target is relative to the internal mix and cannot guarantee a physical sound level.

Check.exe passed. Seed 185, two sources, maximum change rate, 45 seconds excluding the first five from measurement. Minimum one-second RMS was 748.1 before changes and at zero, 969.6 at 65 and 1319.8 at 90. Maximum stayed 1493.9. Zero volume stayed silent. The 82 percent setting survived disk reload. Legacy settings, favorites, transitions and pause passed. Hardware listening not run.

## Language and contrast since build 05

The owner requested five widely spoken languages including Russian, a shorter change action and legible favorites. Use Russian by default plus English, Mandarin Chinese in simplified script, Hindi and Spanish. The form translates labels, sound descriptions, saved mixes, dialogs and live states without touching audio identity. Save a language index after the twelve settings fields. Keep legacy formats. Use ASCII >> for changing one source. Paint inactive actions explicitly for readable contrast.

2026-12-25. [Language table and button rendering](../Languages.cs) live in the application. Check.exe passed five language selections, translated sound names, room retention, Spanish disk reload, legacy settings and offline engine checks. The hidden form initially rendered without child controls. Individual control renders verified active mint and inactive slate Listen buttons, Russian, Chinese and Hindi labels. Native combo text was absent in offline images. Live desktop rendering and physical playback were not tested.

## Historical release 0.7.0 and [Cathedral development](reverb.md)

[Movement speed](motion.md) and [tray controls](tray.md) extend the previous builds. The release includes the executable and a SHA-256 checksum. Local settings, favorites, generated audio and test outputs are excluded.
