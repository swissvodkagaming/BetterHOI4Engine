## Large naval battles at speed 5

Download **setup.exe** below. Requires the exact Steam build of Hearts of Iron IV **1.20.2.1 (0f3f)**, Windows x64, .NET Framework 4.8 and AVX2. This experimental single-player installer and modified game copy are unsigned. Keep security protections enabled. The download includes no game executable or saves.

**Upgrading** — Close HOI4 and the Paradox Launcher. Disable the optional AI mod if enabled. Remove the previous version with its own installer ([1.0.1](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.1/setup.exe) or [1.0.0](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.0/setup.exe)).

1. Run setup, choose **Check build**, then **Install**. AI changes are optional.
2. Start Steam and open the **BetterHOI4Engine** shortcut. Use a duplicate manual save.
3. Keep setup for removal. Use Steam Play for the original engine.

This version reduces repeated lookups in large naval battles, speeds up sorted modifier searches and checks blocks of entries during territory transfer cleanup. It keeps unit counts uncapped and leaves movement rules and graphics settings alone.

In one paired speed 5 test on a 1944 campaign, a day with heavy naval combat fell from 22.72 to 4.29 seconds. The longest measured interface pause during the four-day run fell from 770 to 153 ms. Ordinary days can still be slower. An 81-state annexation still paused for about 1.8 seconds.

See the [test results and limitations](https://github.com/swissvodkagaming/BetterHOI4Engine/tree/v1.0.2#test-results-and-limits). Compare the SHA-256 of setup.exe with the attached SHA256SUMS.
