# BetterHOI4Engine

An unofficial Windows performance patch for large single-player Hearts of Iron IV campaigns. It targets repeated ship checks at speed 5. It adds no unit caps and leaves graphics settings alone.

**[Download setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.0/setup.exe)** · [Release notes](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/tag/v1.0.0)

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

Elapsed seconds per in-game day at speed 5 on one PC, with the same AI settings in each pair. Lower is faster. The baseline was the earlier optimized Wide build, not vanilla.

| Campaign copy | Starting ships | Full days | Earlier build | Fleet scan build |
| --- | ---: | ---: | ---: | ---: |
| June 1940 | 40,636 | 59 | 2.26 s | 1.57 s |
| December 1940 | 47,409 | 32 | 3.05 s | 1.60 s |

The matched runs used separate, hands-off launches. AI choices can diverge. In the December test the longest window response still took 1.53 seconds. Longer testing showed later slowdowns. These results measure simulation time, not displayed FPS. Stutter-free play, multi-decade stability and million-ship gameplay are unverified. The separate experimental modifier and object search changes are excluded from this release.

## Remove or recover

Use Steam Play for the original engine. Disable the optional mod in your playset before removal. Close the game and launcher, rerun the same `setup.exe`, select the original game folder, and choose **Remove**. The remover checks the copy, launcher and optional files, keeps modified files and leaves unrelated shortcuts alone. A Steam update may make this patch incompatible. Do not rename an old modified file to replace the original.

## Verify or build

Compare `Get-FileHash .\setup.exe -Algorithm SHA256` with the published [SHA256SUMS](SHA256SUMS). A checksum identifies the file. It is not a publisher signature.

The source builds offline on Windows with the .NET 8 SDK and the Windows .NET Framework 4.8 assemblies. From PowerShell in this directory run

```powershell
.\Build.ps1
.\Build.ps1 -Tests
.\Tests.exe "D:\Games\SteamLibrary\steamapps\common\Hearts of Iron IV"
```

Adjust the example folder to your installation. The tests use disposable copies in a new temporary folder. They exercise wrong builds, template generation, installation, rollback, a temporary shortcut and removal. They do not launch the game.

`Data.cs` holds version-specific replacement bytes and expected hashes. `Engine.cs` handles compatibility, installation and launch. `Fleet.cs` generates optional templates. The setup makes no network calls.

Independent fan project. Not affiliated with or endorsed by Paradox Interactive. Do not distribute patched game executables.
