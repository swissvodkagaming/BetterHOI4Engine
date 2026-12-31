## Front lists and automatic GitHub updates

Close HOI4 and the Paradox Launcher. Download [setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.1.0/setup.exe), choose **Check build**, then **Install**. Matching public 1.0.x installations upgrade in place. Use a duplicate manual save for testing.

Automatic updates are enabled by default. The BetterHOI4Engine launcher checks GitHub before play. It verifies the project signature on `update.txt`, the installer checksum and the version before running a newer installer. To opt out, uncheck automatic updates during installation. Steam Play opens the original game.

This build uses AVX2 to check front lists and ordered province pairs in groups when territory changes hands. There are no new unit limits or changes to production, movement rules or graphics settings. The AI component stays optional.

In a January 1944 campaign with 66,542 ships, eight days at speed 5 took **12.74 s**. The two v1.0.2 runs took 40.40 s and 14.68 s. An 81-state annexation took **2.48 s** and a scripted 14-state peace award took **264 ms**. Both were within the earlier version's range.

**Large transfers can still freeze the interface.** Moving 537 states one by one took 95.20 s, compared with 83.08 s and 89.20 s on v1.0.2. CPU load and AI behavior varied. These short tests cannot guarantee faster play, instant treaties or stutter-free campaigns.

Experimental Windows x64 single-player release. Requires Steam HOI4 **1.20.2.1 (0f3f)**, .NET Framework 4.8 and AVX2. The installer and modified game copy do not carry a valid Windows publisher signature. Keep security protections enabled. Compare setup.exe with the attached SHA256SUMS. No game executable, save or profile is included.

See [test details and limitations](https://github.com/swissvodkagaming/BetterHOI4Engine/tree/v1.1.0#test-results-and-limits).
