## Faster annexations and simulation updates

Close HOI4 and the Paradox Launcher. Download [setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.3.0/setup.exe), select **Check build**, then **Install**. Launchers from v1.1.0 and v1.2.0 can update automatically if enabled. Steam Play still opens the original game.

The engine groups repeated border and area updates during an annexation. It also combines equipment checks, reads ahead when scanning ships and checks for completed jobs more frequently. This update adds no unit limits and leaves production, movement, AI settings and graphics unchanged.

A 571-state annexation took **1.75 and 1.85 seconds** in two tests, down from 6.41 and 5.26 seconds on v1.2.0. An 81-state annexation fell from **1.52 to 0.48 seconds**. A scripted transfer of 537 states took **2.23 seconds** versus 6.01 seconds. The 14-state peace award took about 20 ms on both builds, excluding the rest of the conference.

Ordinary speed 5 showed much less change. Sixteen days took 23.00 and 26.25 seconds. The two v1.2.0 runs took 30.54 and 23.26 seconds. Background load varied, so these runs cannot establish a reliable speedup for everyday play.

Grouping updates can change what scripts see midway through a transfer. Use a duplicate manual save. See [timings and limitations](https://github.com/swissvodkagaming/BetterHOI4Engine/tree/v1.3.0#test-results-and-limits).

Experimental Windows x64 single-player release for Steam HOI4 **1.20.2.1 (0f3f)**. Requires .NET Framework 4.8 and AVX2. The updater checks the project signature on `update.txt` and the installer digest. The installer and modified game copy lack a valid Windows publisher signature. Keep protections enabled. No game executable, save or profile is included.
