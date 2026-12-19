---
title: API Reference
icon: material/api
---

# :material-api: API Reference (`TTT.V1`)

!!! info "Versioning"
    Each major version is its own namespace; today that's `TTT.V1`. Within V1, things are only ever added: nothing is
    renamed or removed, and nothing changes meaning. A breaking change ships as `TTT.V2` alongside V1.
    `TTT.Api.Supports( 1 )` tells you whether the game you're running in has V1 (`TTT.Api.LatestVersion`,
    `TTT.Api.SupportedVersions`).

## Types

<div class="api-table" markdown>

| Type | Values |
|---|---|
| `BaseRole` | `None`, `Innocent`, `Traitor`, `Detective`, `Spectator` |
| `Side` | `None`, `Innocent`, `Traitor` (the built-in sides; `None` for any other side, see `SideData`) |
| `RoundState` | `WaitingForPlayers`, `Preparing`, `Active`, `Ending`, `Ended` |

</div>

Resources come back as the game's own types: `TerrorTown.RoleData` (`.role`), `TerrorTown.SideData` (`.side`),
`TerrorTown.ItemData` (`.item`) and `WeaponData` (`.wpn`). Their fields are the ones listed on the
[Roles](roles.md), [Sides](sides.md), [Passive Items](items.md) and [Weapons](weapons.md) pages, plus `ResourcePath`.

## `TTT.V1.Player`

The same player is always the same object, so you can keep one in a list or use it as a dictionary key.

### Read

<div class="api-table" markdown>

| Member | |
|---|---|
| `IsValid` | False once they've left. |
| `Name`, `SteamId`, `IsBot`, `IsLocal`, `IsAlive`, `Position`, `AimRay` | |
| `Health`, `MaxHealth` | `MaxHealth` is their role's (100 by default) or what a script set. |
| `SpeedMultiplier` | 1 is normal. |
| `Credits` | |
| `BaseRole`, `Side`, `SideData` | `Side` is `None` for a custom side; `SideData` is the `.side`. |
| `Role`, `CustomRole`, `RoleName`, `RoleColor` | `Role` is their custom role, else their base role's `.role`; `CustomRole` is null for a plain base role. |
| `Weapons`, `HasWeapon( weapon )` | |
| `Items`, `HasItem( item or path )` | Passive items. |

</div>

### Change

Each returns `false` if it couldn't.

<div class="api-table" markdown>

| Member | |
|---|---|
| `Health = x` / `SetHealth( x )` | At least 1; use `Kill()` to kill. |
| `Heal( amount, source )` | Up to `MaxHealth`. Returns the health gained; raises `PlayerHealed`. |
| `SetMaxHealth( max, fill = false )` | Until their role changes or the next round. Health over the new max comes down; `fill` heals to it. |
| `SetSpeedMultiplier( x )` | Until their role changes or the next round. Multiply `SpeedMultiplier` to stack. |
| `Credits = x` / `SetCredits( x )` / `GiveCredits( amount )` | |
| `GiveWeapon( weapon or "name/path", equip = false )`, `RemoveWeapon( weapon )` | |
| `GiveItem( item or path )`, `RemoveItem( item or path )` | Raise `PlayerItemAdded` / `PlayerItemRemoved`. |
| `SetRole( role, giveLoadout = true, source = null )` | Any role, any base role or side, mid-round. Keeps credits and what they carry; `giveLoadout` adds the role's loadout. Raises `PlayerRoleChanged`; shows the player their new role. Works on dead players. |
| `SetCustomRole( role )` | A custom role on the base role they already have (null: back to the base role). |
| `Revive( position = null, health = null, by = null, source = null )` | Brings a dead player back: next to their body, at a spawn point if it's gone, or at `position`. Health defaults to their max. Raises `PlayerRevived`. |
| `SetOutfit( clothingPaths, replaceLook = true )`, `ClearOutfit()` | See [Outfits](roles.md#outfits-and-player-models). |
| `TakeDamage( amount, attacker = null, source = null )` | A hit like any other: armor and karma apply, `PlayerTakingDamage` can change or stop it, and it can kill. Credited to `attacker`, with `source` (e.g. your deployable) as what did it. |
| `Kill()` | As the server's slay. |
| `Kick( reason )` | Not bots. |
| `Notify( text, title, color )` | A notification in the corner of their screen. |
| `SendChat( text, sender, color, icon )` | A chat line only they see. `icon` is a Material Icons name. |

</div>

## Static classes

<div class="api-table" markdown>

| Class | Members |
|---|---|
| `TTT.V1.Players` | `All`, `Alive`, `Local`, `Caller` (in an `[Rpc.Host]` method: who sent it), `WithBaseRole( role )`, `OnSide( Side or SideData )`, `FindBySteamId( id )`, `FindByName( name )` (exact, else the only partial match) |
| `TTT.V1.Round` | `State`, `IsActive`, `Number`, `SecondsInState`, `End( Side or SideData, reason = "addon" )` |
| `TTT.V1.Roles` | `All`, `Custom`, `ForBaseRole( role )`, `Get( path )`, `Find( name or path )` |
| `TTT.V1.Sides` | `All`, `Innocent`, `Traitor`, `Get( path )`, `Find( name or path )` |
| `TTT.V1.Items` | `All`, `InShop( baseRole )`, `Get( path )`, `Find( name or path )` |
| `TTT.V1.Weapons` | `All`, `InShop( baseRole )`, `Get( path )`, `Find( name, resource name or path )` |
| `TTT.V1.Messages` | `NotifyAll( text, title, color )`, `ChatAll( text, sender, color, icon )` |
| `TTT.V1.World` | `Spawn( prefabPath, position, rotation = null, owner = null )`, `OwnerOf( gameObject )`, `PlaySound( soundPath, position )`, `Explode( position, radius, damage, attacker = null, source = null )` |

</div>

`sender` is your addon's name, shown in the chat line's tag (default "Addon"); `color` tints the tag and icon;
`icon` is a name from Google's [Material Icons](https://fonts.google.com/icons), a puzzle piece by default.

### `TTT.V1.World`

<div class="api-table" markdown>

| Member | |
|---|---|
| `Spawn( prefabPath, position, rotation, owner )` | Spawns a prefab for everyone and returns it (null if there's no such prefab). It's removed at the end of the round; `Destroy()` it to remove it sooner. `owner` is credited with what it hurts (Timed Explosive, Incendiary Burner, Discombob Explosion), and a Placed Prefab Component on it gets their DNA. |
| `OwnerOf( gameObject )` | Who a deployable belongs to: the player in its Placed Prefab Component (who threw or placed it, or `Spawn`'s owner). Null if none or they've left. |
| `PlaySound( soundPath, position )` | Plays a `.sound` at a point for everyone. For a sound that loops or follows something, put a Sound Point component in a prefab instead. |
| `Explode( position, radius, damage, attacker, source )` | Explosion damage and push, like the game's grenades: full at the center, less toward the edge and through walls. No visuals or sound: spawn and play those yourself. Kills are credited to `attacker`, with `source` (e.g. the object that blew up) as what did it. |

</div>

## Events (`TTT.V1.Events`)

Subscribe with `Events.Name.Add( "key", handler )`; remove with `Events.Name.Remove( "key" )`.

<div class="api-table" markdown>

| Event | Argument | When |
|---|---|---|
| `RoundStarted` | none | The round went live; roles, custom roles and loadouts are handed out. |
| `RoundStateChanged` | `From`, `To` | Any change of `Round.State`. |
| `RoundEnding` | `WinnerSide` (settable), `Winner`, `Reason`, `Cancel` | A side is about to win (one side left: "elimination"; the time limit: "timelimit"; a map trigger: "map"; or `Round.End`'s reason). `Cancel` keeps the round going (asked again a second later while the win still holds); setting `WinnerSide` hands the win to another side. |
| `RoundEnded` | `Winner`, `WinnerSide`, `Reason`, `DurationSeconds` | A side won. |
| `PlayerJoined` / `PlayerLeft` | `Player` | Joined; about to leave (still valid). |
| `PlayerSpawned` | `Player` | Spawned with their starting loadout. |
| `PlayerTakingDamage` | `Victim`, `Attacker`, `Weapon`, `Damage` (settable), `Cancel` | A living player is about to be hit, after armor and karma. Change `Damage` or cancel the hit. Fires often: keep it cheap. |
| `PlayerDamaged` | `Victim`, `Attacker`, `Damage`, `HealthLost`, `WeaponName`, `WeaponId`, `Headshot`, `IsFriendlyFire`, `IsLethal` | Every hit. Fires often. |
| `PlayerDied` | `Victim`, `Attacker`, `WeaponName`, `WeaponId`, `Headshot`, `IsSuicide`, `IsEnvironmental`, `IsTeamKill` | Any death. `Attacker` is null for suicides and falls. |
| `PlayerRevived` | `Revived`, `Reviver`, `Source` | Revived ("defibrillator", or `Revive`'s source). |
| `PlayerRoleChanged` | `Player`, `OldRole`, `NewRole`, `Source` | A role changed mid-round (`SetRole`). |
| `PlayerHealed` | `Player`, `Amount`, `Source` | Health station, pain pills or `Heal`. |
| `ItemPurchased` | `Buyer`, `ItemName`, `WeaponPath`, `Item`, `Price` | A shop purchase. `Item` is set for a passive item. |
| `PlayerItemAdded` | `Player`, `Item`, `Purchased` | Got a passive item, bought or given. Apply its effect here. |
| `PlayerItemRemoved` | `Player`, `Item` | A passive item was removed with `RemoveItem`. Not raised when a new round clears items. |
| `BodyIdentified` | `Body`, `BodyName`, `BodyBaseRole`, `Finder`, `FirstTime` | A body was searched. |
| `ChatMessage` | `Player`, `Text`, `TeamOnly`, `Cancel` | Chat or team chat. `Cancel` stops it being sent. `!commands` the game doesn't know arrive here too; cancel one to mark it handled. |

</div>
