---
title: Rules
icon: material/tune
---

# :material-tune: Rules

Every rule a host can change, with its ConVar, default and range. Lobby hosts set these in **Create Lobby → Lobby Rules**; dedicated server owners use the in-game Rules tab or the server console. They're the same ConVars either way.

## Changing Rules

| Where | Who | Notes |
| --- | --- | --- |
| **Create Lobby → Lobby Rules** | Lobby hosts | Set before starting a lobby. Remembered for your next lobby, and can be saved as presets. |
| **Pause Menu → Mod Menu → Rules** | Owners and lobby hosts | Change rules while the game is running. See [Rules Tab](#rules-tab). |
| **Server console** | Dedicated server operators | Type the rule and its value, e.g. `ttt_mapvote_option_count 12`. Saved automatically; see [Where Rules Are Saved](server-setup.md#where-rules-are-saved). |

???+ tip "Changing current settings"
    Server Owners can edit their rules from **Mod Menu → Rules**. See [Rules Tab](#rules-tab) for details.

    On a dedicated server, [make yourself Owner](moderation.md#making-yourself-owner) once from the server console with `rank.set <your SteamID64> owner`. Lobby hosts can always use it.
    <div class="media-row">
        <img alt="rules" class="img-frame" loading="lazy" src="../img/rules.png" />
    </div>

??? tip "Viewing current settings"
    Players can view every setting the host changed from its default in the pause menu by clicking **Lobby Info** (or **Server Info**, if on a dedicated server). Shop items the host turned off show as **Removed from shop**.
    <div class="media-row">
        <img alt="lobbyinfo" class="img-frame" loading="lazy" src="../img/lobbyinfo.png" />
    </div>

### Rules Tab

**Pause Menu → Mod Menu → Rules** lets you change rules while the game is running.

- Only Owners and the lobby host can see it. On a dedicated server, [make yourself Owner](moderation.md#making-yourself-owner) once from the server console.
- The Rules tab holds the gameplay rules. The [Map Vote](#map-vote) rules are under **Mod Menu → Maps**, and the [Moderation](#moderation) settings are under **Mod Menu → Settings**. Both work the same way as the Rules tab.
- It opens on **Changed**, which lists every rule that differs from its default. Use the category chips or search by name or ConVar to find others.
- Change the controls, then click **Apply**. Rules marked **Next round** wait until the next round starts; rules marked **Applies now** take effect right away. Changes are announced in chat, as set by [Public Echo](#moderation).
- Each row shows its console command. Click it to copy.
- In a lobby, changes carry into your next Create Lobby. On a dedicated server, changes are saved to `game.json` the same way console changes are.

!!! note "Not in the Rules tab"
    Max players, lobby privacy, and the AlwaysInclude/NeverShow map lists are not rules. They live in `server_settings.json`; see [Server Setup](server-setup.md#server_settingsjson) and [Maps and Voting](maps-and-voting.md#map-lists).

???+ info "Lobby rule presets"
    The preset bar at the top of **Lobby Rules** manages saved rule sets:

    - Built-in presets show a lock and can't be overwritten. Save your changes as a new preset instead.
    - With one of your own presets selected, you can **Delete** it, **Update Preset**, or **Save As New**.
    - Changed rules are marked in orange, with a count on each tab. **Undo Tab** undoes every change on the current tab, and **Revert to Preset** undoes them all.
    - Rules that aren't the game's default show a small **Default** tag with the normal value.
    - **Save Rules & Start Game** always applies your rules and remembers them for next time, without needing to save a preset.

!!! info "Not host-settable"
    `ttt_min_player_count` and `ttt_prepare_duration_seconds` are intentionally not saved or settable by hosts.

---
## Host Settings

The sections below follow the tabs in **Lobby Rules**.

### :material-timer-lock: When do changes apply?

| Applies | Meaning |
| --- | --- |
| Live | The running game applies the change immediately. |
| Next round | The value changes once the next round starts. |
| Next vote | The next map vote uses the new value. No map change needed. |

---
### :material-clock: Time

<div class="host-settings-table host-command-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Haste Mode</span><code>ttt_haste_mode</code> | `True` | `True` / `False` | Next round | Enables haste mode. The public timer starts shorter and hidden time is added as players die. |
| <span class="host-setting-title">Haste Start Time</span><code>ttt_haste_starting_minutes</code> | `5` | `1` to `30` | Next round | Public round timer duration in minutes before haste overtime starts. |
| <span class="host-setting-title">Haste Time Per Death</span><code>ttt_haste_minutes_per_death</code> | `0.5` | `0` to `5` | Next round | Time added to the hidden round limit each time a player dies. The menu shows this in seconds, but the ConVar is in **minutes**: `0.5` is 30 seconds. |
| <span class="host-setting-title">Max Rounds</span><code>ttt_max_rounds</code> | `6` | `1` to `20` | Next round | Number of rounds before the match ends and a map vote begins. |
| <span class="host-setting-title">Round Time</span><code>ttt_round_time_minutes</code> | `5` | `5` to `60` | Next round | Round duration in minutes when haste mode is off. |

</div>

---
### :material-account: Roles

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Traitor Percentage</span><code>ttt_traitor_pct</code> | `0.25` | `0.05` to `1` | Next round | Fraction of round players assigned as traitors. |
| <span class="host-setting-title">Max Traitors</span><code>ttt_traitor_max</code> | `32` | `1` to `64` | Next round | Maximum number of traitors that can be assigned. |
| <span class="host-setting-title">Detective Percentage</span><code>ttt_detective_pct</code> | `0.13` | `0` to `1` | Next round | Fraction of round players assigned as detectives. No detectives are picked below Detective Min Players. |
| <span class="host-setting-title">Max Detectives</span><code>ttt_detective_max</code> | `32` | `0` to `64` | Next round | Maximum number of detectives that can be assigned. |
| <span class="host-setting-title">Detective Min Players</span><code>ttt_detective_min_players</code> | `8` | `0` to `64` | Next round | Minimum round player count before any detectives are assigned. Set to `0` to always allow them. |

</div>

---
### :material-gamepad-variant: Gameplay

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Post-Round Deathmatch</span><code>ttt_postround_dm</code> | `True` | `True` / `False` | Live | Lets players keep fighting after a team wins, until the next round or map loads. |
| <span class="host-setting-title">Minigames</span><code>ttt_minigames_enabled</code> | `True` | `True` / `False` | Live | Lets players play minigames placed in maps, like ping pong. Players stay shootable while they play. |
| <span class="host-setting-title">Ragdoll Pinning</span><code>ttt_ragdoll_pinning</code> | `True` | `True` / `False` | Live | Lets traitors pin bodies to walls with the magneto stick. |
| <span class="host-setting-title">Innocent Ragdoll Pinning</span><code>ttt_ragdoll_pinning_innocents</code> | `False` | `True` / `False` | Live | Also lets innocents and detectives pin bodies. Only matters when `ttt_ragdoll_pinning` is on. |
| <span class="host-setting-title">Proximity Voice</span><code>ttt_proximity_voice_enabled</code> | `False` | `True` / `False` | Live | Uses distance-limited voice for normal alive-player voice. Team voice and dead/alive filtering are separate. |
| <span class="host-setting-title">Proximity Voice Range</span><code>ttt_proximity_voice_range</code> | `800` | `200` to `5000` | Live | Voice range in world units when proximity voice is enabled. |
| <span class="host-setting-title">Player Cosmetics</span><code>ttt_player_cosmetics</code> | `True` | `True` / `False` | Next round | Players wear their own s&box avatar. When off, everyone is dressed in the default terrorist outfits. Changing it while waiting for players applies right away. |
| <span class="host-setting-title">Bunny Hopping</span><code>bhop</code> | `False` | `True` / `False` | Live | Allows players to chain well-timed jumps on landing to build momentum. |
| <span class="host-setting-title">Auto Bunny Hop</span><code>bhop_auto</code> | `True` | `True` / `False` | Live | Allows holding jump to keep jumping while bunny hopping is enabled. Only matters when `bhop` is enabled. |

</div>

!!! note "Cosmetics rules were merged"
    The old `ttt_allow_player_cosmetics` and `ttt_allow_player_full_body_cosmetics` rules no longer exist. `ttt_player_cosmetics` is the only cosmetics rule, and saved lobby rules don't carry the old values over.

---
### :material-package-variant: Items

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Pain Pills</span><code>ttt_painpills_enabled</code> | `True` | `True` / `False` | Live | Sells pain pills in the traitor shop. |
| <span class="host-setting-title">Defibrillator</span><code>ttt_defib_enabled</code> | `True` | `True` / `False` | Live | Sells the defibrillator in the traitor shop. |
| <span class="host-setting-title">Bass Cannon</span><code>ttt_basscannon_enabled</code> | `True` | `True` / `False` | Live | Sells the bass cannon in the shop. |
| <span class="host-setting-title">Binoculars: DNA Scan</span><code>ttt_binoculars_dna_scan</code> | `True` | `True` / `False` | Live | Lets binoculars collect DNA from a distance by holding right click. |
| <span class="host-setting-title">Visualizer: Death Ping</span><code>ttt_visualizer_ping</code> | `True` | `True` / `False` | Live | Lets the visualizer ping where a body died by right clicking it. |
| <span class="host-setting-title">Decoy: Always Show Placer's Ping</span><code>ttt_decoy_give_placer_ping</code> | `False` | `True` / `False` | Live | A placed decoy always leaves its placer's radar ping on. When off, the placer can hide it by right clicking the decoy before placing it. |
| <span class="host-setting-title">Teleporter: Freeze While Dialing</span><code>ttt_teleporter_freeze</code> | `False` | `True` / `False` | Live | Stops the player from moving during the teleporter's 2 second wind-up. |

</div>

---
### :material-crosshairs-gps: Weapon Spawns

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Scaled Weapon Spawns</span><code>t.pickup.random_weapon_budget</code> | `False` | `True` / `False` | Next round | Scales random map weapon spawns by eligible player count. Only affects random weapon spawns. |
| <span class="host-setting-title">Minimum Random Weapons</span><code>t.pickup.random_weapon_budget_min</code> | `60` | `0` to `200` | Next round | Minimum random map weapons to spawn before player-count scaling. |
| <span class="host-setting-title">Weapons Per Player</span><code>t.pickup.random_weapon_budget_per_player</code> | `8` | `0` to `8` | Next round | Random map weapon target added per eligible player. |
| <span class="host-setting-title">Primary Weapon Ratio</span><code class="host-convar-wrap">t.pickup.random_weapon_budget_primary_fraction</code> | `0.7` | `0` to `1` | Next round | Preferred share of budgeted random weapons that should be primaries. |

</div>

The last three settings only matter when **Scaled Weapon Spawns** is on.

---
### :material-scale-unbalanced: Karma

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Karma</span><code>ttt_karma</code> | `False` | `True` / `False` | Next round | Enables karma penalties, rewards, and low-karma damage scaling. |
| <span class="host-setting-title">Auto-kick</span><code>ttt_karma_low_autokick</code> | `True` | `True` / `False` | Next round | Kicks players below the Auto-Kick Threshold at round end. A second karma kick on the same server is a 30-minute ban. Staff and the host are never kicked. |
| <span class="host-setting-title">Auto-Kick Threshold</span><code>ttt_karma_kick_threshold</code> | `450` | `0` to `1100` | Next round | Karma value below which low-karma auto-kick applies. |
| <span class="host-setting-title">Starting Karma</span><code>ttt_karma_starting</code> | `1000` | `0` to `1100` | Next round | Karma assigned to newly joined players. |
| <span class="host-setting-title">Damage Threshold</span><code>ttt_karma_damage_threshold</code> | `800` | `0` to `1100` | Next round | Karma value below which outgoing damage is reduced. |
| <span class="host-setting-title">Teamkill Penalty</span><code>ttt_karma_kill_penalty</code> | `60` | `0` to `200` | Next round | Karma lost for killing a teammate, on top of the damage dealt. Scales with the victim's karma: this much for a teammate at 1000. |
| <span class="host-setting-title">Round Recovery</span><code>ttt_karma_round_increment</code> | `15` | `0` to `100` | Next round | Karma restored at round end when the player teamkilled nobody. |
| <span class="host-setting-title">Teamkill Recovery</span><code>ttt_karma_round_heal_on_teamkill</code> | `10` | `0` to `100` | Next round | Karma restored at round end when the player killed a teammate. |
| <span class="host-setting-title">Enemy Kill Bonus</span><code>ttt_karma_enemybonus</code> | `10` | `0` to `100` | Next round | Karma awarded for killing an enemy role. Dedicated console and Rules tab only; not in Lobby Rules. |

</div>

???+ info "How karma carries over"
    - A player's karma is kept when they leave and rejoin, and through map changes. Karma recovers slowly while they're away, but never above Starting Karma.
    - A player kicked for low karma rejoins at 800 karma (with the default settings). A second karma kick is a 30-minute ban. Staff can lift it from **Mod Menu → Players** like any other ban.
    - On a dedicated server, karma resets when the server restarts. In a lobby, it resets with each new lobby.
    - Karma kicks and bans show in the [Audit Log](moderation.md#audit-log).

---
### :material-eye-minus-outline: Spectator

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Spectator Deathmatch</span><code>ttt_specdm_enabled</code> | `True` | `True` / `False` | Live | Lets dead players fight each other as ghosts until the round ends. Only players in it can see or hear them. |
| <span class="host-setting-title">Prop Possession</span><code>ttt_spectator_prop_possession_enabled</code> | `True` | `True` / `False` | Live | Allows spectators to possess and push props while in freecam. |

</div>

---
### :material-map-check: Map Vote

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Rock the Vote</span><code>ttt_rtv_enabled</code> | `True` | `True` / `False` | Live | Allows players to start Rock the Vote map-change votes. Votekick and admin-forced map votes are unaffected. |
| <span class="host-setting-title">Vote Options</span><code>ttt_mapvote_option_count</code> | `10` | `1` to `12` | Next vote | Maximum number of maps shown in a map vote. |
| <span class="host-setting-title">Map Pools</span><code>ttt_mapvote_pool</code> | `Official;Verified` | [Pools](maps-and-voting.md#map-pools) | Next vote | Map source pools used for generated map vote options. This is the only place the map pool is set. |
| <span class="host-setting-title">Custom Maps</span><code>MapVote.AlwaysInclude</code> | empty | Workshop IDs or links | Next vote | Workshop maps added to the eligible vote candidates. This is a lobby setting and `server_settings.json` field, not a ConVar. |
| <span class="host-setting-title">Player Count Filter</span><code>ttt_mapvote_filter_by_players</code> | `False` | `True` / `False` | Next vote | Prefers pool maps whose authored size range fits the current lobby size. Explicit custom maps remain eligible. |
| <span class="host-setting-title">Show Map Tags</span><code>ttt_mapvote_show_tags</code> | `True` | `True` / `False` | Next vote | Shows approved map package tags on map vote cards. |

</div>

In-game, Owners change these from **Mod Menu → Maps**, except **Custom Maps**. Pools, the AlwaysInclude/NeverShow lists and map commands are covered in [Maps and Voting](maps-and-voting.md).

---
### :material-magnify: Forensics

These are dedicated console and Rules tab only; they are not in Lobby Rules.

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Killer DNA Range</span><code>ttt_killer_dna_range</code> | `550` | `0` to `3000` | Next round | Maximum attacker distance that can leave DNA on a body. |
| <span class="host-setting-title">Killer DNA Base Time</span><code>ttt_killer_dna_basetime</code> | `100` | `0` to `600` | Next round | Starting DNA lifetime before distance-based decay is applied. |
| <span class="host-setting-title">Require Identified Body</span><code>ttt_killer_dna_require_identified_body</code> | `True` | `True` / `False` | Live | Requires a corpse to be identified before its DNA can be collected. |

</div>

!!!warning "We don't suggest changing Forensics values"
    These are still somewhat WIP and might cause unexpected behavior- you have been warned!

---
### :material-shield-account: Moderation

Owners change these in **Mod Menu → Settings** (or the server console). They aren't in Lobby Rules. See [Moderation](moderation.md) for what each one does in practice.

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Auto-AFK</span><code>ttt_auto_afk</code> | `True` | `True` / `False` | Live | Automatically marks idle alive players as AFK after 6 minutes of inactivity. |
| <span class="host-setting-title">Public Echo</span><code>moderation.echo</code> | `anonymous` | `off` / `anonymous` / `full` | Live | What everyone sees in chat when Staff act or change the Rules: nothing, an anonymous line, or one naming who did it (**Named** in the menu). Staff who can view the Audit Log always see the full line. See [Echo](moderation.md#echo). |
| <span class="host-setting-title">Require Reasons</span><code>moderation.reasons.required</code> | `auto` | `auto` / `on` / `off` | Live | Staff must give a Reason to kick, ban or warn. `auto` requires one on dedicated servers and not in lobbies. The host is never asked. |
| <span class="host-setting-title">Warning Length (days)</span><code>moderation.warn.days</code> | `30` | `0` to `365` | Live | How long a warning lasts when Staff don't choose a duration. `0` keeps warnings forever. |
| <span class="host-setting-title">Echo Warnings</span><code>moderation.warn.echo</code> | `False` | `True` / `False` | Live | Post warnings in public chat like other Actions. When off, only the warned player and Staff are told. |
| <span class="host-setting-title">Moderation Tools</span><code>moderation.tools</code> | `False` | `True` / `False` | Live | Lobbies only. Keeps finished rounds so Staff can open [Round Logs](moderation.md#round-logs) and see Report evidence. Dedicated servers always keep them. |
| <span class="host-setting-title">Reports</span><code>moderation.reports</code> | `auto` | `auto` / `on` / `off` | Live | Lets players report the player who killed them to Staff. `auto` turns Reports on for dedicated servers and off for lobbies. See [Reports](moderation.md#reports). |
| <span class="host-setting-title">Show Report Count to Living Staff</span><code>moderation.reports.living_count</code> | `False` | `True` / `False` | Live | Staff still alive in the round see how many Reports it has, never the Reports themselves. |
| <span class="host-setting-title">Round Log Retention</span><code>moderation.logs.retention</code> | `14` | `1` or higher | Live | Dedicated only, server console only. Days to keep the daily [Round Log](moderation.md#round-logs) files. |
| <span class="host-setting-title">Audit Log Retention</span><code>moderation.audit.retention</code> | `90` | `1` or higher | Live | Dedicated only, server console only. Days to keep the daily [Audit Log](moderation.md#audit-log) files. |

</div>

