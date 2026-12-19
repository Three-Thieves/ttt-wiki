---
title: Maps and Voting
icon: material/map-check
---

# :material-map-check: Maps and Voting

How maps load, how the map vote picks its options, how to add or block specific maps, and the commands and Mod Menu options for changing maps. Map vote rules (option count, RTV, tags, player count filter) are listed in [Rules → Map Vote](rules.md#map-vote).

## Workshop Maps

Since s&box 26.12.09, maps load from the **Steam Workshop**. A map's Workshop ID is the number at the end of its `steamcommunity.com/sharedfiles/filedetails/?id=...` link.

- Maps that were only uploaded to sbox.game, and never to the Workshop, **can't be loaded any more**, on any server. Their authors need to publish them to the Workshop.
- Official maps still work by their old name. For other maps, use the Workshop ID wherever you name one, such as the [starting map](#starting-map) or the [map lists](#map-lists).
- **Find maps on the [Steam Workshop](https://steamcommunity.com/workshop/browse/?appid=590830&requiredtags%5B%5D=Map), not sbox.game.** Maps published since the Workshop switch have no sbox.game page or `org.map` name at all: their Workshop ID is the only way to name them. The [map lists](#map-lists), **Manage Custom Maps** and **Choose Next Map** all take Workshop links or IDs.
- If a map can't load, the game handles it: nobody is disconnected, everyone stays on the current map, and players get a fresh vote without it. See [Map Load Failures](#map-load-failures).

??? info "Official maps and their Workshop IDs"
    | Map | Name | Workshop ID |
    | --- | --- | --- |
    | Innocent Hotel | `thieves.innocent_hotel` | `3819069313` |
    | Aesthetic | `thieves.aesthetic` | `3819077161` |
    | Community Bowling | `thieves.community_bowling` | `3819390047` |
    | Skyscraper | `thieves.skyscraper` | `3819085285` |
    | Rooftops | `thieves.rooftops` | `3819096507` |
    | Dolls | `thieves.dolls` | `3819606623` |
    | Dreamjacked | `thieves.dream` | `3819129225` |
    | White House | `thieves.whitehouse` | `3819073171` |
    | Marine Base | `thieves.marine_base_ttt` | `3819129941` |
    | Blockcraft | `thieves.blockcraftt5` | `3820543323` |
    | Cluedo | `thieves.ttt_cluedo` | `3819126915` |
    | Community Pool | `thieves.community_pool` | `3819122096` |
    | Q-ZAR | `thieves.lazertagg` | `3847398425` |
    | Rooftops (TTT) | `thieves.ttt_rooftops` | `3819548024` |
    | Peaceful Village | `thieves.kakariko` | `3847589745` |
    | Clue | `thieves.clue` | `3852692118` |
    | Nick's Desk | `thieves.nicks_desk` | `3853822970` |

    Verified community map (works by name too):

    | Map | Name | Workshop ID |
    | --- | --- | --- |
    | Teen Room | `luma.ttt_mc_teenroom` | `3819369387` |

    `maps.ids` in the server console prints this list, plus any map that failed to load this session.

## Map Pools

Map votes draw their options from one or more source pools, set with `ttt_mapvote_pool` from the server console (or **Lobby Rules → Map Vote** in a lobby):

```text
ttt_mapvote_pool Official;Verified
```

| Pool | Meaning |
| --- | --- |
| `Official` | Maps made by, for, or directly maintained by the TTT team. |
| `Verified` | Community maps reviewed and sanctioned for TTT. |
| `AllCompatible` | All discovered sbox.game map packages that target TTT and are on the Workshop. Maps that exist only on the Workshop aren't found here; add them to [`AlwaysInclude`](#map-lists). |

Combine pools with semicolons, commas, plus signs, or newlines, e.g. `Official;Verified;AllCompatible`. `All` and `Any` are accepted shortcuts for all currently playable source pools. Set it to an empty string if you only want maps from `AlwaysInclude`.

Map vote changes apply to the next vote on the current map; no map change is needed.

*TTT has a blacklist of a few maps that are known to be broken, cause the game to crash, and generally have been untouched for 2+ years (from the Entity days). If your map is not playable, it may be on this list- if you've updated it and know it to be working, reach out to us on discord!*

## Map Lists

Two lists of specific maps sit on top of the pools. On a dedicated server they live in `server_settings.json` and are changed with the [`t.server.mapvote.*` commands](#map-and-vote-commands):

```json
"MapVote": {
  "AlwaysInclude": "3819060209;3819369387",
  "NeverShow": "3819030036"
}
```

| List | What it does |
| --- | --- |
| `AlwaysInclude` | Adds maps to the eligible vote candidates, even from outside the selected pools. They are not guaranteed or pinned to every ballot. Called **Custom Maps** on the Create Lobby screen. |
| `NeverShow` | Server-owner exclusion list. These maps never appear in generated votes, and it wins over the selected pools. |

Use **Workshop IDs**. A Workshop link (`https://steamcommunity.com/sharedfiles/filedetails/?id=...`) also works and is saved as its ID. Separate entries with semicolons, commas, or newlines; duplicates are ignored. Adding a map to one list removes it from the other. If a pool or list produces no valid maps, the vote falls back as safely as it can instead of showing blocked or invalid entries.

!!! tip "Moving an existing list to Workshop IDs"
    `org.map` names already in your lists keep working **only if that map is on the Workshop**. Anything that can't be loaded is dropped from the vote and logged as:

    ```text
    [MapCatalog] listed_map_dropped source=always_include key=... reason="..."
    ```

    The reason says why: not on the Workshop, blocked from TTT, not public, not a map, or failed to load earlier this session. Remove those entries, and write any new ones as Workshop IDs. The [official map table](#workshop-maps) has the IDs for our maps.

- A Workshop item is only accepted if it's a **public or unlisted s&box map** that hasn't been banned. Friends-only and private items are refused, because players who can't see them can't download them.
- `NeverShow` blocks a map whether it's listed by name or by Workshop ID.
- Maps that exist only on the Workshop don't publish player counts. They show no size badge in the map browser, and the size filters only show them under **All Sizes**. AlwaysInclude maps are never removed by the [player count filter](rules.md#map-vote).

???+ warning "Other maps"
    Any maps that aren't targeting the game (e.g. Flatgrass, `3819030036`) must be added manually to `AlwaysInclude` by Workshop ID. We'd add it as a pool, but it'd take 2 full minutes just to load the map vote or browser, because we'd have to check every map on s&box to do so. If a map like this has no weapon or pickup spawns, TTT will attempt to [generate weapon placements automatically](../mapping/basics/spawns.md#weapon-spawns).

## Starting Map

On a dedicated server, the map after the game ident in the launch line (`+game thieves.terrortown thieves.rooftops`) is the startup map, and the server returns to it when empty (see [Empty Server Reset](server-setup.md#empty-server-reset)).

Use a Workshop ID (e.g. `3819069313` for Innocent Hotel) or an official map name (`thieves.innocent_hotel`). No new launch arguments are needed.

If the starting map can't load, the server starts on Innocent Hotel instead and logs:

```text
[maploader] map_load_failed map=... launch_map=... fallback=thieves.innocent_hotel reason="..."
```

If your server isn't on the map you expected, check the log for that line.

???+ info "In lobbies"
    The map preview on the Create Lobby screen picks only the map the lobby launches on. The filters in that browser don't change the vote pools; those are under **Lobby Rules → Map Vote**, where **Manage Custom Maps** edits the `AlwaysInclude` list. Add maps there by pasting a Workshop link or ID into **Choose a specific map**; **Browse Workshop** opens the Workshop's map listing.

    Rule presets save the custom map list but not the starting map. Creating or updating a preset, or starting a lobby, adds the current starting map to the custom list.

## Map and Vote Commands

<div class="host-settings-table host-command-table" markdown>

| Command | Description |
| --- | --- |
| <span class="host-setting-title">Rock The Vote</span><code>rtv</code> | Starts a Rock the Vote map-change vote if `ttt_rtv_enabled` is true. Players can also type `/rtv` or `!rtv` in chat. |
| <span class="host-setting-title">Votekick</span><code>votekick PLAYER</code> | Queues a public votekick. Players can also type `/votekick` or `!votekick` in chat. |
| <span class="host-setting-title">Force Map Vote</span><code>map.vote [REASON]</code> | Admins and the host. Starts the map vote now if no round is in play, or when the current round ends. It is not blocked by `ttt_rtv_enabled`. Also `!map.vote` in chat. |
| <span class="host-setting-title">Schedule Map Change</span><code>map.change MAP [TIMING] [REASON]</code> | Admins and the host. Switches to a map (Workshop ID or link). `TIMING` is `now`, `round` (end of this round, the default), or `map` (end of the map). Also `!map.change` in chat. |
| <span class="host-setting-title">Cancel Map Change</span><code>map.cancel [REASON]</code> | Admins and the host. Cancels a scheduled map change, so the normal end-of-map vote happens. Also `!map.cancel` in chat. |
| <span class="host-setting-title">Change Level</span><code>changelevel MAP</code> | Host only. Changes the map right away. Takes a Workshop ID or a map name. |
| <span class="host-setting-title">Map</span><code>map MAP</code> | The engine's own command. Prefer `changelevel`, which tells players if a map can't load. |
| <span class="host-setting-title">Workshop IDs</span><code>maps.ids</code> | Lists the official maps with their Workshop IDs, and any map that failed to load this session. |
| <span class="host-setting-title">Scene</span><code>scene SCENEFILE</code> | Host-console scene change command for scene files. Use map idents for normal server operation. |
| <span class="host-setting-title">Official Maps</span><code>t.maps.official</code> | Dedicated-server-console-only command that prints the official map source list. |
| <span class="host-setting-title">Verified Maps</span><code>t.maps.verified</code> | Dedicated-server-console-only command that prints the verified map source list. |
| <span class="host-setting-title">Compatible Maps</span><code>t.maps.compatible</code> | Dedicated-server-console-only command that discovers and prints compatible unverified map packages. This can take longer than the static source-list commands. |
| <span class="host-setting-title">Print Map Vote Settings</span><code>t.server.mapvote.print</code> | Dedicated-server-console-only command that prints the current map pool and the AlwaysInclude/NeverShow lists. |
| <span class="host-setting-title">Add AlwaysInclude</span><code>t.server.mapvote.alwaysinclude.add WORKSHOP_ID</code> | Adds a map to `MapVote.AlwaysInclude`. |
| <span class="host-setting-title">Remove AlwaysInclude</span><code>t.server.mapvote.alwaysinclude.remove WORKSHOP_ID</code> | Removes a map from `MapVote.AlwaysInclude`. Use the same spelling it was added with (`t.server.mapvote.print` shows the list). |
| <span class="host-setting-title">Add NeverShow</span><code>t.server.mapvote.nevershow.add WORKSHOP_ID</code> | Adds a map to `MapVote.NeverShow`. |
| <span class="host-setting-title">Remove NeverShow</span><code>t.server.mapvote.nevershow.remove WORKSHOP_ID</code> | Removes a map from `MapVote.NeverShow`. Use the same spelling it was added with. |
| <span class="host-setting-title">Set Map Vote Pool (deprecated)</span><code>t.server.mapvote.pool.set Official,Verified</code> | Still works, but now just sets `ttt_mapvote_pool`. Use `ttt_mapvote_pool` directly instead. |

</div>

The `t.server.mapvote.*` list commands write `server_settings.json`, apply to the next generated map vote, and reject changes while a map vote is already active.

`t.maps.compatible` can take a little time because it discovers compatible packages. When `AllCompatible` is enabled for map votes, the server prewarms that discovery after settings apply and reuses the cached list for later votes.

## Mod Menu Map Tools

Admins and hosts can find these under **Mod Menu → Maps → Map Tools**. Owners also get the [Map Vote](rules.md#map-vote) rules on the same tab.

| Tool | Rank | What it does |
| --- | --- | --- |
| **Force Map Vote** | Admin | Starts the normal map-vote flow immediately while waiting for players, or schedules it for the end of the current round. It is not blocked by `ttt_rtv_enabled`. |
| **Choose Next Map** | Admin | Opens the map browser and schedules a specific map for **End of Round** or **End of Map**. This bypasses the normal vote. |

Both buttons are unavailable while a map vote or Rock the Vote is running. When a change is scheduled, the tab shows it with a **Cancel Scheduled Change** button. Forcing a map vote while a change is scheduled replaces the change; you're asked to confirm first.

**Choose Next Map** accepts the normal browser selections, maps already in the custom rotation, or a Workshop link or ID pasted into **Choose a specific map**. `org.map` names and sbox.game links aren't accepted there. Scheduling, replacing, cancelling, and completing a direct change are announced in chat.

???+ note "Timing"
    **End of Round** changes happen immediately if the game is waiting for players or otherwise has no active round to finish. During an active round, the change waits for that round to end.

    **End of Map** keeps the normal round limit and replaces the map vote that would usually happen when the map ends.

From chat or a console, `map.change` does the same thing as **Choose Next Map** (use `round` for End of Round, `map` for End of Map), and `map.cancel` cancels it. The host-console `changelevel` command remains an immediate map change. See [Map and Vote Commands](#map-and-vote-commands).

## Map Load Failures

Most map changes come from the map vote or a scheduled **Choose Next Map**, and the game takes care of a map that can't load:

- Everyone stays on the current map, and chat says why. The server log has a `[map.load_failed]` line with the same reason.
- If players were voting, or the map was ending, a new vote starts without that map.
- The map isn't offered again for the rest of the session (on a dedicated server, until it restarts).
- If several maps in a row can't load, the server simply reloads the current map so the game carries on.

If you see the same map failing, it's usually an old entry in your [AlwaysInclude list](#map-lists). Swap it for a Workshop ID or remove it.

| Message | What it means |
| --- | --- |
| Couldn't load X: it isn't on the Workshop ... | The map was only uploaded to sbox.game. Its author needs to publish it to the Workshop. Until then, remove it from AlwaysInclude. |
| Couldn't load X: the Workshop item (...) couldn't be found or isn't a map | The ID is wrong, or the item was removed or isn't tagged as a map. |
| Couldn't load X: loading it threw an error (see the server log) | Something went wrong while loading the map. Send us the server log. |

