---
title: Addons
icon: material/puzzle
---

# :material-puzzle: Making TTT Addons

An addon adds content to Trouble in Terrorist Town: weapons, passive shop items, roles, sides, shops, and scripts
that make them do things. Addons are **content and scripts only**. They can't ship `.cs` code; all logic goes in `.csx`
script files, which talk to the game through the TTT script API (`TTT.V1`).

Everything in an addon is discovered automatically. Any `.wpn`, `.item`, `.role`, `.side` or `.shop` your addon
loads shows up in the game (shops, spawns, role assignment) through its own settings, and any `.csx` script runs.
There's nothing to register.

Players can see which addons a server runs on its **Server Info** page: each Workshop addon with its title,
thumbnail and description, and the roles, sides, weapons, grenades, items and scripts it adds. An addon is found
through that content, so one with only models or sounds isn't listed.

!!! tip "Start from the templates"
    The **[Templates](templates.md)** page has a base file for every type (weapon, grenade, passive item, role,
    side, shop and a starter script), ready to download and copy into your addon.

## Guide

<div class="grid cards" markdown>

-   __[:material-file-download:{ .lg .middle } Templates](templates.md)__

    ---

    Base files for every addon type, to download and copy in

-   __[:material-pistol:{ .lg .middle } Weapons](weapons.md)__

    ---

    Guns, grenades and deployables (`.wpn` + prefab)

-   __[:material-shopping:{ .lg .middle } Passive Items](items.md)__

    ---

    Shop items with nothing to hold (`.item`)

-   __[:material-account-cog:{ .lg .middle } Roles](roles.md)__

    ---

    Custom roles, visibility, loadouts and outfits (`.role`)

-   __[:material-flag:{ .lg .middle } Sides](sides.md)__

    ---

    Who a role wins with (`.side`)

-   __[:material-storefront:{ .lg .middle } Shops](shops.md)__

    ---

    A custom role's own shop, and shop tags (`.shop`)

-   __[:material-script-text:{ .lg .middle } Scripts](scripts.md)__

    ---

    `.csx` scripts, events and worked examples

-   __[:material-api:{ .lg .middle } API Reference](api.md)__

    ---

    Everything in `TTT.V1`

-   __[:material-book-alphabet:{ .lg .middle } Glossary](glossary.md)__

    ---

    Base Role, Role and Side

</div>

## Setting up

1. Create an addon project in s&box with **Parent Package** `thieves.terrortown`.
2. Put everything under `Assets/`. Folders are up to you; a path like `myaddon/roles/jester.role` is how scripts and
   other files refer to it, so pick names you'll keep.
3. Copy in the [templates](templates.md) you need.

Paths in this guide (`roles/jester.role`, `items/speedboots.item`) are relative to your `Assets` folder.

!!! info "You can't reference the game's own files"
    The game's own files aren't in the editor's asset browser, so an addon can't point at them. The places where
    you'd need one (a built-in side, the Traitor role) are dropdowns instead, and your own files go in "Custom" fields.
