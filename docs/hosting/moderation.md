---
title: Moderation
icon: material/shield-account
---

# :material-shield-account: Moderation

Staff Ranks, the Mod Menu, moderation commands, Reports, and logs. Commands any player can use are on [Player Commands](../player-commands.md), and the map tools are on [Maps and Voting](maps-and-voting.md#mod-menu-map-tools).

???+ tip "Moderation is easiest in-game"
    Everything on this page can be done from **Pause Menu → Mod Menu**. Staff see it on the pause menu's left rail; players without a Rank don't.
    <div class="media-row">
        <img alt="mod menu" class="img-frame" loading="lazy" src="../img/modmenu.png" />
    </div>

    **Lobby hosts can already use all of it.** **Dedicated server hosts need to [make themselves Owner](#making-yourself-owner) once from the server console.** After that, you can give out every other Rank in-game.

---
## Ranks

### Hierarchy

Each player holds at most one Rank. Each Rank can do everything the one above it in this table can.

| Rank | What it adds |
| --- | --- |
| Moderator | Kick, warn, gag, chat mute, gimp, and force AFK. View and resolve [Reports](#reports), view [Round Logs](#round-logs) and the [Audit Log](#audit-log), delete chat messages, and use mod chat. |
| Admin | Ban and unban, slay and slay next round, force map votes and change maps, edit [Reason Presets](#reasons), and give or remove the Moderator Rank. |
| Owner | Change [Rules](rules.md#rules-tab) and [Moderation Settings](rules.md#moderation), and give or remove the Admin Rank. |

!!! info "The Host"
    The Host isn't a Rank. It's whoever runs the server, and it can do everything above.

    - **In a lobby**, the Host is the player who created it, shown with a star **Host** badge on the scoreboard. If the lobby changes hands, the badge and everything that comes with it move to the new host.
    - **On a dedicated server**, the Host is the server console. No player is the Host, so Owner is the highest Rank in-game.

    Nobody can act on the Host, and **only the Host can make someone Owner** or remove an Owner.

!!! note "Targeting"
    - Acting on another player needs a **higher** Rank than theirs. Equal Ranks can't act on each other, so a Moderator can't kick another Moderator.
    - You can only give or remove Ranks below your own, and you can't change your own Rank.
    - You can act on yourself (for example, slaying yourself), except for kicking yourself.
    - Players who have left are checked against the Rank they had.

### Making Yourself Owner

On a dedicated server, run this once in the **server console**:

```
rank.set <your SteamID64> owner
```

You can now open the **Mod Menu** in-game and give out every other Rank from there. Lobby hosts don't need to do this.

???+ tip "Owner on every boot"
    You can also put your SteamID64 in the `OwnerSteamId` field of [`server_settings.json`](server-setup.md#server_settingsjson) (edit it while the server is stopped). That account is made Owner every time the server starts, even if the Rank is removed in-game.

### Giving Ranks

Open **Mod Menu → Ranks** (Admins and above):

- **Connected Players**: pick a Rank from each player's dropdown.
- **Add by Steam ID**: give a Rank to someone who isn't online.
- **Currently Ranked**: everyone with a Rank, online or not, with a **Remove** button.

The same thing from chat or a console:

| Command | What it does |
| --- | --- |
| `rank.set PLAYER RANK [reason]` | Gives a player a Rank, replacing any Rank they had. `RANK` is `mod`, `admin`, or `owner`. `PLAYER` can be a name or a SteamID64. |
| `rank.clear PLAYER [reason]` | Removes a player's Rank. |

`ttt_addadmin`, `ttt_addowner`, `ttt_removeadmin`, and `ttt_removeowner` still work too. `ttt_listadmins` prints every Admin and Owner in the server console.

On a **dedicated server**, Ranks are saved to `ranks.json` and kept through restarts. In a **lobby**, Ranks last until the lobby closes, including through map changes and the lobby changing hands. They aren't saved.

### `ranks.json`

Ranks are easiest to manage in-game, but you can also edit `<server install>/data/thieves/terrortown/ranks.json` **while the server is stopped**. The server rewrites this file whenever a Rank changes, so edits made while it's running are lost.

```json
{
  "schemaVersion": 1,
  "ranks": [
    {
      "steamId": 76561190000000000,
      "rank": "admin"
    },
    {
      "steamId": 76561190000000001,
      "rank": "moderator"
    },
    {
      "steamId": 76561190000000002,
      "rank": "owner"
    }
  ]
}
```

- `rank` must be `moderator`, `admin`, or `owner` (not `mod`). Rows with an unknown Rank or a zero SteamID are skipped.
- **If the file can't be read, the server starts with no Ranks, and the next Rank change overwrites it.**{ .tc-orange } Keep a copy before editing by hand.
- An old `roles.json` is moved into `ranks.json` automatically the first time the server boots after updating, then renamed `roles.json.migrated`. Editing `roles.json` does nothing after that.

---
## Mod Menu

**Pause Menu → Mod Menu** has a sidebar of tabs. You only see the tabs your Rank can use.

| Tab | Who sees it | What it's for |
| --- | --- | --- |
| **Players** | Moderator | Look up any player, take Actions on them, and lift their Sanctions. |
| **Reports** | Moderator | Review and resolve [Reports](#reports). Only shown while Reports are on. |
| **Round Logs** | Moderator | [Round Logs](#round-logs). Always on for dedicated servers; lobbies need **Moderation Tools** turned on. |
| **Audit Log** | Moderator | Every Staff Action and settings change. See [Audit Log](#audit-log). |
| **Ranks** | Admin | [Give and remove Ranks](#giving-ranks). |
| **Settings** | Admin, Owner | **Reason Presets** (Admin) and **General** [Moderation Settings](rules.md#moderation) (Owner). |
| **Maps** | Admin, Owner | [Map tools](maps-and-voting.md#mod-menu-map-tools) (Admin) and the [Map Vote](rules.md#map-vote) rules (Owner). |
| **Rules** | Owner | The [Rules tab](rules.md#rules-tab). |

When there are open Reports, the **Mod Menu** button shows a count and opens straight to **Reports**.

### Players

- The list shows everyone connected, then recent players: **Seen this Session** in a lobby, or **Recently left (this map)** on a dedicated server.
- **Find by SteamID64** looks up anyone, including players who left long ago or never joined. It also takes a Steam profile link.
- Select a player to see their status, **Active Sanctions** (each with a **Lift…** button), and **History**. The **Audit Log** button there shows everything involving that player.
- Actions are grouped as **Warn**, **Remove** (Kick, Ban, Start votekick), **Silence** (Silence, Gag, Chat Mute, Gimp), and **Round** (Slay, Slay Next Round). Players who aren't online can still be warned, banned, or queued for Slay Next Round.
- If your Rank isn't high enough, the panel says **Your Rank can't act on this player.**

### Taking an Action

Every Action with a **…** opens the same dialog, wherever you start it.

- **Duration**: `15m`, `1h` (default), `1d`, `7d`, `30d`, or `Permanent`. Warnings offer **Default** (the server's [Warning Length](rules.md#moderation)), `7d`, `30d`, `90d`, or `Permanent`. Slay Next Round asks for **Rounds** (`1`, `2`, `3`, or `5`).
- **Reason**: click a [Reason Preset](#reasons), type your own, or both ("RDM - killed a teammate"). The player sees the Reason.
- **Moderator Note (optional)**: only Staff see it in the Audit Log. It's never shown to the player.
- **Echo preview**: shows exactly what will be posted in chat. See [Echo](#echo).

The result shows in the dialog. If the server refuses (for example, the player outranks you), the dialog stays open with your text kept and says why.

???+ tip "Quick menus"
    - **Scoreboard**: right-click a player for Warn, Kick, Slay, Slay Next Round, Gag, Chat Mute, Gimp, and Ban.
    - **Chat**: right-click a message for Warn, Kick, Ban, Gag, Chat Mute, Gimp, and **Delete Message**.
    - **Chat's Mod page** (**Host** for the lobby host): pick a player, then Slay, Slay next round, Gag, Chat Mute, or Kick. It also links to the full Mod Menu.

    In these menus, Ungag, Lift Chat Mute, and Ungimp take effect with one click. Everything else opens the dialog.

---
## Actions and Commands

Every Action also has a chat command and a console command with the same name: `!kick` or `/kick` in chat, `kick` in a console. Staff can type them in their own console, not just the server's.

- **Target one player** by name or SteamID64. An exact name match wins, then a name that only one player contains. If several players match, the command lists them so you can be more specific. Use a SteamID64 for players who have left. In a console, put names with spaces in quotes.
- **Durations** are `30m`, `2h`, `3d`, `1w`, or `perm`. Leave the duration out for a permanent Sanction (warnings use the [Warning Length](rules.md#moderation) instead).
- **The Reason** is everything after the duration. Kick, ban, and warn need one when [Require Reasons](rules.md#moderation) is on, which it is by default on dedicated servers.

!!! warning "Always add a unit"
    A number on its own is **minutes**. `ban bob 24` is a 24-minute ban; use `ban bob 24h` for a day.

| Command | Rank | What it does |
| --- | --- | --- |
| `kick PLAYER REASON` | Moderator | Removes a player from the server. They can rejoin right away. |
| `ban PLAYER [DURATION] REASON` | Admin | Bans a player. Permanent if no duration is given, up to 365 days otherwise. See [Bans](#bans). |
| `unban PLAYER [REASON]` | Admin | Lifts a ban. |
| `warn PLAYER [DURATION] REASON` | Moderator | Records a warning. See [Warnings](#warnings). |
| `unwarn PLAYER [REASON]` | Moderator | Removes the player's newest active warning. |
| `gag PLAYER [DURATION] [REASON]` | Moderator | Mutes the player's **voice** for everyone. Typed chat still works. |
| `ungag PLAYER [REASON]` | Moderator | Lifts a gag. |
| `chatmute PLAYER [DURATION] [REASON]` | Moderator | Blocks the player's **typed chat**. Radio quick chat and commands still work. |
| `unchatmute PLAYER [REASON]` | Moderator | Lifts a chat mute. |
| `gimp PLAYER [DURATION] [REASON]` | Moderator | Replaces everything the player types with silly phrases. |
| `ungimp PLAYER [REASON]` | Moderator | Lifts a gimp. |
| `slay PLAYER [REASON]` | Admin | Kills a living player immediately. |
| `slaynr PLAYER [ROUNDS] [REASON]` | Admin | Slays the player at the start of their next round, or the next several rounds (1 by default, up to 10 at a time). Using it again adds more rounds. The player isn't told until it happens. |
| `unslaynr PLAYER [REASON]` | Admin | Cancels any queued slays. |
| `afk PLAYER [REASON]` | Moderator | Marks a connected player AFK and moves them to spectator. They come back the normal way, with `!afk`. Chat and console only. |
| `map.vote` / `map.change` / `map.cancel` | Admin | Force a map vote, or schedule or cancel a map change. See [Map and Vote Commands](maps-and-voting.md#map-and-vote-commands). |
| `rank.set` / `rank.clear` | Admin | See [Giving Ranks](#giving-ranks). |

Gags, chat mutes, and gimps last up to 30 days; anything longer is shortened to 30 days. **Silence** is a **Mod Menu → Players** button that applies a gag and a chat mute together. The two are lifted separately.

### Sanctions

Bans, warnings, gags, chat mutes, gimps, and queued slays are Sanctions.

- **They follow the player**: rejoining or a map change doesn't clear them. On a dedicated server they're saved to `sanctions.json` and survive restarts. In a lobby they last until the lobby closes; if the lobby changes hands, only gags and chat mutes carry over.
- **Giving the same Sanction again replaces it**, so you can lengthen or shorten a ban by banning again. Queued slays add up, and warnings stack.
- **The player sees a notice** with the Reason and the time left, and another when it ends.
- **Lifting** needs a higher Rank than the player, and at least the Rank of whoever gave the Sanction, so a Moderator can't undo an Admin's gag. Bans from [karma](rules.md#karma) and votekicks can be lifted by any Staff member allowed to ban.
- Nothing is ever deleted. Lifted and expired Sanctions stay in the player's **History**.

### Bans

- **Ban a player who left**: **Mod Menu → Players → Find by SteamID64**, then **Ban…**. Or use `ban STEAMID64 DURATION REASON`.
- **Unban**: find the player the same way, then **Lift…** on the ban under **Active Sanctions**. Or use `unban STEAMID64`.
- A banned player sees the Reason and when the ban ends when they try to join. If the Steam account that owns their copy of the game (through Family Sharing) is banned, they're blocked too.
- A passed [votekick](../player-commands.md#chat-commands) is a 30-minute ban from **A community vote**.
- On a dedicated server, bans are saved in `sanctions.json`. An old `bans.json` is moved into it automatically the first time the server boots after updating, then renamed `bans.json.migrated`. Lobby bans last until the lobby closes.

### Warnings

A warning has no effect in game. It's a record that Staff can see in the player's **History**, and stacked warnings show as a count (**Warn… (2 active)**).

- The player is told once, as soon as it's given or the next time they join.
- Warnings last for the server's [Warning Length](rules.md#moderation) (30 days by default) unless you pick another duration.
- Warnings aren't posted in public chat unless **Echo Warnings** is on. Staff always see them.

### Reasons

**Mod Menu → Settings → Reason Presets** (Admins and above) sets the labels Staff can start a Reason with. The defaults are RDM, Mass RDM, Ghosting, Mic spam, Chat spam, Harassment, Cheating, Exploiting, AFK, and Teaming. You can rename, reorder, add (up to 24), or delete them. Changing a preset doesn't change Reasons already given.

Reasons can be up to 100 characters. On a dedicated server, presets are saved to `reasons.json`.

### Echo

When Staff take an Action, a line is posted in chat. **Public Echo** in [Moderation Settings](rules.md#moderation) decides what everyone else sees:

| Public Echo | Players see |
| --- | --- |
| **Off** | Nothing. |
| **Anonymous** (default) | "A moderator kicked Bob: mic spam" |
| **Named** | "Alice kicked Bob: mic spam" |

- Staff who can view the Audit Log always see the full line, whatever this setting is.
- Queued slays are never posted publicly; chat only says "Bob has been slain" when it happens. Warnings are posted publicly only with **Echo Warnings** on.
- Rule changes made from the Mod Menu are announced the same way.

---
## Reports

Players can report whoever killed them, for example after being RDMed. How players file and answer Reports is on [Player Commands](../player-commands.md#reporting).

Reports are **on by default for dedicated servers and off for lobbies**. Change it with **Reports** in [Moderation Settings](rules.md#moderation).

When a Report is filed, Staff get a yellow card above chat. The **Mod Menu** button also shows the open count. Open **Mod Menu → Reports**:

- Reports from the same reporter against the same player are grouped into one row.
- Each Report shows the round and map, the reporter's reason, and the accused player's response if they gave one.
- **Evidence** shows every shot, hit, and death between the two players that round, up to the reporter's death. In a lobby this needs **Moderation Tools** on.
- **Dismiss** closes it with no action (with an optional Moderator Note). **Warn…** and **Slay Next Round…** open the [Action dialog](#taking-an-action) and close the Report when you confirm.
- The reporter and the accused are told how it was resolved.

!!! note "Staff who are still playing"
    Staff who are alive in a round can't see that round's Reports until they're dead or spectating. Reports from earlier rounds are always visible. To let living Staff see how many Reports a round has (but not what they say), turn on **Show Report Count to Living Staff**.

Reports stay open if the reporter leaves. On a dedicated server, open Reports are saved to `reports.json` and survive restarts.

---
## Round Logs

**Mod Menu → Round Logs** shows what happened in each round: shots, damage, kills, DNA, revives, healing, C4, purchases, buttons, and more. Hover over a name to see the player's SteamID64.

- It covers every round on the current map and the previous map.
- Filter by player, or by **Shots**, **Damage**, and **Deaths**. Logs show 200 events per page.
- **While you're alive, the current round is locked.** It opens once you're dead or spectating. Finished rounds are always open.

On a **dedicated server**, rounds older than the previous map are written to `<server install>/data/thieves/terrortown/roundlogs/` as one text file per day (`2026-12-13.txt`) and kept for 14 days. Change that with `moderation.logs.retention` in the server console.

In a **lobby**, Round Logs are off until the host turns on **Moderation Tools** in **Mod Menu → Settings**. They start with the next round. Turning it off clears the rounds kept so far.

---
## Audit Log

**Mod Menu → Audit Log** lists every Staff Action, Rank change, Rule or setting change, and Reason Preset edit. It also lists karma kicks and bans, votekick results, Sanctions that expired, and dismissed Reports, all with any Moderator Notes.

- Filter by **Sanctions**, **Kicks & slays**, **Reports**, **Ranks**, or **Server**, or by one player's SteamID64 or profile link. Click an entry to open that player in **Players**.
- It shows 50 entries at a time. **Load older** shows more.
- **Dedicated servers** show the newest 2,000 entries in-game. Everything is also saved to `<server install>/data/thieves/terrortown/moderation/audit/`, one file per day, kept for 90 days. Change that with `moderation.audit.retention` in the server console.
- **Lobbies** keep the newest 1,000 entries for this lobby only. The log starts over in a new lobby or if the lobby changes hands.

---
## Chat Tools

| Tool | Rank | What it does |
| --- | --- | --- |
| `!m MESSAGE` / `/m MESSAGE` | Moderator | Sends a message only Staff can see. You can also switch the chat channel to **Mod**. Gags, chat mutes, and gimps don't affect it. |
| Right-click a message → **Delete Message** | Moderator | Replaces the message with "message has been deleted" for everyone. |

## Host Console Tools

| Command | What it does |
| --- | --- |
| `hostsay MESSAGE` | Host only. Sends a server message to chat. |
| `sv_cheats 1` / `sv_cheats 0` | Turns cheats on or off for the lobby. See below. |

### Cheats

Hosts can turn on cheats by typing `sv_cheats 1` in the console, and turn them off with `sv_cheats 0`.

- Cheats are for the host only. Other players in the lobby can't use them.
- Noclip (**N**) works straight away for the host while cheats are on. Turning cheats off takes you out of noclip.
- A **Cheats Enabled** warning shows on the Create Lobby page, and **CHEATS ON** shows under the round timer for everyone, including players who join later.
- Stats, achievements and unlocks don't count while cheats are on. This lasts for the rest of the map, even if cheats are turned off partway through.
