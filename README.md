# SPT Online Experience

Miss getting one-tapped five seconds into a raid? This joke mod gives your solo PMC a chance to die to a fictional shooter. The raid summary shows the nickname and Head, Eyes. The treatment screen shows the ammunition.

**[Download 0.2.0 for SPT 5.0.1](https://github.com/TheDarkenSpeed/SPT-OnlineExperience/raw/v0.2.0/OnlineExperience-0.2.0-SPT5.zip)** · [Changelog](CHANGELOG.md) · [По-русски](README.txt)

## Install or upgrade

1. Close the client. Extract the BepInEx folder from the linked ZIP into your SPT root.
2. Replace the previous DLL. Keep only one copy at `BepInEx/plugins/OnlineExperience.dll`.
3. Open F12 → SPT Online Experience with Configuration Manager. Alternatively, close the client after first launch and edit `BepInEx/config/stepin.onlineexperience.cfg`.

**Dry run is on for new installs. Disabling it enables lethal damage and normal gear loss.** Upgrades preserve existing settings. If you used a test build, check your chances before entering a raid.

## Settings

| Setting | Default | Effect |
|---|---|---|
| Enabled | On | Turning it off cancels the pending shot |
| Dry run | On | Only log the event in BepInEx/LogOutput.log |
| Spawn chance | 2% | Hit at five seconds |
| Raid chance | 5% | Hit at a random time within the window |
| Earliest second | 120 | Window start |
| Latest second | 1200 | Window end |
| Nickname | Random | 24 aliases or a custom name of 3–15 ASCII letters, digits, underscores or hyphens |
| Ammo | Random | M61, M993, M995, SSA AP or Igolnik |

Each raid rolls once. Spawn takes priority and the combined chance is capped at 100%. At defaults, 93% of raids have no event. Extract before a scheduled hit and it never happens. Invalid shooter settings fall back to random selection.

Solo PMC only. Fika is unsupported. The plugin applies damage directly, so there is no physical shooter to find, inspect or report. To uninstall, close the client and remove the DLL.
