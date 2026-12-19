---
title: Player Commands
icon: material/console-line
---

# :material-console-line: Player Commands

These are commands that any player can use, as long as the server settings permit the feature. Admin and moderation commands are covered on the [Moderation](hosting/moderation.md) page.

Chat commands can be typed with either `!` or `/`. The **Commands** page at the top of the chat box lists every chat command you can use; click one to fill it in. Tab still completes a partly typed command.

## Chat Commands

| Command | What it does | Notes |
| --- | --- | --- |
| `!rtv` / `/rtv` | Starts a Rock the Vote map-change vote when RTV is enabled. | If a round is active, a passed RTV waits for round end before the map vote opens. |
| `!yes` / `/yes` | Votes yes on an active vote. | Used by RTV and votekick. You can also use the Yes button on the chat's vote strip. |
| `!no` / `/no` | Votes no on an active vote. | Used by RTV and votekick. You can also use the No button on the chat's vote strip. |
| `!votekick PLAYER` / `/votekick PLAYER` | Queues a public votekick for the named player. | Votekicks wait until the round isn't in play. A vote passes with at least 66% yes, if at least half the players voted. A passed votekick is a 30-minute ban. |
| `!afk` / `/afk` | Toggles your AFK state. | AFK players sit out future rounds until they return. While spectating, middle click also rejoins from AFK. |
| `!help` / `/help` | Shows in-game command help. | Includes staff commands only if you have permission to use them. |
| `!ping` / `/ping` | Shows a simple ping response. | Hosts see `0`; clients see approximate latency. |

!!! note "Votes are final"
    Votes (Rock the Vote, votekick) show as a strip at the top of the chat with a countdown and a yes/no bar. Once you've voted you can't change it, and starting a vote counts as voting yes.

!!! note "Votekick behavior"
    Votekick is separate from Rock the Vote. Disabling `ttt_rtv_enabled` disables player-started map-change votes, but it does not disable votekick. Nobody can votekick the host, and only Staff with a higher Rank can votekick Staff.

## Reporting

If another player kills you, for example by RDMing you, you can report them to Staff. This only works when the server has Reports turned on.

1. While you're dead, the "killed by" card asks if you want to report your killer. Press **Y** to report, or **N** to let it go.
2. The report itself is on the pause menu's main page. Add a reason if you want, then click **Report**.
3. The player you reported can answer once they're out of the round. When they do (or don't), you can **Forgive** them, which closes the report, or **Keep with Staff**.
4. You can **Withdraw** a report from the pause menu any time before Staff resolve it. You're told how it was resolved.

If someone reports you, a card appears once you're dead or spectating, and you can send a response from the pause menu. You don't have to answer, but Staff see your response alongside the report.

!!! note
    Traitors killing non-Traitors is the game working as intended, so it can't be reported.

## Console Commands

| Command | What it does | Notes |
| --- | --- | --- |
| `kill` | Eliminates your own player character. | Only works while you are alive during an active round. |
| `rtv` | Starts a Rock the Vote map-change vote. | Same behavior as `!rtv`. |
| `votekick PLAYER` | Queues a public votekick for the named player. | Same behavior as `!votekick`. |

!!! tip "For hosts and admins"
    Server settings, map-vote tools, Rank commands, and bans are split into [Host Settings and ConVars](hosting/rules.md) and [Moderation](hosting/moderation.md).
