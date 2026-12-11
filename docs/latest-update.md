---
title: Latest Update 
icon: material/update
---

# :material-update: Latest Update (12-10)

Maps now load from the **Steam Workshop**{ .tc-orange }. This needs s&box 26.12.09 or newer. The 12-8 rules changes are [further down](#12-8-rules-and-the-rules-tab).

## Maps Load From the Workshop

- A map's **Workshop ID** is the number at the end of its `steamcommunity.com/sharedfiles/filedetails/?id=...` link.
- **Maps that were only uploaded to sbox.game, and never to the Workshop, can't be loaded any more,**{ .tc-red } on any server. Their authors need to publish them to the Workshop.
- Official maps still work by their old name (`thieves.clue` and so on). For other maps, use the Workshop ID wherever you name one.
- **If a map can't load, the game handles it.**{ .tc-green } Nobody is disconnected: everyone stays on the current map, chat says why, and players get a fresh vote without it.
- **Find maps on the Workshop, not sbox.game.**{ .tc-orange } New maps have no sbox.game name at all. The map lists, **Manage Custom Maps** and **Choose Next Map** now take Workshop links or IDs; the map browser's **Browse Workshop** button opens the Workshop's map listing.

### Dedicated Servers

- [ ] **Starting map:**{ .tc-orange } use a Workshop ID (e.g. `3819069313` for Innocent Hotel) or an official map name (`thieves.innocent_hotel`). No new launch arguments are needed. If the starting map can't load, the server starts on Innocent Hotel instead and logs `[maploader] map_load_failed ...`. See [Starting Map](hosting/maps-and-voting.md#starting-map).
- [ ] **Move your AlwaysInclude/NeverShow lists to Workshop IDs.**{ .tc-orange } Both lists take Workshop IDs or links now. `org.map` names already there keep working only if the map is on the Workshop; the rest are dropped from votes and logged as `[MapCatalog] listed_map_dropped ...` with the reason. See [Map Lists](hosting/maps-and-voting.md#map-lists).

A map that can't load isn't offered again for the rest of the session. If the same one keeps coming up, it's usually an old AlwaysInclude entry: swap it for a Workshop ID or remove it.

If you change maps from the server console, use `changelevel` (it takes a Workshop ID or a map name). `maps.ids` lists the official maps with their Workshop IDs. See [Map and Vote Commands](hosting/maps-and-voting.md#map-and-vote-commands).

The Workshop IDs of every official map, and what each error message means, are on [Maps and Voting](hosting/maps-and-voting.md#workshop-maps).

---

## 12-8: Rules and the Rules Tab

This update changes where dedicated servers keep their rules and adds a way to edit them in-game. *If you ran a server prior to 12/8, read the upgrade checklist below*{ .tc-orange }. 

[Lobby hosting notes here](#lobby-hosts).

### Upgrade Checklist

For existing dedicated servers:

- [ ] **Update and boot once.**{ .tc-orange } If you had a map pool in `server_settings.json`, the server log shows it was moved to `ttt_mapvote_pool`. Nothing else to do for that.
- [ ] **Remove any `+ttt_...` rule arguments from your launch line, if you had any.**{ .tc-orange } They override saved rules on every boot and will undo changes made from the console or the Rules tab. Keep the launch line for engine arguments only.
- [ ] **Make yourself Owner if you aren't already:**{ .tc-orange } run `ttt_addowner <your SteamID64>` in the server console, then join and open **Mod Menu → Rules** to make sure you see the settings there.

### What Changed For Dedicated Servers

#### **New: Rules tab in the Mod Menu**{ .tc-green }

Owners can now change rules live from **Pause Menu → Mod Menu → Rules**{ .tc-green }. Changes made there are saved to `game.json` the same way console changes are. Admins and Moderators don't see it by default. See [Rules Tab](hosting/rules.md#rules-tab).

![Mod Menu Rules tab](hosting/img/rules.png){ .img-frame loading=lazy }

#### Rules are saved automatically

Set a rule by modifying it in the menu and clicking Apply or by typing it in the server console, e.g. `ttt_mapvote_option_count 12`. Every `ttt_*` rule is **saved by the engine and reloads on every restart**{ .tc-green }.

Rules are stored in `<server install>/config/convar/game.json`. See [Where Rules Are Saved](hosting/server-setup.md#where-rules-are-saved) for the file format and the catches:

- Only hand-edit `game.json` while the server is **stopped**{ .tc-red }, and only in the engine's format. A plain `{ "ttt_mapvote_option_count": 12 }` makes the engine treat the file as empty and overwrite it.
- The engine writes `game.json` on a 60 second timer or on a clean shutdown. Hard-killing the process right after a change can lose it.
- Several servers running from the same install share one `game.json`, so they share rules. Use separate installs for servers that need different rules.

#### Map pool moved to a ConVar

`ttt_mapvote_pool` is now the only place the map pool is set. `server_settings.json` no longer has `MapVote.Pool`; existing values are moved into the ConVar automatically on first boot. `t.server.mapvote.pool.set` still works but is **deprecated**{ .tc-orange }.

Map vote rules (`ttt_mapvote_option_count`, `ttt_mapvote_pool`, `ttt_mapvote_filter_by_players`, `ttt_mapvote_show_tags`) now apply to the next vote on the current map, with no map change needed.

#### Where everything lives now

| What | File | How to change it |
| --- | --- | --- |
| Rules (every `ttt_*` rule) | `<server install>/config/convar/game.json` | Server console or the Rules tab |
| Max players, privacy, AlwaysInclude/NeverShow map lists | `<server install>/data/thieves/terrortown/server_settings.json` | `t.server.*` commands |
| Staff (Owner/Admin/Moderator) | `<server install>/data/thieves/terrortown/roles.json` | `ttt_addowner` / `ttt_addadmin` / `ttt_addmod <SteamID64>` (and `ttt_remove*`) in the server console, or the Mod Menu Ranks tab |

### Rule Changes

These apply to lobbies and dedicated servers alike. Full details are in [Host Settings and ConVars](hosting/rules.md#host-settings).

- **New rules:**{ .tc-green } Post-Round Deathmatch, Minigames, Ragdoll Pinning, Innocent Ragdoll Pinning, Spectator Deathmatch, Pain Pills, Defibrillator, Bass Cannon, Binoculars: DNA Scan, Visualizer: Death Ping, Decoy: Always Show Placer's Ping, and Teleporter: Freeze While Dialing.
- **Cosmetics rules merged:**{ .tc-orange } `ttt_allow_player_cosmetics` and `ttt_allow_player_full_body_cosmetics` are gone. `ttt_player_cosmetics` (on by default) is the only cosmetics rule. If you set the old ones, set the new one.
- **New defaults:**{ .tc-yellow } Scaled Weapon Spawns is now off by default, and its values changed (Minimum Random Weapons `60`, Weapons Per Player `8`, Primary Weapon Ratio `0.7`). Auto-AFK now waits 6 minutes instead of 2.5.

### Lobby Hosts

- Lobby Rules tabs are now **Time, Roles, Gameplay, Items, Weapon Spawns, Karma, Spectator** and **Map Vote**. "Loot" is now "Weapon Spawns".
- The **Save Rules** button is gone. Presets are managed from the preset bar, and **Save Rules & Start Game** always applies and remembers your rules. See [Lobby Rule Presets](hosting/rules.md#changing-rules).
- You can change rules mid-game from **Mod Menu → Rules**. Changes carry into your next Create Lobby.
- Cheats: type `sv_cheats 1` in the console for host-only cheats like noclip. Stats, achievements and unlocks don't count for the rest of the map. See [Cheats](hosting/moderation.md#cheats).
