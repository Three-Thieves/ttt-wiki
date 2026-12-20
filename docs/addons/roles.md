---
title: Roles
icon: material/account-cog
---

# :material-account-cog: Roles (`.role`)

Every player has a **base role**: Innocent, Traitor or Detective. A custom role is handed to some players on its
base role at round start, and plays like that base role except for what the `.role` changes.

!!! warning "The base role still decides some things"
    The base role still decides team chat and team voice, traitor-only gear (traitor buttons, C4 indicators, the
    radio, credit transfers) and credit awards during the round. So a role that's on its own side and shouldn't hear
    traitor chat should be built on **Innocent**.

## Fields

| Section | Field | Meaning |
|---|---|---|
| Identity | Name, Color, Description | What the player is told at round start (pop-up) and what others see when they can see the role. |
| Base Role | Base Role | `Innocent`, `Traitor` or `Detective`. |
| Side | Side | Who they win with: `Same As Base Role`, `Innocents`, `Traitors`, or `Custom` and pick your own `.side` in **Custom Side**. |
| Shop | Shop | `Same As Base Role` (Traitors and Detectives have one, Innocents don't), `None`, `Traitor`, `Detective`, `Innocent`, or `Custom` and pick your own [`.shop`](shops.md) in **Custom Shop**. |
| Visibility | Public | Whether everyone can see the role while the player's alive, as with a Detective: `Same As Base Role`, `Public` or `Hidden`. |
| Visibility | Shown To | Other sides that see the role. Each entry: **Side** (`Traitors`, `Innocents`, or `Custom` with your `.side`) and **Appears As** (`Itself`, `Traitor`, `Detective`, `Innocent`, or `Custom` with your `.role`). |
| Visibility | Show In Round Start Count | On (default): the round start chat line counts the role by name ("6 Innocents, 1 Jester, …"), so everyone knows it's in play. Off: it's counted as its base role, so its being in play stays a surprise. |
| Outfit | Outfit, Outfit Replaces Look | Clothing everyone with the role wears (see [Outfits](#outfits-and-player-models) below). |
| Assignment | Enabled | Off: never handed out. |
| Assignment | Chance | Chance each round that the role is handed out at all (0 to 1). |
| Assignment | Max Players | Most players who get it in a round. |
| Assignment | Min Players | Players needed in the round before it's handed out. |
| Health | Max Health | Where healing stops; the HUD measures against it. 100 by default. |
| Health | Starting Health | Health at round start; 0 means their Max Health. |
| Movement | Speed Multiplier | 1 is normal, 1.3 is 30% faster. Ladders only get slower. |
| Economy | Override Starting Credits, Starting Credits | Credits at round start instead of the base role's. An Innocent base starts with none, so set this if your role has a shop. |
| Loadout | Inherit Base Loadout | Also get what the base role starts with (a Detective's DNA scanner and armor). |
| Loadout | Loadout, Give Body Armor | Weapons and armor given at round start. |

A custom role's colour shows wherever someone can see it (scoreboard, name, outline), so pick one that reads well.

## Examples

- *Survivalist*: base Innocent, Shop `Detective`, Starting Credits 1.
- *Spy*: base Innocent, Shown To: Traitors appearing as `Traitor`. Traitors see a fellow traitor (red, with an
  outline); the Spy isn't told who the traitors are.
- *Jester*: base Innocent, Side `Custom` with your `jester.side` (Wins By Elimination off), Shown To: Traitors as
  `Itself`, Show In Round Start Count off (so innocents don't know to hold fire), plus a script (cancel its damage, end the round for its side when it's killed; see
  [Scripts](scripts.md#example-a-jester)).
- *Serial Killer*: base Innocent, Side `Custom` with `serialkiller.side` (Wins By Elimination on), Shop `Traitor`,
  Starting Credits 2, Max Health 150.

## Outfits and player models

Don't change a player's model or clothing directly from a script: the game re-dresses players on every spawn,
revive, team change and disguise, and builds corpses from their outfit, so a direct change gets undone. Use an
outfit: a list of `.clothing` files (your own included). A **Player Model** clothing item swaps the whole body.

- **Outfit Replaces Look** on: the outfit is all they wear, instead of their avatar or team outfit (and a
  Detective's hat). Off: it goes on top, taking off whatever it can't be worn with (a hat replaces their hat).
- Everyone sees it, so it reveals who has the role. Leave it empty for a hidden role.
- Outfits show on corpses and come off while disguised.
- From a script: `player.SetOutfit( paths, replaceLook )` dresses one player until the next round (revives keep it)
  and wins over their role's outfit; `ClearOutfit()` takes it off.
