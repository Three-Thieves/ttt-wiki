---
title: Server Setup
icon: material/server
---

# :material-server: Server Setup

Everything specific to running TTT on a dedicated server: the launch line, where settings are stored, and troubleshooting.

???+ warning "This page does not explain general s&box server hosting."
    Use these resources if the base server isn't set up:

    - [s&box Dedicated Servers](https://sbox.game/dev/doc/systems/networking-multiplayer/dedicated-servers/)
    - [How to make a s&box server](https://physgun.com/help/game-hosting/sbox/how-to-make-a-sbox-server/)

## Launch Basics

| Launch Arg | TTT Value |
| --- | --- |
| Game package ident | `thieves.terrortown` |
| Startup map | The map after the game ident in the native launch command: a Workshop ID or an official map name. See [Starting Map](maps-and-voting.md#starting-map). |
| Empty-server reset map | The startup map captured at boot. |

Typical dedicated launch shape:

`-headless +game thieves.terrortown thieves.rooftops +hostname "Test" +port 00000 +net_query_port 00000 +net_hide_address 0`

*Replace the ports, hostname, and map with your own values*. If the startup map can't load, the server starts on Innocent Hotel instead.

!!! warning "Keep TTT rules off the launch line"
    Launch arguments like `+ttt_max_rounds 8` override the saved value on **every** boot, which undoes any change made from the server console or the Rules tab. Set rules once from the server console instead; they're saved automatically. Keep the launch line for engine arguments only. See [Where Rules Are Saved](#where-rules-are-saved).

## Files

TTT currently uses these operator-facing files:

| What | File | How to change it |
| --- | --- | --- |
| Rules and [Moderation Settings](rules.md#moderation) (every `ttt_*` and `moderation.*` ConVar) | `<server install>/config/convar/game.json` | **Mod Menu → Rules** / **Mod Menu → Settings**, or the server console. |
| Max players, privacy, map AlwaysInclude/NeverShow lists, Server Owner | `<server install>/data/thieves/terrortown/server_settings.json` | `t.server.*` commands, or by hand while stopped. |
| Staff Ranks (Owner/Admin/Moderator) | `<server install>/data/thieves/terrortown/ranks.json` | **Mod Menu → Ranks**, or [`rank.set`](moderation.md#giving-ranks) in the server console. |
| Bans, warnings, gags and other Sanctions | `<server install>/data/thieves/terrortown/sanctions.json` | **Mod Menu → Players**, or [moderation commands](moderation.md#actions-and-commands). |
| Open Reports | `<server install>/data/thieves/terrortown/reports.json` | **Mod Menu → Reports**. |
| Reason Presets | `<server install>/data/thieves/terrortown/reasons.json` | **Mod Menu → Settings → Reason Presets**. |
| Audit Log, one file per day | `<server install>/data/thieves/terrortown/moderation/audit/` | Written automatically. See [Audit Log](moderation.md#audit-log). |
| Round Logs, one text file per day | `<server install>/data/thieves/terrortown/roundlogs/` | Written automatically. See [Round Logs](moderation.md#round-logs). |

!!! info "Old `roles.json` and `bans.json`"
    The first time the server boots after updating, `roles.json` is moved into `ranks.json` and `bans.json` into `sanctions.json`. The old files are renamed to `.migrated` (or `.failed` if they couldn't be read). Editing them after that does nothing.

## Where Rules Are Saved

Every `ttt_*` rule ConVar is saved by the engine and reloads on every restart. **Set a rule once in the server console and it stays set.** No launch arguments are needed.

The engine stores saved ConVars in `<server install>/config/convar/game.json`. Each value appears under a `convar.` key:

```json
"convar.ttt_mapvote_option_count": {
  "Value": "12",
  "Timeout": 0,
  "DeleteAt": 0
}
```

| In `game.json` | In server console |
| --- | --- |
| `convar.ttt_mapvote_option_count` | `ttt_mapvote_option_count 12` |

???+ warning "Things to know about `game.json`"
    - **Besides in-game menus like [Rules Tab](rules.md#rules-tab), running a command in the console is easiest and best.** Hand-editing `game.json` only works while the server is **stopped**, because the engine rewrites the file while it runs. Only edit `Value`, and keep the engine's format exactly. A plain `{ "ttt_mapvote_option_count": 12 }` is unreadable: the engine treats the whole file as empty and overwrites it.
    - **The engine writes `game.json` on a 60 second timer or on a clean shutdown.** After changing rules (console or Rules tab), shut down cleanly or wait about a minute before hard-killing the process, or the change may be lost.
    - **Launch arguments override saved values on every boot.** If you put `+ttt_...` rules on your launch line in the past, remove them, or console and Rules tab changes will be undone on each restart. Keep the launch line for engine arguments only.
    - **`game.json` is shared by everything on that install.** Several servers running from the same install share one `game.json`, so they share rules. Use separate installs for servers that need different rules. It's also shared by every s&box game on that install, so a generic name like `bhop` can be set by another game too.

!!! info "Not host-settable"
    `ttt_min_player_count` and `ttt_prepare_duration_seconds` are intentionally not saved or settable by hosts.

## `server_settings.json`

The game creates this file with active defaults the first time a dedicated server starts without one.

Current editable shape:

```json
{
  "SchemaVersion": 4,
  "OwnerSteamId": 0,
  "Lobby": {
    "MaxPlayers": 32,
    "Privacy": 0
  },
  "MapVote": {
    "AlwaysInclude": "",
    "NeverShow": ""
  }
}
```

| Field | Default | Description |
| --- | --- | --- |
| `SchemaVersion` | `4` | Generated by the game for migrations. Leave this alone. |
| `OwnerSteamId` | `0` | Your SteamID64. That account is made [Owner](moderation.md#making-yourself-owner) every time the server starts. `0` means none. |
| `Lobby.MaxPlayers` | `32` | Maximum player count for the lobby. The game supports up to 32. Keep this aligned with any external server-manager player limit. |
| `Lobby.Privacy` | `0` | Lobby privacy: `0` public, `1` private, `2` friends only. Public dedicated servers should use `0`. |
| `MapVote.AlwaysInclude` | empty | Extra maps (Workshop IDs) added to the eligible vote candidates. These are called **Custom Maps** in the lobby UI. See [Map Lists](maps-and-voting.md#map-lists). |
| `MapVote.NeverShow` | empty | Server-owner exclusions (Workshop IDs). These maps will not appear in generated map votes. |

!!! info "`MapVote.Pool` moved"
    The map pool is no longer in `server_settings.json`. It's set only by the `ttt_mapvote_pool` ConVar. If your file had a `MapVote.Pool` value, it's moved into the ConVar automatically on first boot after updating, and the server log says so.

!!! warning "Manual edits"
    Stop the server before editing JSON files by hand. A malformed JSON file can prevent settings from loading.

## Empty Server Reset

Dedicated servers return to their boot map after everyone leaves, so the next join starts on a clean baseline map. These ConVars control that behavior.

<div class="host-settings-table" markdown>

| Setting | Default | Range | Applies | Description |
| --- | --- | --- | --- | --- |
| <span class="host-setting-title">Empty Server Reset</span><code>t.dedicated.empty_reset</code> | `True` | `True` / `False` | Dedicated only | Reloads an empty dedicated server back to its boot map after everyone leaves. |
| <span class="host-setting-title">Empty Reset Delay</span><code>t.dedicated.empty_reset.delay</code> | `600` | `0` or higher | Dedicated only | Delay in seconds before the empty-server reset runs. |

</div>

## Troubleshooting

If settings are not applying:

- Remove any `+ttt_...` rule arguments from your launch line. They override saved rules on every boot.
- If rule changes vanish after a restart, the server was probably killed before `game.json` was written. Shut down cleanly, or wait about a minute after changing rules.
- If several servers run from the same install, they share one `game.json` and therefore the same rules. Use separate installs for servers that need different rules.
- Make sure `server_settings.json` is in the correct game ident's data folder.
- Only hand-edit JSON files while the server is stopped, and check that the JSON is valid. In `game.json`, edit only `Value`.
- Check the server console for `[server.settings]` messages.
- Check the server console for `[lobby.settings] applied` to confirm resolved lobby/rule settings.
- Check the server console for `[server.launch]` messages to confirm the native boot map.
- Check the server console for `[moderation]` messages if Ranks or bans didn't load. A healthy start logs `[moderation] event=core_started kind=Dedicated ranks=N sanctions=N`.
- If the server isn't on the map you expected, look for `[maploader] map_load_failed` in the log. The startup map couldn't load, so the server fell back to Innocent Hotel. See [Map Load Failures](maps-and-voting.md#map-load-failures).

Useful successful load message:

```text
[server.settings] loaded path=server_settings.json schema=4 lobby=True map_pool=Official;Verified always_include=0 never_show=0
```

Map pool migration message (first boot after updating, only if your file had a `MapVote.Pool`):

```text
[server.settings] moved MapVote.Pool from server_settings.json to the ttt_mapvote_pool ConVar (value=Official;Verified). Set it from the server console from now on.
```

Useful default/backfill messages:

```text
[server.settings] missing path=server_settings.json; created active defaults. Edit server_settings.json and restart the dedicated server to customize settings.
[server.settings] defaults_backfilled path=server_settings.json
```

Useful failure message:

```text
[server.settings] failed_to_load path=server_settings.json error=...
```

Useful launch message:

```text
[server.launch] boot_context game=thieves.terrortown boot_map=thieves.rooftops launch_map=thieves.rooftops source=GameNetworkManager.OnStart dedicated=True
```

## Setup Checklist

- Confirm that the server can boot a normal s&box dedicated instance before adding TTT-specific configuration.
- Use the TTT package ident: `thieves.terrortown`.
- Choose a startup map (a Workshop ID or an official map name) and keep it with the launch command. Keep `+ttt_...` rules off the launch line.
- Make yourself Owner from the server console (`rank.set <your SteamID64> owner`), or set `OwnerSteamId` in `server_settings.json`, so you can use the **Mod Menu** in-game.
- Review the [Moderation Settings](rules.md#moderation) under **Mod Menu → Settings**. Dedicated servers have Reports on and require Reasons for kicks, bans and warnings by default.
- Decide whether the server should run curated maps, verified community maps, compatible public maps, or a hand-picked list.
