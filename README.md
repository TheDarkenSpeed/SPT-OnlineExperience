# SPT Online Experience

Miss getting one-tapped five seconds into a raid? This BepInEx plugin simulates a sudden fatal headshot in solo PMC raids.

**[Download OnlineExperience-0.1.1-SPT5.zip](https://github.com/TheDarkenSpeed/SPT-OnlineExperience/raw/v0.1.1/OnlineExperience-0.1.1-SPT5.zip)** · Tested on SPT 5.0.1 with BepInXDX 6 IL2CPP. Fika is unsupported.

## Install

1. Close the client. Remove any older OnlineExperience.dll.
2. Extract the ZIP's BepInEx folder into the SPT root. Check for `BepInEx/plugins/OnlineExperience.dll`.
3. Open F12 → SPT Online Experience with Configuration Manager or edit `BepInEx/config/stepin.onlineexperience.cfg` with the client closed after first launch.

**Dry run is on by default for new installs.** Check your settings before entering a raid. Turn Dry run off to enable lethal hits and normal gear loss.

## Settings

| Option | Default | Effect |
|---|---|---|
| Enabled | On | Turning it off cancels a pending hit |
| Dry run | On | Logs the event in BepInEx/LogOutput.log without damage |
| Spawn chance | 2% | Hit at 5 seconds |
| Raid chance | 5% | Hit at a random time within the window |
| Earliest second | 120 | Start of the random window |
| Latest second | 1200 | End of the random window |

One roll per raid. Spawn takes priority and the total is capped at 100%. At defaults, 93% of raids have no event. Extracting before the scheduled hit avoids it.

## Version 0.1.1

Replaces the incompatible 0.1.0 loader. Both the five-second spawn scenario and a random hit between 30 and 60 seconds were tested in-game. The health screen showed a gunshot wound to the head. There is no simulated attacker name or ammunition entry. The exact eye hit label remains unverified.

[Инструкция на русском](README.txt)
