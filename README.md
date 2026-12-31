# BetterHOI4Engine

An unofficial Windows performance patch for large single-player Hearts of Iron IV campaigns. It targets repeated ship and province checks at speed 5. It adds no unit caps and leaves graphics settings alone.

**[Download setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/setup.exe)** · [Latest release notes](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest) · [Checksum](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/SHA256SUMS)

**Upgrading?** With automatic updates enabled, launchers from 1.1.0 onward check for a new release on startup. For a manual upgrade, close the game and Paradox Launcher, run the new installer and choose **Install**. Setup recognizes matching public launcher and engine pairs from 1.0.0 through 1.2.0. It keeps temporary backups during replacement and refuses to overwrite unknown files.

## Compatibility

- Windows x64, .NET Framework 4.8 and an AVX2-capable CPU.
- An existing Steam installation of HOI4 **1.20.2.1 (0f3f)**. Setup accepts exactly one original executable, verified by SHA-256. Other editions, updates or premodified files will fail the build check.
- A writable installation folder. Setup runs as the current user.
- Experimental and unsigned. The patched copy no longer has a valid publisher signature. If blocked, keep protections enabled and use the original game in Steam. Use only for single player, with a duplicate manual save.

## Install and play

1. Close HOI4 and the Paradox Launcher. Run `setup.exe`. Check the detected game folder or browse to your original `hoi4.exe`.
2. Choose **Check build** for a read-only compatibility test. The separate desktop shortcut is selected by default. AI changes are optional and off by default.
3. Choose **Install**. Automatic GitHub updates are on by default. The package contains no game executable, saves or user profiles.
4. If you selected the AI component, enable **BetterHOI4Engine | Optional AI** in a Paradox Launcher playset, then close the launcher. Avoid conflicting AI mods, including the older Long Campaign mod. The component affects AI countries on both sides.
5. Start Steam. Open the **BetterHOI4Engine** shortcut or `BetterHOI4Engine.exe` in the game folder. The launcher checks both engine files and uses the last active mod list. Load a duplicate with **Single Player > Load Game**. Both versions share the usual autosave slots.

## Automatic updates

When enabled, setup checks GitHub after installation. The installed BetterHOI4Engine launcher also checks before starting HOI4. It waits up to 5.5 seconds for the network. Offline, invalid or unchanged releases leave the current version in use. No service runs during gameplay. Steam Play bypasses this launcher.

The updater verifies the project signature on [update.txt](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/update.txt), accepts only newer versions, and checks the installer SHA-256 and assembly version before starting it. This signature is separate from Windows publisher signing. Verified installers go in `%LOCALAPPDATA%\BetterHOI4Engine\updates\<version>`. The downloaded setup in your Downloads folder stays unchanged. Automatic upgrades preserve the existing shortcut, playset and optional AI files.

To change this preference, run the installer for your installed version, select the game folder, toggle **Install verified GitHub updates automatically** and choose **Install**. Turning updates off creates `BetterHOI4Engine.offline` in the game folder.

## What changes

Setup builds `hoi4_BetterHOI4Engine.exe` from the exact local game file and adds `BetterHOI4Engine.exe` as its launcher. The original executable, Steam shortcut, playset selection and saves are left alone.

The patch checks ship IDs in groups of four, keeps position hints with a full ID check and avoids repeating a completed scan for adjacent references to the same task force within one update. A scan that grows the queue requires another check. Hints have a fallback search. Their table size places no limit on fleets. The launcher selects performance cores only on the specific i9-14900K topology tested. Other PCs use normal Windows scheduling.

The optional component generates fleet templates from your own game data and adjusts AI planning intervals, air assignments, convoy grouping and map refresh timing. Larger groups can cover fewer routes, AI decisions may take longer, and map overlays may refresh less often. It adds files under the game's Documents mod directory in `betterhoi4engine` plus `betterhoi4engine.mod`. It does not merge or disband existing units.

## Test results and limits

### 1.3.0 · Annexations and speed 5

During a single annexation, the game walks a snapshot of the losing country's states. The patch keeps the list of countries needing a border refresh across this loop and processes it at the end. Each state still runs its own ownership, control and completion routines. The queue holds up to 16 different countries on the stack. Additional countries get immediate updates. Every province still registers its area changes. The game processes pending areas before the grouped border refresh. Full rebuild requests remain immediate. Individual scripted transfers retain the per-state boundary.

Mods that inspect intermediate borders or area data during a transfer can see different results. Keep a separate manual save. Tests cover the outcomes below and cannot establish equivalence for every script or campaign.

For ordinary simulation, the engine checks two equipment flags in one pass, reads ahead in ship lists, simplifies route comparisons and checks for completed jobs during a wait. The existing route priorities and tie breakers stay in place. No new limits apply to divisions, ships, fleets or planes. Production, movement rules, AI settings and graphics settings are unchanged by this update.

Fresh launches loaded a copy of the same January 1944 campaign with 1,537 divisions, 66,542 ships and 53,547 planes. These are wall times on one PC, with the same AI mod and graphics settings, profiling off and autosaves disabled in the test profile.

| Work at speed 5 | v1.2.0 | v1.3.0 |
| --- | ---: | ---: |
| Annex 571 states and transfer troops | 6.41 s and 5.26 s | 1.75 s and 1.85 s |
| Annex 81 states and transfer troops | 1.52 s | 0.48 s |
| Transfer 537 states individually in one scripted loop | 6.01 s | 2.23 s |
| Award 14 states at conference end | 20 ms | 20 ms |
| Simulate 16 ordinary days | 30.54 s and 23.26 s | 22.995 s and 26.25 s |

In both large annexation tests the recipient ended with 652 states under its control and 29,474 ships, including 20,540 transferred ships. The scripted loop left the sender with 34 states and the recipient with 618. Control matched ownership immediately after the transfer and on the next seven daily checks. The award timer excludes occupation, negotiations and the rest of conference processing.

The two ordinary-day runs overlapped the baseline range. Background CPU load varied substantially. These numbers do not establish a consistent improvement at speed 5. The longest observed window message response in each new 16-day run was 69 ms. The large annexation still stops play for over a second. These short simulation tests do not measure FPS, decades of play or million-ship campaigns.

### 1.2.0 · Territory transfers and annexations

HOI4 could rebuild fronts for each province in a scripted transfer. The patch uses the game's existing routine for grouping updates. It also collects repeated requests to refresh the same country's borders within a single state. After 16 distinct countries, additional requests run immediately. Every country still gets processed. Province ownership, control and troop transfers use the existing game routines.

An owned-state loop can share a front update when its sole action is a supported transfer or controller change. Mixed scripts keep the usual timing between states. Grouping changes when front and border data becomes visible during the operation. Scripts that inspect intermediate results may behave differently.

Tests used fresh launches of a January 1944 campaign copy at speed 5 with 1,537 divisions, 66,542 ships and 53,547 planes. Autosaves were off only in the test profile.

| Timed work | 1.1.0 | 1.2.0 |
| --- | ---: | ---: |
| Move 537 states individually in one scripted loop | 79.65 s | 5.03 s |
| Annex a country with 571 states and transfer its troops | 7.97 s | 5.38 s |
| Annex 81 states and transfer troops | 1.91 s | 1.26 s |
| Transfer 14 states at conference end | 218 ms | 20 ms |
| Eight ordinary days | 12.16 s | 11.80 s |

The 537-state loop left the sender with 34 states and the recipient with 618. A repeat took 5.37 s. The recipient controlled all 618 owned states immediately afterward. The single 571-state annexation left the winner with 652 states. The smaller annexation and the scripted peace event ran back to back. The 14-state timer covered the award at conference end. It excludes occupation, negotiations and other conference processing.

The first eight days of a 32-day run were compared with a separate eight-day baseline. The full run took 47.16 seconds. The longest response to a no-op window message was 111 ms. These times measure the simulation and window responsiveness, not FPS. The older bulk and small-event runs also collected profiling samples. Machine load, timing resolution and AI decisions can affect the numbers. Multi-second pauses remain. No multi-decade or million-ship test was performed.

### 1.1.0 · Front lists and automatic updates

When fronts change, the engine checks whether a province or an ordered pair is already listed. The patch compares eight pointers or four pairs at a time with AVX2, checks the remaining entries individually and preserves the original order. It keeps the existing worker scheduling and border walks.

Runs used private copies of one January 1944 campaign on the same PC, starting with 1,537 divisions, 66,542 ships and 53,547 planes. Each run started a fresh process with the same AI settings, speed 5 and autosaves off in the test profile. The release leaves autosaves alone.

| Timed work | 1.0.2 runs | 1.1.0 run |
| --- | ---: | ---: |
| Eight days with no added events | 40.40 s, 14.68 s | 12.74 s |
| 81-state annexation with troop transfer | 1.76 s, 3.65 s | 2.48 s |
| 14-state award at the end of a scripted peace conference | 237 ms, 392 ms | 264 ms |
| 537 consecutive scripted state transfers | 83.08 s, 89.20 s | 95.20 s |

The eight-day timer ran from the first daily marker on January 7 to January 15. Both builds ended with 66,546 ships. The first baseline had nine window responses above 500 ms. The slowest took 2.21 s. On the baseline rerun the longest was 60 ms, compared with 58 ms on 1.1.0. This measures responses to a no-op window message, not FPS.

The annexation and peace award ran back to back, timed separately. All 81 states transferred. The second timer measured a 14-state effect triggered when the conference ended, excluding player negotiations. Both times fall inside the baseline range. Separate earlier 1.0.2 tests without the other event timed the annexation at 1.99 and 1.73 s and the award at 322 ms.

The bulk test moved 537 non-core states one by one. The sender went from 571 states to 34 and the recipient from 81 to 618. Both versions blocked the interface during that operation.

AI choices and background CPU load varied. These short tests do not establish a consistent speedup or predict multi-decade performance. The release excludes experimental changes to worker scheduling and border walks. Stutters and long transfers remain possible.

### 1.0.2 · Naval battles and territory transfers

The combat lookup compares the full ship ID before resolving the reference. It still checks the resolved object and keeps the original search order. The patch also shortens sorted modifier searches and checks 16 entries at once during long removal scans. On a hit, it keeps the game's swap order, including duplicate entries. Unit movement rules, production rates and troop limits are unchanged.

Paired speed 5 runs used private copies of a 1944 campaign on one PC. Timing starts at the first daily marker. A pause here means the game window took at least 500 ms to respond to a no-op message.

| Scenario | 1.0.1 elapsed | 1.0.2 elapsed | Pauses before → after |
| --- | ---: | ---: | ---: |
| Four days including a large naval battle | 27.37 s | 9.93 s | 28 → 0 |
| Three days including a scripted 81-state annexation | 42.55 s | 6.87 s | 50 → 1 |
| Eight days including a scripted AI war | 102.64 s | 12.45 s | 120 → 0 |
| Eight days with no extra test events | 14.79 s | 13.73 s | 0 → 0 |

Most of the gain came from naval combat. In the four-day run the busiest day fell from 22.72 to 4.29 seconds. The remaining three days took slightly longer. The annexation itself still caused a pause of 1.79 seconds, down from 1.87 seconds. All 81 states transferred in both runs. The eight-day test ended with 66,554 ships in both runs. It measured wartime simulation, not a peace conference.

In a separate scripted peace conference, an end-of-conference effect transferred 14 states. The transfer portion took about 309 ms with 1.0.1 and 314 ms with 1.0.2. There was no measurable benefit for this case. This test excludes player negotiations.

These are individual runs. AI choices and other unit totals can vary. The test scripts are excluded from the installer. Results do not establish a guaranteed frame rate, instant treaties, or smooth performance for decades.

### 1.0.1 · Daily ship naming

When many numbered ship names are already taken, the new lookup marks used numbers in a temporary bit set. It reuses that memory for further ranges as needed. The game still checks the final name. No names or counts are stored between calls.

One five-day speed 5 stress test used an October 1941 campaign copy, accelerated dockyard output for both builds and disabled autosaves. Ship counts matched each day, rising from 49,987 to 50,164. The installer keeps normal production and autosave settings.

| Measurement | 1.0.0 | 1.0.1 |
| --- | ---: | ---: |
| Median of the longest window response each day | 1,162 ms | 107 ms |
| Window responses over 500 ms | 5 | 0 |
| Mean seconds per game day | 2.84 | 1.88 |

With normal production, the same campaign averaged 1.72 and 1.74 seconds per day over eight days. Other slowdowns remain. A separate June test included a 9.14-second day with 1.0.1. Window response measures interface stalls, not FPS. These short tests on one PC do not predict performance for every campaign.

### 1.0.0 · Fleet scans

Elapsed seconds per in-game day at speed 5 on one PC, with the same AI settings in each pair. Lower is faster. The baseline was the earlier optimized Wide build, not vanilla.

| Campaign copy | Starting ships | Full days | Earlier build | Fleet scan build |
| --- | ---: | ---: | ---: | ---: |
| June 1940 | 40,636 | 59 | 2.26 s | 1.57 s |
| December 1940 | 47,409 | 32 | 3.05 s | 1.60 s |

The matched runs used separate, hands-off launches. AI choices can diverge. In the December test the longest window response still took 1.53 seconds. Longer testing showed later slowdowns. These results measure simulation time, not displayed FPS. Stutter-free play, multi-decade stability and million-ship gameplay are unverified. The separate experimental modifier and object search changes are excluded from this release.

## Remove or recover

Use Steam Play for the original engine. Disable the optional mod in your playset before removal. Close the game and launcher, run `setup.exe` for the installed version from the release page or update cache, select the original game folder, and choose **Remove**. The remover checks the copy, launcher and optional files, keeps modified files and leaves unrelated shortcuts alone. A Steam update may make this patch incompatible. Do not rename an old modified file to replace the original.

## Verify or build

Compare `Get-FileHash .\setup.exe -Algorithm SHA256` with the [checksum for the same release](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/SHA256SUMS). A checksum identifies the file. It is not a publisher signature.

The source builds offline on Windows with the .NET 8 SDK and the Windows .NET Framework 4.8 assemblies. From PowerShell in this directory run

```powershell
.\Build.ps1 -SdkVersion 8.0.428
.\Build.ps1 -Tests
.\Tests.exe "D:\Games\SteamLibrary\steamapps\common\Hearts of Iron IV"
```

Adjust the example folder to your installation. The tests use disposable copies in a new temporary folder. They exercise wrong builds, template generation, installation, rollback, a temporary shortcut and removal. They do not launch the game.

`Data.cs` holds version-specific replacement bytes and expected hashes. `Engine.cs` handles compatibility, installation and launch. `Fleet.cs` generates optional templates. `Update.cs` handles GitHub checks. The update tests need the exact release build corresponding to the signed manifest. Run `Tests.exe --verify-latest` separately to compare that build with a live download without installing it.

`native/names.asm` and `native/erase.asm` contain the name and list removal routines. Run `native\build.cmd` and `native\erase_check.cmd` with Visual Studio 2022 Build Tools and the x64 C++ tools installed at the default location to test them on synthetic data. The installer uses the compiled routines embedded in `Data.cs`.

Run `native\scan_check.cmd` on an AVX2 PC for the front routines in `native/front.asm`. It compares 50,000 synthetic list and ordered-pair searches against reference results. This tests the routines in isolation. It cannot verify every game state or mod.

Run `native\transfer_check.cmd` with Python 3 and the same Build Tools. It compares the assembled transfer routines and unwind record with the installer data, checks inline patch bytes and compares 250,000 route choices and 250,000 equipment queries with reference implementations.

For releases, add the previous launcher and engine hashes to `Engine.KnownPair`, build with the pinned SDK, sign the version and installer digest in `update.txt` using the project key, run the tests and update `SHA256SUMS` and `RELEASE.md`. A version tag such as `v1.3.0` triggers a Windows rebuild. Publication requires a matching assembly version, SHA-256 digest and project signature.

Independent fan project. Not affiliated with or endorsed by Paradox Interactive. Do not distribute patched game executables.
