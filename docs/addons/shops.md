---
title: Shops
icon: material/storefront
---

# :material-storefront: Shops (`.shop`)

A custom role normally buys from one of the built-in shops: Traitor, Detective or Innocent. A `.shop` gives it a shop
of its own. The [role](roles.md) picks it with **Shop** → `Custom` and your `.shop` in **Custom Shop**.

| Field | Meaning |
|---|---|
| Includes | Also sell everything these built-in shops sell: Traitor, Detective, Innocent (any mix, or none). This brings in their radar, body armor, disguiser and defuser too. |
| Weapons | Your addon's own `.wpn` files that it sells. |
| Items | Your addon's own `.item` files that it sells. |
| Accepts Tags | Also sell every `.wpn` and `.item`, from any addon, that has one of these in its **Shop Tags**. Case doesn't matter. See [below](#selling-another-addons-weapons-shop-tags). |

!!! warning "Is Purchasable still counts"
    A weapon or item is only sold if its **Is Purchasable** is on (the templates ship with it off). Leave its
    **Buy Menu Type** (`.wpn`) or **Shops** (`.item`) empty and it's sold only by the `.shop`s that list it or accept
    its tags.

- **Credits:** set **Starting Credits** under Economy on the role. A role built on Innocent starts with none. Credits
  awarded during the round still follow the base role.
- The shop is shown in the role's color.
- A role with Shop `Custom` but no `.shop` picked has no shop.

## Selling another addon's weapons: Shop Tags

An addon can't reference another addon's files, so a `.shop` can't list another addon's weapons. Tags connect them
instead:

- **Addon A** makes a Jester role. Its `jester.shop` has **Accepts Tags** `jester`.
- **Addon B** makes a weapon for jesters. Its `.wpn` has **Shop Tags** `jester` and Is Purchasable on.

The Jester's shop now sells B's weapon. Neither addon refers to the other: if A isn't installed, the tag just matches
nothing. B can still tick **Buy Menu Type** as usual to sell the weapon in the built-in shops too.

Tags only ever add to a shop, and they live in the files, so the result is the same whatever order addons load in.
The built-in shops ignore tags; they go by Buy Menu Type and Shops.

!!! tip "Pick common tags"
    Tags are plain text, so they only work if addons agree on them. Prefer a common word over your addon's name:
    `jester` for Jester-like roles, `killer` for roles that have to kill everyone (a Serial Killer), `neutral` for
    roles on no one's side.

## Examples

- *Jester shop*: Includes nothing, Accepts Tags `jester`. The role sets Starting Credits 1.
- *Serial Killer shop*: Includes `Traitor`, plus your own knife in Weapons, Accepts Tags `killer`. It sells the
  traitor stock, your knife, and any addon's `killer` weapons.
