## Faster territory transfers and annexations

Close HOI4 and the Paradox Launcher. Download [setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.2.0/setup.exe), choose **Check build**, then **Install**. The v1.1.0 launcher can update automatically. Matching public v1.0.x installations upgrade in place. Use a duplicate manual save for testing.

Automatic updates are enabled by default. The BetterHOI4Engine launcher checks GitHub before play. It verifies the project signature on `update.txt`, the installer checksum and the version before running a newer installer. To opt out, uncheck automatic updates during installation. Steam Play opens the original game.

HOI4 can now collect front updates during a transfer and refresh affected countries’ borders once per state. Simple owned-state transfer loops can share one front update. There are no new unit limits or changes to production, movement rules or graphics settings. The AI component stays optional.

In a January 1944 campaign, a scripted 537-state transfer took **5.03 s** versus **79.65 s** on v1.1.0. A separate 571-state annexation took **5.38 s** versus **7.97 s**. The 14-state award at the end of a scripted peace conference took about **20 ms** versus **218 ms**. This measures the award only.

Eight ordinary days at speed 5 took 11.80 s versus 12.16 s. These are short tests on one PC, with profiling enabled on some older runs. Very large transfers can still pause the game for several seconds.

Experimental Windows x64 single-player release. Requires Steam HOI4 **1.20.2.1 (0f3f)**, .NET Framework 4.8 and AVX2. The installer and modified game copy do not carry a valid Windows publisher signature. Keep security protections enabled. Compare setup.exe with the attached SHA256SUMS. No game executable, save or profile is included.

See [test details and limitations](https://github.com/swissvodkagaming/BetterHOI4Engine/tree/v1.2.0#test-results-and-limits).
