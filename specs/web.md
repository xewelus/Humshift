# Humshift for the browser

Status: Current browser implementation

The owner accepted a link visitors can open and play on desktop or mobile. Publish static files from main /docs on GitHub Pages. Keep Windows releases, settings and source intact. No analytics, account, microphone, external dependencies or autoplay.

## Architecture

The page owns responsive controls, browser-local settings and favorite mixes, language, playback lifecycle and a live stereo field. The AudioWorklet owns sound, movement and the swap clock. Use local relative assets under the repository prefix. Playback requires a gesture. Suspend on pause. Handle missing audio support with an explanation and the existing demo link.

## Contract

Load `audio.js` as an AudioWorklet named `humshift` with stereo output. Send `{type:'settings',settings}` with numeric volume 24, bass 72, buzz 65, width 80, movement 15, rate 55, floor 65, count 4 (2–6), room 0 (0–4 in desktop order), orbit true. Other sliders span 0–100. Send `{type:'change'}` for a new scene or `{type:'restore',voices}` for a saved arrangement. The worklet posts `{voices:[{kind,hz,angle,slot,id,distance,active}]}` at about 10 Hz. Kinds 0–11 follow Engine.Names and 12–17 follow Engine.Fans. Angles are in radians from the front, positive to the right. Distance 1 marks the radar boundary. The favorites format still uses kind, hz, angle and slot for each active voice.

## Source transitions

- On a fresh start, create a complete scene with sources spaced around the listener. Change replaces the whole scene on demand. Apply a short audio fade to avoid clicks during a reset. Pause and resume preserve the scene.
- During automatic playback, replace one slot per transition. The retiring source travels beyond the visible field and fades continuously. The incoming source starts beyond the field and enters gradually. Give each source its own speed and keep other sources running.
- Use the same angle and normalized distance for the audio and radar. Keep a stable ID for each source throughout its life, including arrival and departure. Keep departing sources on the radar until they leave the field. Keep saved mixes compatible by persisting only active voices in the existing format.
- Check distinct initial positions, full manual replacement, gradual automatic movement and gain, one-slot changes, bounded overlap, pause and saved mixes. At zero Movement, stationary sources stay fixed while fade and replacement still work.

## Acceptance

- Check nonzero, bounded, distinct stereo channels, movement freeze, room changes, manual and automatic isolated transitions, saved recall and silence at zero volume. Use generated motor and airflow sounds, never a repeated preview.
- Check Play, pause, slider effects, persistence, saving and returning to a mix, language and narrow layout. English and Russian first. Desktop-only features include tray and scheduled favorite visits.
- Verify public page, script and audio module access with no login. Separate automated checks from listening and physical phone tests.

## Running and testing

Serve `docs/` over HTTPS or localhost. Opening the HTML directly from disk does not provide a supported worklet origin. No build step is required. GitHub Pages serves the same static files from `main` at [Humshift Web](https://xewelus.github.io/Humshift/).

Run `node tests/audio-web.cjs` from the repository root. The test drives the worklet at 44.1 and 48 kHz with synthetic output buffers. Both rates passed stereo, movement, room, transition, recall and mute checks during initial implementation.

The initial muted Chromium check exercised the player at desktop and mobile widths, including pause and resume, room and volume persistence, switching languages and starting a saved mix after reload. Recall preserves the current volume. Physical phone playback, locked-screen behavior and listening comfort remain unverified.

For Web 0.12.0, the worklet suite checks both sample rates. A separate Chromium run at 390 pixels verified separated starting positions, one automatic replacement with travel in both directions, a full manual replacement, saving a mix and pause/resume. A seeded 32-second stereo render checks the transition boundaries and sustained background level.
