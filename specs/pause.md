# High-visibility pause overlay

## Current local build 0.11

Use the selected variant A: retain the playing turbine, add a 10–11 pixel dark navy circular badge at bottom right with a mint outline one pixel wide at 16 pixels and two clear white pause bars. Scale to 32 pixels. Check the cached bars, badge and unchanged area offline; visual review and live shell behavior remain separate. Do not publish.

Check-11.exe passed offline, including white bar pixels, badge center, unchanged upper and left areas, tray controls and Cathedral regressions. The coordinator compared three designs on light and dark backgrounds and reviewed the final 16 and 32 pixel renders. Live shell display remains untested.

## Historical local build 0.10

Owner clarification: retain the ordinary turbine in the idle and paused icon, visible around two large yellow pause bars with dark outlines. The playing icon and tray controls remain unchanged. Verify the cached 16 and 32 pixel icons, the bars and outline, and unchanged background outside the overlay offline. Prepare both sizes for visual review. Do not publish.

The offline Check-10.exe passed, including every pixel of the bars, outlines and unchanged background at 16 and 32 pixels, tray controls and Cathedral regressions. Visual review accepted both sizes; live shell display remains untested.

## Historical local build 0.9

- The small corner badge in 0.7 was difficult to see.
- Playback retains the mint turbine. Idle and paused states use a full yellow square with two navy bars.
- Mouse controls, audio and [Cathedral](reverb.md) are unchanged.

## Historical 0.9 implementation and verification

[Tray rendering](../Tray.cs) uses a dark outline and pixel-aligned bars. Each bar measures 3 by 10 pixels with a 2 pixel gap at 16 pixels. Dimensions double at 32 pixels.

2026-12-25. GPT-6.1 Terra implemented the bounded icon change. The first compilation lacked an output directory. After creating it, both builds and Check.exe passed including bar and gap color checks, tray controls and Cathedral. The coordinator reviewed both sizes on white and dark backgrounds. Live shell display was not tested.
