---
title: Templates
icon: material/file-download
---

# :material-file-download: Templates

Start from the templates: there's a base file for every addon type.

[:material-folder-zip: Download all templates (.zip)](downloads/ttt-addon-templates.zip){ .md-button .md-button--primary download }

The zip contains a `templates/` folder. Extract it into your addon's `Assets` folder so the templates sit at
`Assets/templates/`.

| Template | What it is |
|---|---|
| [`weapon/template.wpn`](downloads/templates/weapon/template.wpn){ download } + [`weapon/template.prefab`](downloads/templates/weapon/template.prefab){ download } | A gun. The prefab is a full working rifle setup with every model, sound and effect left empty for you to fill in. See [Weapons](weapons.md). |
| `grenade/`: [`template.wpn`](downloads/templates/grenade/template.wpn){ download }, [`template.prefab`](downloads/templates/grenade/template.prefab){ download }, [`template_thrown.prefab`](downloads/templates/grenade/template_thrown.prefab){ download }, [`template_explosion.prefab`](downloads/templates/grenade/template_explosion.prefab){ download } | A grenade: the `.wpn`, the grenade you hold (`template.prefab`), what's thrown (`template_thrown.prefab`) and what it leaves behind (`template_explosion.prefab`). Models, sounds and effects are empty. See [Grenades](weapons.md#grenades). |
| [`item/template.item`](downloads/templates/item/template.item){ download } | A passive shop item. See [Passive Items](items.md). |
| [`role/template.role`](downloads/templates/role/template.role){ download } | A custom role. See [Roles](roles.md). |
| [`side/template.side`](downloads/templates/side/template.side){ download } | A side (who a role wins with). See [Sides](sides.md). |
| [`shop/template.shop`](downloads/templates/shop/template.shop){ download } | A custom role's own shop. Empty until you fill in its stock. See [Shops](shops.md). |
| [`scripts/hello_world.server.csx`](downloads/templates/scripts/hello_world.server.csx){ download } | A server script with an event, a chat line and a chat command. See [Scripts](scripts.md#a-first-script). |

Copy the ones you need into your addon's `Assets` folder, rename them, and change them in the editor.

!!! note "The templates start switched off"
    So they don't show up in games while you work, the `.wpn` and `.item` aren't for sale (**Is Purchasable** off)
    and the `.role` isn't handed out (**Enabled** off). Turn those on when yours is ready. The `.shop` does nothing
    until a role picks it.

!!! warning "Moving or renaming the weapon templates"
    The templates' weapon paths assume they sit at `templates/weapon/` and `templates/grenade/` in your addon. If you
    move or rename them, fix the links:

    - the `.wpn`'s **Main Prefab**, and the prefab's **Weapon** component (its `.wpn`);
    - for the grenade, also the Throw Weapon Component's **Thrown Prefab** and the Timed Explosive's **Explosion Prefab**.
