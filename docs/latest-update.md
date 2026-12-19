---
title: Latest Update 
icon: material/update
---

# :material-update: Latest Update (12-14)

Staff tools have been rebuilt. The **Mod Menu**{ .tc-green } has new tabs for Reports, Round Logs and the Audit Log, plus warnings, chat mutes and preset Reasons. *If you run a dedicated server, read the upgrade checklist below*{ .tc-orange }.

The full guide is on [Moderation](hosting/moderation.md).

### Upgrade Checklist

For existing dedicated servers:

- [ ] **Update and boot once.**{ .tc-orange } Your `roles.json` and `bans.json` are moved into `ranks.json` and `sanctions.json` automatically, and the old files are renamed `.migrated`. The server log shows `[moderation] event=core_started kind=Dedicated ranks=N sanctions=N`; check the numbers look right. Edit `ranks.json` from now on, not `roles.json`.
- [ ] **Add a unit to every duration.**{ .tc-red } A number on its own is now **minutes**, not hours: `ban bob 24` is a 24-minute ban. Use `24h`, `3d`, `1w` or `perm`.
- [ ] **Update any scripts or habits that use removed commands.**{ .tc-orange } See [Renamed and Removed Commands](#renamed-and-removed-commands).
- [ ] **Review Mod Menu → Settings.**{ .tc-orange } Dedicated servers now have [Reports](hosting/moderation.md#reports) on and require a Reason for kicks, bans and warnings by default. See [Moderation Settings](hosting/rules.md#moderation).
- [ ] **Karma is now off by default.**{ .tc-orange } If you never set it yourself and want karma, turn on **Karma** in **Mod Menu → Rules**, or run `ttt_karma 1`. If it's on, note the new defaults: Auto-kick is on, the threshold is 450, and the Teamkill Penalty is 60. See [Karma](hosting/rules.md#karma).
- [ ] **Check `Lobby.MaxPlayers`.**{ .tc-orange } The game supports up to 32 players. If your `server_settings.json` still says 36, change it to 32.
- [ ] *Optional:* put your SteamID64 in the new `OwnerSteamId` field of `server_settings.json` to be made Owner on every boot. See [Making Yourself Owner](hosting/moderation.md#making-yourself-owner).

### What's New

- **Mod Menu.**{ .tc-green } **Pause Menu → Mod Menu** now has a sidebar: Players, Reports, Round Logs, Audit Log, Ranks and Settings, then Maps and Rules. Map Vote rules moved from the Rules tab to **Maps**, and Auto-AFK moved to **Settings**. See [Mod Menu](hosting/moderation.md#mod-menu).
- **One way to take an Action.** Kick, ban, warn, gag and the rest open the same dialog everywhere, with duration presets, [Reason Presets](hosting/moderation.md#reasons), a private Moderator Note and a preview of the chat line. The same Actions work as chat and console commands with the same names, and Staff can use them from their own console.
- **New Sanctions:**{ .tc-green } [warnings](hosting/moderation.md#warnings), **chat mute** (blocks typed chat) and **Silence** (gag plus chat mute). **Gag now mutes voice only.**{ .tc-orange }
- **Sanctions stick.** Gags, chat mutes, gimps, queued slays and warnings now survive map changes and rejoining, like bans.
- **[Reports](hosting/moderation.md#reports):**{ .tc-green } players can report whoever killed them. Staff review Reports with the round's evidence, and both players are told the outcome.
- **[Round Logs](hosting/moderation.md#round-logs) and the [Audit Log](hosting/moderation.md#audit-log):**{ .tc-green } every round's events, and a record of every Staff Action. Dedicated servers keep daily files of both.
- **[Echo](hosting/moderation.md#echo):** choose whether chat shows an anonymous line ("A moderator kicked Bob"), names the Staff member, or shows nothing.
- **Ranks.** Moderator, Admin and Owner are the only Ranks. Admins can now give the Moderator Rank, and Owners can give Admin. **Lobby hosts aren't Owner: they're the Host,**{ .tc-orange } which is above every Rank. Only the Host (or the dedicated server console) can make someone Owner.
- **Votekick.** Players can only votekick Staff if they outrank them, and nobody can votekick the host.

### Renamed and Removed Commands

| Old | Now |
| --- | --- |
| `ttt_setrole STEAMID64 ROLE` | `rank.set PLAYER RANK` |
| `ttt_clearrole STEAMID64` | `rank.clear PLAYER` |
| `ttt_addmod` / `ttt_removemod` | `rank.set PLAYER mod` / `rank.clear PLAYER` |
| `ttt_listroles` | **Mod Menu → Ranks** |
| `banid STEAMID64 HOURS` | `ban STEAMID64 DURATION REASON` |
| `ban PLAYER HOURS` | `ban PLAYER DURATION REASON`, e.g. `ban bob 24h RDM` |
| `t.host.setafk PLAYER` | `afk PLAYER` |
| `ttt_forcemapvote` | `map.vote` |
| `*` (everyone) as a target | Removed. Commands take one player at a time. |

`ttt_addadmin`, `ttt_addowner`, `ttt_removeadmin`, `ttt_removeowner` and `ttt_listadmins` still work.

### Lobby Hosts

- You're the Host, so you can use everything in the **Mod Menu** already.
- Reports are off by default in lobbies, and Round Logs need **Moderation Tools** turned on in **Mod Menu → Settings**.
- Ranks, bans and other Sanctions you give last until the lobby closes.
