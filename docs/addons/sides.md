---
title: Sides
icon: material/flag
---

# :material-flag: Sides (`.side`)

A side is who a player wins with. Players on the same side are teammates (killing one is a team kill). The game has
two: Innocents (Innocent and Detective) and Traitors. Make your own for roles that win alone or as their own team.

| Field | Meaning |
|---|---|
| Name, Color | Shown on the end-of-round banner. |
| Win Text | The banner, e.g. "The Jester wins". Empty: "{Name} win". |
| **Wins By Elimination** | On: the side wins when it's the only side (of those with this on) that still has players alive, so everyone else has to die. Off (neutral): its players never stop anyone winning and never win by surviving; a script ends the round for it with `TTT.V1.Round.End( side )`. |
| Teammates See Each Other | On: players on the side see each other's roles, as traitors do. Leave off for a solo side; turn on for a team (a Jackal and their Sidekick). |

A [role](roles.md) picks its side with **Side** → `Custom` and your `.side` in **Custom Side**. For a neutral side
ending the round from a script, see the [Jester example](scripts.md#example-a-jester).
