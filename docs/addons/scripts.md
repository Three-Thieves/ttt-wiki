---
title: Scripts
icon: material/script-text
---

# :material-script-text: Scripts (`.csx`)

Scripts are C# files in your addon's `Assets` folder. They load with the addon, and reload when you save them.

There are two kinds, by name:

- **`name.server.csx`** runs on the host. Game logic goes here: events, roles, ending the round.
- **`name.csx`** (shared) is sent to every player and runs on their machine too. Use it for components that need to
  be on every machine: things players use, effects they see. Its top-level code runs everywhere as well, so keep
  event subscriptions and other game logic in a `.server.csx`.

## Shared scripts and the host

A shared script's component talks to the host the way the game's own components do:

- **`[Rpc.Host]`** on a method: calling it on a player's machine runs it on the host. In it,
  `TTT.V1.Players.Caller` is the player who sent it. Any player can send it, with anything in its arguments, so
  check they're allowed: alive, close enough, not too often. Then make the change (damage, credits, roles) there.
- **`[Rpc.Broadcast]`**: runs on every machine. Use it from the host for effects and sounds.
- **`[Sync( SyncFlags.FromHost )]`** on a property: the host sets it and every machine sees the value.

Changes made through `TTT.V1` only count on the host, so do them in an `[Rpc.Host]` method or a `.server.csx`.

!!! danger "Don't give away roles on a player's machine"
    On a player's machine, another player's `Role`, `BaseRole` and `Side` are their real ones, hidden or not, so
    don't show them there: you'd give away who the traitors are.

## A first script

This is the `hello_world.server.csx` [template](templates.md).

```csharp
// scripts/hello_world.server.csx
TTT.V1.Messages.ChatAll( "Hello World addon loaded!", "Hello World", Color.Cyan, "waving_hand" );

TTT.V1.Events.RoundStarted.Add( "helloworld.roundstart", () =>
{
    foreach ( var player in TTT.V1.Players.All )
        player.SendChat( $"Hello {player.Name}! You're {player.RoleName} this round.", "Hello World", Color.Cyan, "waving_hand" );
} );

TTT.V1.Events.ChatMessage.Add( "helloworld.command", e =>
{
    if ( !e.Text.Trim().Equals( "!hello", StringComparison.OrdinalIgnoreCase ) )
        return;

    e.Cancel = true;   // don't send "!hello" to everyone
    e.Player.SendChat( "Hello back!", "Hello World", Color.Cyan, "waving_hand" );
} );
```

## Rules of thumb

- **Subscribe with a key** (`"myaddon.something"`). Saving the script runs it again; the same key replaces your old
  handler instead of adding a second one. Prefix keys with your addon's name so they don't clash with other addons.
- **Look resources up when you use them**, not once at the top of the script: a script can load before your
  addon's `.role`/`.side`/`.item` files do.

    ```csharp
    TerrorTown.RoleData Jester() => TTT.V1.Roles.Get( "roles/jester.role" );
    ```

- **Use `TTT.V1`.** Scripts can reach other game types, but those can change in any update; the API won't. Some
  engine APIs aren't available to scripts at all (for example `ResourceLibrary` and `GameMode.Instance`), which is
  why the API has its own lookups (`TTT.V1.Roles.Get`, `TTT.V1.Items.Get`, …), and takes prefabs and sounds by path
  (`TTT.V1.World.Spawn`, `TTT.V1.World.PlaySound`).
- **No top-level `const`.** Use a method (`string Path() => "…";`) or a `var`.
- **No `GetType()`**, and a lambda whose types can't be worked out from where it's used won't compile ("cannot infer
  an unambiguous compatible delegate signature"). Write a `foreach` loop instead.
- A handler that throws is logged and skipped; it never breaks the game or other handlers.
- **Renaming a script**, or moving a component from one script to another, briefly has it declared twice; the new
  file fails to load until you save it again. If its component then shows as missing on a prefab, save the prefab
  too.
- Check `player.IsValid` before using a player you kept from an earlier event: they may have left.

## Settings server staff can change

`TTT.V1.Settings` gives your addon settings that server staff change in-game, in the **Mod Menu** under **Server >
Addons** (with the same permission as the Rules). Players see them on the Server Info page. The server saves
changed values and keeps them across restarts.

Declare each one in the script's top-level code and read `.Value` when you need it (it's cheap):

```csharp
// scripts/bounty.server.csx
var bounty = TTT.V1.Settings.Int( "bounty.credits", "Credits per kill", 1, min: 0, max: 5,
    description: "Credits a traitor gets for each kill." );
var announce = TTT.V1.Settings.Bool( "bounty.announce", "Tell the killer", true );

TTT.V1.Events.PlayerDied.Add( "bounty.kill", e =>
{
    if ( e.Attacker is null || e.IsSuicide || e.Attacker.BaseRole != TTT.V1.BaseRole.Traitor || bounty.Value == 0 )
        return;

    e.Attacker.GiveCredits( bounty.Value );
    if ( announce.Value )
        e.Attacker.SendChat( $"+{bounty.Value} credits", "Bounty", Color.Yellow, "paid" );
} );
```

- `Bool( id, label, default )`, `Int( id, label, default, min, max, step: 1 )`,
  `Float( id, label, default, min, max, step: 0.01 )`, `Text( id, label, default )` (up to 256 characters). Each
  also takes `description` and `applies`.
- **Ids** are `youraddon.setting`: lowercase letters, digits, `_` and `.`. The part before the first `.` is the
  heading the setting is listed under (until the Workshop title is known), so start every id with your addon's
  name.
- **`applies`**: `SettingApplies.Now` (default) takes effect at once. `SettingApplies.NextRound` makes a change
  made during a round wait for the next one; use it for anything that would change the round in progress.
- **`Changed`**: an event that fires with the new value, on the server and on every player's machine:
  `bounty.Changed.Add( "bounty.changed", v => … )`.
- Saving the script declares the setting again; it keeps its value and its `Changed` handlers.
- Values are always the server's, so a shared script on a player's machine reads what the server runs.
- A bad declaration (an invalid id, `min` not below `max`, one of the game's own setting names) logs a warning, and
  the setting stays at its default.

## Example: a Jester

`sides/jester.side` has Wins By Elimination off. `roles/jester.role` is built on Innocent, with Side `Custom` →
`sides/jester.side` and Shown To: Traitors as `Itself`.

```csharp
// scripts/jester.server.csx
TerrorTown.RoleData Jester() => TTT.V1.Roles.Get( "roles/jester.role" );
TerrorTown.SideData JesterSide() => TTT.V1.Sides.Get( "sides/jester.side" );

// The Jester can't hurt anyone.
TTT.V1.Events.PlayerTakingDamage.Add( "jester.harmless", e =>
{
    if ( e.Attacker is not null && e.Attacker != e.Victim && e.Attacker.CustomRole is { } role && role == Jester() )
        e.Cancel = true;
} );

// Whoever kills the Jester hands them the round.
TTT.V1.Events.PlayerDied.Add( "jester.win", e =>
{
    if ( e.Victim?.CustomRole is { } role && role == Jester() && e.Attacker is not null && e.Attacker != e.Victim )
        TTT.V1.Round.End( JesterSide(), "jester killed" );
} );
```

## Example: a Wrath (changing role mid-round)

```csharp
// An Innocent killed by another Innocent comes back as a Traitor.
TTT.V1.Events.PlayerDied.Add( "wrath", e =>
{
    if ( e.Victim?.CustomRole?.Name != "Wrath" || e.Attacker?.Side != TTT.V1.Side.Innocent ) return;

    e.Victim.SetRole( TTT.V1.Roles.ForBaseRole( TTT.V1.BaseRole.Traitor ), source: "Wrath" );
    e.Victim.Revive( health: 50, source: "Wrath" );
    e.Victim.SendChat( "You were betrayed. You're a Traitor now.", "Wrath", Color.Red, "local_fire_department" );
} );
```

## Example: a Clown (stopping a win)

```csharp
// When the round would end with the Clown alive, they wake up as a killer instead.
TTT.V1.Events.RoundEnding.Add( "clown", e =>
{
    var clown = TTT.V1.Players.Alive.FirstOrDefault( p => p.CustomRole?.Name == "Clown" );
    if ( clown is null ) return;

    e.Cancel = true;
    clown.SetRole( TTT.V1.Roles.Find( "Clown (Awake)" ), source: "Clown" );   // a role on its own elimination side
    TTT.V1.Messages.NotifyAll( "The Clown has woken up.", "Clown", Color.Red );
} );
```

For deployables written as script components (a proximity mine, a fake health station), see
[Weapons → Deployables](weapons.md#deployables).
