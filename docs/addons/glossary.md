---
title: Glossary
icon: material/book-alphabet
---

# :material-book-alphabet: Glossary: roles

Base Role
:   One of the three built-in roles every player is at heart: Innocent, Traitor or Detective. Game rules such as team
    chat, traitor gear and credit awards go by it. A custom [Role](roles.md) can override its Side, its shop and who
    can see it.

    _Avoid_: team (in code, `TeamEnum` is the base role)

Role
:   What a player is told they are at round start: their Base Role's own `.role`, or a custom `.role` built on a Base
    Role (the game's or an addon's) that adds a name, color, credits, loadout and optionally its own Side.

Side
:   Who a player wins with, as a [`.side`](sides.md) file. Players on the same Side are teammates; killing one is a
    team kill. On a Side whose teammates see each other (the traitors'), they see each other's Roles. Innocents and
    Detectives share the innocent Side, Traitors have theirs, and a custom Role can pick any other, such as a
    Jester's. A Side that wins by elimination wins when it's the only one with players alive; a neutral Side never
    blocks a win and only wins when a script ends the round for it.

    _Avoid_: team, faction, alignment
