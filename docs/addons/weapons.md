---
title: Weapons
icon: material/pistol
---

# :material-pistol: Weapons (`.wpn` + prefab)

A weapon is two files that point at each other:

- the **`.wpn`**: its data (name, slot, shop settings);
- the **prefab**: the object you hold and drop (models, the gun's behaviour, sounds).

Copy both [templates](templates.md), then fix the two links: the `.wpn`'s **Main Prefab** points at your prefab, and
the prefab's **Weapon** component (on the root, top of the inspector, "Weapon Data (.wpn)") points at your `.wpn`.
That's the only place a prefab names its `.wpn`.

## The `.wpn`

| Field | Meaning |
|---|---|
| Name, Description | Shown in the shop and kill feed. |
| Control Hints | Key hints shown in the shop for the weapon. |
| Slot | `Melee`, `Secondary` (pistols), `Primary`, `Throwable`, `Special`, `Equipment`. One weapon per slot. |
| Randomly Spawns | Placed around the map at round start with the game's own weapons. |
| World Pickup Spawn Offset | Nudges it when spawned as a map pickup. |
| Drop On Disconnect, Can Drop Ammo | As named. |
| Icon | The weapon's icon. |
| **Is Purchasable** | Sold in shops. |
| Buy Menu Category | The shop tab: `Weapons` or `Special`. |
| **Buy Menu Type** | Which shops sell it: Traitor, Detective, Innocent (any mix). |
| Shop Tags | Tags that custom shops sell by, e.g. `jester`: any [`.shop`](shops.md#selling-another-addons-weapons-shop-tags) that accepts one sells it, even another addon's. Built-in shops ignore tags. |
| Price | In credits. |
| Limit One Purchase Per Round | Can't be bought twice in a round. |
| Shop Icon | A picture for the shop instead of the spinning 3D model. |
| Main Prefab | The prefab. |
| Ragdoll Impulse Scale / Up Bias | How hard it throws bodies. |
| Ignore Body Armor On Headshot | Armor doesn't reduce its headshots (Deagle-style). |
| Suppresses Death Sound | Victims die silently. |
| Article Is An | "an" instead of "a" in text ("an M24"). |
| Model Preview … | Framing of the shop's 3D preview. |

## The prefab

The template is a full rifle with everything but its assets. Fill in:

- **Root `Skinned Model Renderer`** and **`Model Collider`**: the world model (what lies on the floor and what others
  see you holding).
- **`ViewModel Presentation` child**: its `Skinned Model Renderer` is the first-person model, with its animation graph.
- **`Firearm Weapon Component`**:
    - *Bullet*: Base Damage, Headshot Damage Multiplier, Fire Rate (seconds between shots), Bullet Count (pellets
      per shot), Bullet Spread, damage falloff, recoil.
    - *Magazine*: Ammo, Max Ammo.
    - *Reload*: Reload Time, Empty Reload Time, Single Reload (shotgun style).
    - *Effects*: Shoot Sound, Dry Fire Sound, Muzzle Flash Prefab, ejected casing and round prefabs, Tracer Prefab Path.
    - *Identity*: Ammo Type (`Pistol`, `Magnum`, `Buckshot`, `Rifle`, `Sniper`, …): which ammo pickups it uses.
- Child objects the game finds **by name**, so keep the names: `World Muzzle`, `World Ejection`, `World Hold R`,
  `World Hold L`, and under `ViewModel Presentation`: `ViewModel Muzzle`, `ViewModel Ejection`. Move them to line up
  with your models (muzzle flash, shell ejection, where the hands go).

Your weapon is in the game as soon as the addon loads: in the shops its **Buy Menu Type** names (if **Is
Purchasable**), and in map spawns (if **Randomly Spawns**). To do something special when it hits, use the
[`PlayerTakingDamage`](api.md#events-tttv1events) event and check `e.Weapon`. To react to it being fired (a sound,
a recoil kick, a cost per shot), use [`WeaponFired`](api.md#events-tttv1events).

## Grenades

Copy the `grenade/` [template](templates.md). A grenade is three prefabs that point at each other: the one you hold
throws the second, and the second spawns the third when its fuse runs out. Its `.wpn` works like a gun's, with
**Slot** `Throwable`.

- **`template.prefab`**: the grenade you hold. Set up like a gun (root model and collider, a `ViewModel Presentation`
  child), but with a **Throw Weapon Component** in place of the Firearm one:
    - *Projectile*: **Thrown Prefab** (`template_thrown.prefab`), Throw Power, Throw Upward Boost.
    - *Timing*: when the throw lets go, how long the hand stays up after, and the viewmodel's throw animation.
    - *Fuse*: on, and time spent holding it before the throw comes off the fuse (cooking).
    - *Prepare*: the pin-pull sound.
- **`template_thrown.prefab`**: what flies: model, collider, rigidbody, and a **Timed Explosive**. **Duration** is the
  fuse in seconds. **Explosion Damage** and **Explosion Radius** make it a frag grenade (the game's smoke, fire and
  discombobulator leave them at 0). **Explosion Sound** plays where it goes off, and **Explosion Prefab**
  (`template_explosion.prefab`) spawns there.
- **`template_explosion.prefab`**: what it leaves behind: particles, lights, sounds. **Timed Destroy** removes it
  after **Time** seconds. For fire add an **Incendiary Burner**, for a push a **Discombob Explosion**.

The thrower is credited with whatever it does: the blast, the fire, the push.

## Deployables

Things a player puts in the world that then stay there, like the game's health station and decoy. The weapon
places a prefab of yours, either way:

- **Thrown**: a **Throw Weapon Component**, as for a grenade, with your deployable as the **Thrown Prefab**.
- **Stuck where they aim**: a **Prefab Attacher Weapon Component** with your deployable as **Prefab To Attach**.

Give the deployable a **Placed Prefab Component** on its root: it records who placed it, puts their DNA on it for
the DNA scanner, and credits damage it does to your weapon (the kill feed names your `.wpn`).

What it does comes from a component you write in a script (see [Scripts](scripts.md)) and add to the deployable's
prefab. Its settings can be **Properties**, set in the prefab. Everyone sees and hears what's built into the prefab
(models, particles, lights, Sound Point components), and moving it reaches everyone.

- In a **`.server.csx`**, the component runs on the host only: enough for a deployable nobody touches, like the mine
  below. It shows as missing on other players' machines; that's expected.
- In a **shared `.csx`**, the component is on every machine, like the game's own: players can use it, it can show
  effects, and its `[Sync]` properties reach everyone. See the fake health station below.

### Example: a proximity mine

```csharp
// myaddon/mine.server.csx: a mine that blows up when someone walks onto it.
public class ProximityMine : Component
{
    [Property] public float Radius { get; set; } = 80f;
    [Property] public float Damage { get; set; } = 150f;

    protected override void OnUpdate()
    {
        foreach ( var player in TTT.V1.Players.Alive )
        {
            if ( player.Position.Distance( WorldPosition ) > Radius )
                continue;

            var owner = TTT.V1.World.OwnerOf( GameObject );
            TTT.V1.World.PlaySound( "myaddon/sounds/mine.sound", WorldPosition );
            TTT.V1.World.Spawn( "myaddon/mine/mine_explosion.prefab", WorldPosition );
            TTT.V1.World.Explode( WorldPosition, Radius * 2f, Damage, attacker: owner, source: GameObject );
            GameObject.Destroy();
            return;
        }
    }
}
```

### Example: a fake health station

A usable one: a fake health station for traitors. Its prefab is a health station's with a Placed Prefab Component
and this component. It's a shared script, so it's on every machine and handles Use itself, the way the game's
station does: the player's machine sends each use to the host, and the host checks it and hurts them.

```csharp
// myaddon/fakehealthstation.csx
public class FakeHealthStation : Component, Component.IPressable
{
    /// <summary>Damage per tick. The real station heals 1 every 0.25s while Use is held.</summary>
    [Property] public float DamagePerTick { get; set; } = 1f;
    [Property] public float TickInterval { get; set; } = 0.25f;

    /// <summary>How close a player's feet have to be, like the real station.</summary>
    [Property] public float Range { get; set; } = 130f;

    TimeSince _sinceSent;
    Dictionary<ulong, RealTimeSince> _lastTick = new();

    bool Component.IPressable.CanPress( Component.IPressable.Event e ) => TTT.V1.Players.Local?.IsAlive == true;

    bool Component.IPressable.Press( Component.IPressable.Event e )
    {
        _sinceSent = 0;
        UseHost();
        return true;
    }

    bool Component.IPressable.Pressing( Component.IPressable.Event e )
    {
        if ( _sinceSent >= TickInterval )
        {
            _sinceSent = 0;
            UseHost();
        }

        return true;
    }

    // Sent by the player's machine, runs on the host. Any player can send it, so check who it is and that they're here.
    [Rpc.Host]
    void UseHost()
    {
        var player = TTT.V1.Players.Caller;
        if ( player is null || !player.IsAlive || player.Position.Distance( WorldPosition ) > Range )
            return;

        if ( _lastTick.TryGetValue( player.SteamId, out var since ) && since < TickInterval * 0.75f )
            return;

        _lastTick[player.SteamId] = 0;
        player.TakeDamage( DamagePerTick, attacker: TTT.V1.World.OwnerOf( GameObject ), source: GameObject );
    }
}
```

A script can also put deployables down itself with [`TTT.V1.World.Spawn`](api.md#tttv1world), e.g. when a passive
item is bought.
