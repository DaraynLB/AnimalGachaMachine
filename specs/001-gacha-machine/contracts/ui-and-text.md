# Contract: What the player sees

All text is in `Languages/English/Keyed/AnimalGachaMachine.xml` or in the Defs. "Silver tier" and
"<n> silver" are always written that way, so the tier and the money never read the same.

## Build menu

Architect → Misc → **gacha machine**. Clicking it lists the stone types, those on the map first.
Picking one opens the game's metal menu. Then place it.

## Orders tab

Add bill lists 8 orders, in this order:

- "Bronze tier draw (75 silver)", then Silver, Gold and Platinum with their prices
- "Bronze tier draw (golden token)", then Silver, Gold and Platinum

An empty tier's two orders are greyed out: "… (no animals in this tier: check the mod options)".
An order already placed for an empty tier shows the same reason under it.

## Results

| Event | Text |
|---|---|
| Normal draw (message) | "{ANIMAL} came out of the gacha machine ({TIER} tier)." |
| Second animal (letter) | title "Lucky draw!"; "Buy one, get one free! The gacha machine gave you {ANIMAL1} and {ANIMAL2} ({TIER} tier)." |
| Token (letter) | title "Golden token!"; "The gacha machine gave you {ANIMAL} ({TIER} tier) and a golden token. Use it at the machine for a free draw from any tier." |
| Both (letter) | title "Jackpot!"; one letter naming both animals and the token |
| Draw failed, payment returned (message) | "The gacha machine jammed. The payment was returned." |

Letters are positive and jump to the animal. Animal names use the game's label for the kind.

## Mod options

**Tiers and chances**: for each tier its price and the value it starts at (Bronze starts at 0),
the two chances as percentages, how many included animals each tier has, and Reset to defaults
(asks first). Under the Platinum row, a small note, always shown (key `AGM_Option_PlatinumNote`):
"With the default settings, the thrumbo is the only animal from the game itself in Platinum. You can
move other animals there on the Animals tab."

**Animals**: source drop-down ("All sources", Base game, DLCs, mods), Include All and Exclude All
for the chosen source, a name search, and a scrolling list. Each row: tick box, icon, name, market
value, tier button (Auto or one of the four), a mark if moved by hand, and the reason if it's a
special case and it isn't ticked on. With "All sources" chosen, Include All and Exclude All are disabled. Include All also
ticks that source's special cases, because the player asked for all of them.

The reasons, one per special case:

| Special case | Reason shown |
|---|---|
| Dryad | "left out: bound to a gauranlen tree" |
| Boss creature | "left out: a boss creature" |
| Alpha thrumbo | "left out: appears only in its own quest" |
| Creature its mod makes attack on sight | "left out: attacks colonists on sight" |

Changes apply when the window closes.
