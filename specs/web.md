# Humshift for the browser

Status: Current browser implementation

The owner accepted a link visitors can open and play on desktop or mobile. Publish static files from main /docs on GitHub Pages. Keep Windows releases, settings and source intact. No analytics, account, microphone, external dependencies or autoplay.

## Architecture

The page owns responsive controls, browser-local settings and favorite mixes, language, playback lifecycle and a live stereo field. The AudioWorklet owns sound, movement and the swap clock. Use local relative assets under the repository prefix. Playback requires a gesture. Suspend on pause. Handle missing audio support with an explanation and the existing demo link.

## Contract

Load audio.js as an AudioWorklet named humshift, stereo output. Send {type:'settings',settings} with numeric volume 24, bass 72, buzz 65, width 80, movement 15, rate 55, floor 65, count 4 (2–6), room 0 (0–4 in desktop order), orbit true. Other sliders span 0–100. Send {type:'change'} to swap one source or {type:'restore',voices} for a saved arrangement. Worklet posts {voices:[{kind,hz,angle,slot}]} at about 10 Hz. Kinds 0–11 follow Engine.Names, 12–17 Engine.Fans. Radians start at front, positive to right.

## Acceptance

- Check nonzero, bounded, distinct stereo channels, movement freeze, room changes, manual and automatic isolated transitions, saved recall and silence at zero volume. Use generated motor and airflow sounds, never a repeated preview.
- Check Play, pause, slider effects, persistence, saving and returning to a mix, language and narrow layout. English and Russian first. Desktop-only features include tray and scheduled favorite visits.
- Verify public page, script and audio module access with no login. Separate automated checks from listening and physical phone tests.

## Running and testing

Serve `docs/` over HTTPS or localhost. Opening the HTML directly from disk does not provide a supported worklet origin. No build step is required. GitHub Pages serves the same static files from `main` at [Humshift Web](https://xewelus.github.io/Humshift/).

Run `node tests/audio-web.cjs` from the repository root. The test drives the worklet at 44.1 and 48 kHz with synthetic output buffers. Both rates passed stereo, movement, room, transition, recall and mute checks during initial implementation.

The initial muted Chromium check exercised the player at desktop and mobile widths, including pause and resume, room and volume persistence, switching languages and starting a saved mix after reload. Recall preserves the current volume. Physical phone playback, locked-screen behavior and listening comfort remain unverified.
