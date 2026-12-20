---
title: Passive Items
icon: material/shopping
---

# :material-shopping: Passive Items (`.item`)

A passive item is bought once and kept for the round, with nothing to hold (like body armor or speed boots). The
`.item` is only the shop entry; **what it does comes from your script.**

| Field | Meaning |
|---|---|
| Name, Description | Shown in the shop. |
| Icon | The shop tile, and the icon in the owner's health card while they have it. |
| Preview Model | Optional: a model the shop shows turning, instead of the icon. |
| **Is Purchasable** | Sold in shops. Off: only scripts can give it (`GiveItem`). |
| **Shops** | Which shops sell it: Traitor, Detective, Innocent (any mix). A role's own shop counts, so a role with the Detective shop sees Detective items. |
| Shop Tags | Tags that custom shops sell by, e.g. `jester`: any [`.shop`](shops.md#selling-another-addons-weapons-shop-tags) that accepts one sells it, even another addon's. Built-in shops ignore tags. |
| Price | In credits. |
| Show On Hud | Show its icon in the owner's health card. |

It shows in the **Passive** tab. Items last until the round ends, through death and revives; a new round starts
everyone without them.

## Giving it an effect

Give it its effect in `PlayerItemAdded` (bought or given), and undo it in `PlayerItemRemoved` if a script takes it
away:

```csharp
// scripts/speedboots.server.csx, for items/speedboots.item
TTT.V1.Events.PlayerItemAdded.Add( "speedboots.add", e =>
{
    if ( e.Item?.ResourcePath == "items/speedboots.item" )
        e.Player.SetSpeedMultiplier( e.Player.SpeedMultiplier * 1.3f );
} );

TTT.V1.Events.PlayerItemRemoved.Add( "speedboots.remove", e =>
{
    if ( e.Item?.ResourcePath == "items/speedboots.item" )
        e.Player.SetSpeedMultiplier( e.Player.SpeedMultiplier / 1.3f );
} );
```

See [Scripts](scripts.md) for how scripts work, and the [API Reference](api.md#events-tttv1events) for every event.
