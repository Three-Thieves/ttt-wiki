---
title: Maps and Voting
icon: material/map-check
---

# :material-map-check: Maps and Voting

How the map vote picks its options, how to add or block specific maps, and the commands and Mod Menu tools for changing maps. Map vote rules (option count, RTV, tags, player count filter) are listed in [Rules → Map Vote](rules.md#map-vote).

## Map Pools

Map votes draw their options from one or more source pools, set with `ttt_mapvote_pool` from the server console (or **Lobby Rules → Map Vote** in a lobby):

```text
ttt_mapvote_pool Official;Verified
```

| Pool | Meaning |
| --- | --- |
| `Official` | Maps made by, for, or directly maintained by the TTT team. |
| `Verified` | Community maps reviewed and sanctioned for TTT. |
| `AllCompatible` | All discovered map packages that target TTT. |

Combine pools with semicolons, commas, plus signs, or newlines, e.g. `Official;Verified;AllCompatible`. `All` and `Any` are accepted shortcuts for all currently playable source pools. Set it to an empty string if you only want maps from `AlwaysInclude`.

Map vote changes apply to the next vote on the current map; no map change is needed.

*TTT has a blacklist of a few maps that are known to be broken, cause the game to crash, and generally have been untouched for 2+ years (from the Entity days). If your map is not playable, it may be on this list- if you've updated it and know it to be working, reach out to us on discord!*

## Map Lists

Two lists of specific maps sit on top of the pools. On a dedicated server they live in `server_settings.json` and are changed with the [`t.server.mapvote.*` commands](#map-and-vote-commands):

```json
"MapVote": {
  "AlwaysInclude": "thieves.dolls;throwupproducs.islandtropical",
  "NeverShow": "doltcollective.badmapihate"
}
```

| List | What it does |
| --- | --- |
| `AlwaysInclude` | Adds maps to the eligible vote candidates, even from outside the selected pools. They are not guaranteed or pinned to every ballot. Called **Custom Maps** on the Create Lobby screen. |
| `NeverShow` | Server-owner exclusion list. These maps never appear in generated votes, and it wins over the selected pools. |

Adding a map to one list removes it from the other. Separate map idents with semicolons, commas, or newlines; duplicates are ignored. If a pool or list produces no valid maps, the vote falls back as safely as it can instead of showing blocked or invalid entries.

???+ warning "Other maps"
    Any maps that aren't targeting the game (e.g. `facepunch.flatgrass`) must be added manually to `AlwaysInclude`. We'd add it as a pool, but it'd take 2 full minutes just to load the map vote or browser, because we'd have to check every map on s&box to do so. If a map like this has no weapon or pickup spawns, TTT will attempt to [generate weapon placements automatically](../mapping/basics/spawns.md#weapon-spawns).

## Starting Map

On a dedicated server, the map after the game ident in the launch line (`+game thieves.terrortown thieves.rooftops`) is the startup map, and the server returns to it when empty (see [Empty Server Reset](server-setup.md#empty-server-reset)).

???+ info "In lobbies"
    The map preview on the Create Lobby screen picks only the map the lobby launches on. The filters in that browser don't change the vote pools; those are under **Lobby Rules → Map Vote**, where **Manage Custom Maps** edits the `AlwaysInclude` list (as `org.map` or an `https://sbox.game/org/map` link).

    Rule presets save the custom map list but not the starting map. Creating or updating a preset, or starting a lobby, adds the current starting map to the custom list.

## Map and Vote Commands

<div class="host-settings-table host-command-table" markdown>

| Command | Description |
| --- | --- |
| <span class="host-setting-title">Rock The Vote</span><code>rtv</code> | Starts a Rock the Vote map-change vote if `ttt_rtv_enabled` is true. Players can also type `/rtv` or `!rtv` in chat. |
| <span class="host-setting-title">Votekick</span><code>votekick PLAYER</code> | Queues a public votekick. Players can also type `/votekick` or `!votekick` in chat. |
| <span class="host-setting-title">Force Map Vote</span><code>ttt_forcemapvote</code> | Admin/host command that starts or schedules the map-vote flow. It is not blocked by `ttt_rtv_enabled`. |
| <span class="host-setting-title">Change Level</span><code>changelevel MAPIDENT</code> | Host-console command that changes to a map ident. Use carefully during live operation. |
| <span class="host-setting-title">Map</span><code>map MAPIDENT</code> | Alias for `changelevel`. |
| <span class="host-setting-title">Scene</span><code>scene SCENEFILE</code> | Host-console scene change command for scene files. Use map idents for normal server operation. |
| <span class="host-setting-title">Official Maps</span><code>t.maps.official</code> | Dedicated-server-console-only command that prints the official map source list. |
| <span class="host-setting-title">Verified Maps</span><code>t.maps.verified</code> | Dedicated-server-console-only command that prints the verified map source list. |
| <span class="host-setting-title">Compatible Maps</span><code>t.maps.compatible</code> | Dedicated-server-console-only command that discovers and prints compatible unverified map packages. This can take longer than the static source-list commands. |
| <span class="host-setting-title">Print Map Vote Settings</span><code>t.server.mapvote.print</code> | Dedicated-server-console-only command that prints the current map pool and the AlwaysInclude/NeverShow lists. |
| <span class="host-setting-title">Add AlwaysInclude</span><code>t.server.mapvote.alwaysinclude.add org.map</code> | Adds a map ident to `MapVote.AlwaysInclude`. |
| <span class="host-setting-title">Remove AlwaysInclude</span><code>t.server.mapvote.alwaysinclude.remove org.map</code> | Removes a map ident from `MapVote.AlwaysInclude`. |
| <span class="host-setting-title">Add NeverShow</span><code>t.server.mapvote.nevershow.add org.map</code> | Adds a map ident to `MapVote.NeverShow`. |
| <span class="host-setting-title">Remove NeverShow</span><code>t.server.mapvote.nevershow.remove org.map</code> | Removes a map ident from `MapVote.NeverShow`. |
| <span class="host-setting-title">Set Map Vote Pool (deprecated)</span><code>t.server.mapvote.pool.set Official,Verified</code> | Still works, but now just sets `ttt_mapvote_pool`. Use `ttt_mapvote_pool` directly instead. |

</div>

The `t.server.mapvote.*` list commands write `server_settings.json`, apply to the next generated map vote, and reject changes while a map vote is already active.

`t.maps.compatible` can take a little time because it discovers compatible packages. When `AllCompatible` is enabled for map votes, the server prewarms that discovery after settings apply and reuses the cached list for later votes.

## Mod Menu Map Tools

Admins and hosts can find these under **Mod Menu → Tools → Map Tools**.

| Tool | Permission | What it does |
| --- | --- | --- |
| **Force Map Vote** | `voting.force_mapvote` | Starts the normal map-vote flow immediately while waiting for players, or schedules it for the end of the current round. It is not blocked by `ttt_rtv_enabled`. |
| **Choose Next Map** | `maps.change` | Opens the map browser and schedules a specific map for **End of Round** or **End of Map**. This bypasses the normal vote. |

**Choose Next Map** accepts the normal browser selections, maps already in the custom rotation, a package ident such as `org.map`, or an `https://sbox.game/org/map` link. Scheduling, replacing, cancelling, and completing a direct change are announced in chat.

???+ note "Timing"
    **End of Round** changes happen immediately if the game is waiting for players or otherwise has no active round to finish. During an active round, the change waits for that round to end.

    **End of Map** keeps the normal round limit and replaces the map vote that would usually happen when the map ends.

There is no console-command equivalent for scheduling these two direct-change timings. The host-console `changelevel MAPIDENT` command remains an immediate map change.

