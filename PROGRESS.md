# Progress log

## 2026-11-29

Owner report: "the timer stops randomly, it doesn't count down; once it didn't start at startup".

What the evidence showed:
- `history.jsonl`: twice the timers stopped for hours with nothing logged at all (Nov 27 21:41 → 00:14, ended by "take a break now"; Nov 28 ~10:02 → 12:44, ended by quitting). No crash, no tick error. The old log recorded too little to pin the exact cause.
- Live memory dump (12:10): the tick was running, but the app thought the owner was active 3 min earlier than they were, because some app switched "keep the display on" on for a moment. Short blips like that counted as "watching a video".
- An AutoHotkey macro was running; its key presses count as input, so breaks kept coming all night on Nov 27–28.

Fixes (v1.2.1, released 2026-11-29 12:30):
- Scheduler tick runs at Normal priority instead of Background (a busy UI could starve it), and the Home countdown too.
- Watchdog: if the 1-second tick stops for 15 s, it is logged and restarted.
- A break that doesn't end on time is ended (it would hold every timer); a card or lock from an old break can't end a newer one.
- A notification card that is closing always closes after 1 s, even when its fade animation never finishes (screen off/locked); before, every later card waited behind it.
- "Keep the display on" only counts as activity after 5 s straight (new `SustainedSignal`, unit-tested).
- app.log now records pause/resume with the reason, countdown frozen/running with where the idle time came from, due breaks that can't start, lock/unlock, sleep/wake.
- README: FAQ entry on the countdown and macros; fixed two broken paths in the bug-report section.

Verified: 178 unit tests, Release build, self-test 16/16 on the release exe (hidden desktop, with the owner's OK), settings coverage OK. Old state tagged `keep/before-timer-fix-2026-11-29`.

**Next:** the owner updates (Settings › General › Check now, or the card within a day). After the next "stop", read app.log.

## 2026-11-21

- Default breaks are now **Short break** (20 min / 20 s, notification) and **Long break** (60 min / 5 min, fullscreen), with neutral messages. The old "Eye rest" / "Stretch" defaults are kept in tag `keep/default-names-2026-11-21`.
- All popups use the app's own themed dialog; a source-guard test fails if `MessageBox.Show` comes back.
- Icon: one stopwatch icon everywhere, using the sharpest frame (no blurry 16 px upscale).
- Texts tab starts with each break's name and messages.
- Repo: issue templates, area labels, README "report a bug" section, `docs/UX-GUIDELINES.md`, `CLAUDE.md`. History rewritten so every commit except the first is authored by Claude.
- Owner's PC: lesson times added as quiet times; break messages set to "Stand up" / "Look away and make a bit of stretching"; fullscreen opacity 100 %.
- Verified: 161 unit tests and self-test 16/16 (as of this entry).

- Owner OK'd clearing the Windows icon cache: Explorer restarted and the cache was deleted.
- **Auto-updater (v1.1.0):**
  - checks the GitHub latest release 30 s after start and then daily;
  - the card offers Update now / What's new / Later;
  - Update now downloads, checks the file is a real exe and matches the release size, renames the running exe to `.old`, swaps the new one in and restarts with `--updated-from`;
  - only trusts download URLs from this repo's releases;
  - Settings › General has the switch and a "Check now" button, and the tray menu shows "Update to …" when one is available.

- Verified the update end to end: a 1.0.9 copy found v1.1.0, "Update now" swapped the exe (byte-identical to the release) and restarted, then showed "Updated to 1.1.0"; `.old` was removed.
- README: note that the project is maintained by Claude with human review.
- Owner's PC: installed v1.1.0 from the release; tray icon stays in the hidden area under the arrow (owner's choice; "always show" was tried and undone).

- README: why Break App exists (Stretchly wasn't customizable enough and was too easy to ignore and switch off).
- **Settings rework (v1.2.0)**, organized by what people want to do, per `docs/UX-GUIDELINES.md`:
  - 10 categories → 8: Home (new) · Breaks · When to pause · Look & sound · Texts · Strict mode · Stats · General;
  - Home: live "Next: … in mm:ss", Take a break now, Pause/Resume, breaks with on/off, today's numbers, quick links;
  - Warnings page dropped (each break's editor has its warning); "rule" → "break" everywhere;
  - When to pause starts with quiet times;
  - a lone button is never full-width;
  - the old layout is in tag `keep/settings-layout-2026-11-21`.
- Verified: 174 tests, self-test 16/16, settings coverage OK, pages reviewed off-screen.

**Next:**
- The owner tries v1.2.0 (their 1.1.0 install should offer "Update now"). Then more UX polish from their feedback.

## 2026-11-20

First version: scheduler, notification/window/fullscreen breaks, input lock, pausing, idle, commitment mode, stats, settings window, setup guide, self-test, live tests with short rules (found and fixed a merged-lock bug). Public on GitHub with release v1.0.0.
