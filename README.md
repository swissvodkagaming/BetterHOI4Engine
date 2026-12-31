# BetterHOI4Engine

An unofficial Windows performance patch for large single-player Hearts of Iron IV campaigns. It targets repeated ship checks at speed 5. It adds no unit caps and leaves graphics settings alone.

**[Download setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/setup.exe)** · [Latest release notes](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest) · [Checksum](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/SHA256SUMS)

**Upgrading?** Close the game and Paradox Launcher. Disable the optional AI mod if enabled. Remove the installed version using its own installer ([1.0.1](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.1/setup.exe) or [1.0.0](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.0/setup.exe)), then install the latest release. Setup leaves unrecognized files in place.

## Compatibility

- Windows x64, .NET Framework 4.8 and an AVX2-capable CPU.
- An existing Steam installation of HOI4 **1.20.2.1 (0f3f)**. Setup accepts exactly one original executable, verified by SHA-256. Other editions, updates or premodified files will fail the build check.
- A writable installation folder. Setup runs as the current user.
- Experimental and unsigned. The patched copy no longer has a valid publisher signature. If blocked, keep protections enabled and use the original game in Steam. Use only for single player, with a duplicate manual save.

## Install and play

1. Close HOI4 and the Paradox Launcher. Run `setup.exe`. Check the detected game folder or browse to your original `hoi4.exe`.
2. Choose **Check build** for a read-only compatibility test. The separate desktop shortcut is selected by default. AI changes are optional and off by default.
3. Choose **Install**. Keep the same installer for removal. The package contains no game executable, saves or user profiles.
4. If you selected the AI component, enable **BetterHOI4Engine | Optional AI** in a Paradox Launcher playset, then close the launcher. Avoid conflicting AI mods, including the older Long Campaign mod. The component affects AI countries on both sides.
5. Start Steam. Open the **BetterHOI4Engine** shortcut or `BetterHOI4Engine.exe` in the game folder. The launcher checks both engine files and uses the last active mod list. Load a duplicate with **Single Player > Load Game**. Both versions share the usual autosave slots.

## What changes

Setup builds `hoi4_BetterHOI4Engine.exe` from the exact local game file and adds `BetterHOI4Engine.exe` as its launcher. It refuses to overwrite different files. The original executable, Steam shortcut, playset selection and saves are left alone.

The patch checks ship IDs in groups of four, keeps position hints with a full ID check and avoids repeating a completed scan for adjacent references to the same task force within one update. A scan that grows the queue requires another check. Hints have a fallback search. Their table size places no limit on fleets. The launcher selects performance cores only on the specific i9-14900K topology tested. Other PCs use normal Windows scheduling.

The optional component generates fleet templates from your own game data and adjusts AI planning intervals, air assignments, convoy grouping and map refresh timing. Larger groups can cover fewer routes, AI decisions may take longer, and map overlays may refresh less often. It adds files under the game's Documents mod directory in `betterhoi4engine` plus `betterhoi4engine.mod`. It does not merge or disband existing units.

## Test results and limits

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

Use Steam Play for the original engine. Disable the optional mod in your playset before removal. Close the game and launcher, rerun the same `setup.exe`, select the original game folder, and choose **Remove**. The remover checks the copy, launcher and optional files, keeps modified files and leaves unrelated shortcuts alone. A Steam update may make this patch incompatible. Do not rename an old modified file to replace the original.

## Verify or build

Compare `Get-FileHash .\setup.exe -Algorithm SHA256` with the [checksum for the same release](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/latest/download/SHA256SUMS). A checksum identifies the file. It is not a publisher signature.

The source builds offline on Windows with the .NET 8 SDK and the Windows .NET Framework 4.8 assemblies. From PowerShell in this directory run

```powershell
.\Build.ps1
.\Build.ps1 -Tests
.\Tests.exe "D:\Games\SteamLibrary\steamapps\common\Hearts of Iron IV"
```

Adjust the example folder to your installation. The tests use disposable copies in a new temporary folder. They exercise wrong builds, template generation, installation, rollback, a temporary shortcut and removal. They do not launch the game.

`Data.cs` holds version-specific replacement bytes and expected hashes. `Engine.cs` handles compatibility, installation and launch. `Fleet.cs` generates optional templates. The setup makes no network calls.

`native/names.asm` and `native/erase.asm` contain the name and list removal routines. Run `native\build.cmd` and `native\erase_check.cmd` with Visual Studio 2022 Build Tools and the x64 C++ tools installed at the default location to test them on synthetic data. The installer uses the compiled routines embedded in `Data.cs`.

For releases, build with `./Build.ps1 -SdkVersion 8.0.428`, run the local tests and update `SHA256SUMS` and `RELEASE.md`. A version tag such as `v1.0.1` triggers a Windows rebuild. Publication requires a matching assembly version and SHA-256 digest.

Independent fan project. Not affiliated with or endorsed by Paradox Interactive. Do not distribute patched game executables.
