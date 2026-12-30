## Faster ship naming at the end of the day

Download **setup.exe** below. Requires the exact Steam build of Hearts of Iron IV **1.20.2.1 (0f3f)**, Windows x64, .NET Framework 4.8 and AVX2. This experimental single-player installer and the modified game copy are unsigned. Keep security protections enabled. The package contains no game executable or saves.

**Upgrading from 1.0.0** — Close the game and launcher. Disable the optional AI mod if enabled. Remove the old version with [its original setup.exe](https://github.com/swissvodkagaming/BetterHOI4Engine/releases/download/v1.0.0/setup.exe) before installing this one.

1. Run setup, choose **Check build**, then **Install**. The AI component is optional.
2. Start Steam and open the **BetterHOI4Engine** shortcut. Test with a duplicate manual save.
3. Keep the installer for removal. Use Steam Play for the original engine.

This update speeds up searches for available numbered ship names. In a five-day stress test with accelerated ship production, the median daily worst interface response dropped from 1,162 ms to 107 ms. Both runs ended with 50,164 ships. Ordinary production showed little change. Other slowdowns remain. There are no new unit limits or graphics changes.

See the [test details and limitations](https://github.com/swissvodkagaming/BetterHOI4Engine/tree/v1.0.1#test-results-and-limits). Compare the SHA-256 of setup.exe with the attached SHA256SUMS file.
