# Contract: What the player sees

All text is in `Languages/English/Keyed/AnimalGachaMachine.xml` or in the Defs. "Silver tier" and
"<n> silver" are always written that way, so the tier and the money never read the same.

## Build menu

Architect → Misc → **gacha machine**. Clicking it lists the stone types, those on the map first.
Picking one opens the game's metal menu. Then place it.

## Orders tab

Add bill lists 8 orders, in this order:

- "Bronze tier draw (100 silver)", then Silver, Gold and Platinum with their prices
- "Bronze tier draw (golden token)", then Silver, Gold and Platinum

An empty tier's two orders are greyed out: "… (no animals in this tier: check the mod options)".
An order already placed for an empty tier shows the same reason under it.

When another mod has changed the game's Bills tab, that version is shown instead of ours (R22). In
it an empty tier isn't greyed out; the placed order waits and shows the reason.

## Machine panel (when selected)

Two lines after the game's own: "Pulls in this colony: {N}" and "Pulls since the last golden token: {N}".

## Warning pop-up

Once per colony, when the first machine is finished. Title: "Gacha machine". One button, the game's
own OK. The text is the customer's, word for word:

> It is highly recommended to look over the list of creatures the machine pulls from in the mod
> options menu before playing. Not all mod authors include prices on their creatures, the mod cannot
> account for every creature and every mod, and it is entirely possible a rather nasty surprise could
> come out if you are not careful. You can also adjust the price of each tier there to suit your mod
> list. Selection and pricing may vary! All purchases are final! No refunds.

## Mood

"It's not gambling", with the description "Just one more pull. I'll win big this time!" Both are the
customer's. +1 per pull, up to +10.

## Results

| Event | Text |
|---|---|
| Normal draw (message) | "{ANIMAL} came out of the gacha machine ({TIER} tier)." |
| Second animal (letter) | title "Lucky draw!"; "Buy one, get one free! The gacha machine gave you {ANIMAL1} and {ANIMAL2} ({TIER} tier)." |
| Token (letter) | title "Golden token!"; "The gacha machine gave you {ANIMAL} ({TIER} tier) and a golden token. Use it at the machine for a free draw from any tier." |
| Both (letter) | title "Jackpot!"; one letter naming both animals and the token |
| Draw failed, payment returned (message) | "The gacha machine jammed. The payment was returned." |
| Normal draw, stunned (message) | "{ANIMAL} came out of the gacha machine ({TIER} tier), stunned for a moment." |
| Normal draw, enraged (message, the game's small-threat kind) | "{ANIMAL} came out of the gacha machine ({TIER} tier), and it's enraged!" |
| Lucky draw (letter), one extra line per animal | stunned: "{ANIMAL} is stunned for a moment." Enraged: "Careful: {ANIMAL} is enraged!" |
| Prize vanished and was replaced (message) | "{ANIMAL} vanished as soon as it came out. The gacha machine gave you {NEW ANIMAL} instead ({TIER} tier)." If the new one is stunned or enraged, the matching extra line follows |
| Paid prize vanished, no replacement (message) | "{ANIMAL} vanished as soon as it came out, and the gacha machine had nothing to replace it. The payment was returned." |
| Free second animal, or the animal of a draw that cost nothing, vanished, no replacement (message) | "{ANIMAL} vanished as soon as it came out, and the gacha machine had nothing to replace it." |

Letters are positive and jump to the animal. Animal names use the game's label for the kind.

## Mod options

**Tiers and chances**: for each tier its price, the value it starts at (Bronze starts at 0), its
second animal chance and how many included animals it has; the golden token chance; how animals
arrive; and Reset to defaults (asks first). The four second animal chances are a column of number
fields in whole percent (0 to 100), "Second animal (%)", so the tab still fits without scrolling.

How animals arrive ("Animals arrive") is a button with four choices: "Neutral", "Stunned",
"A chance of stunned or enraged", "Enraged". With the third chosen, a small line under it gives the
chances: "Enraged: Bronze 5%, Silver 10%, Gold 15%, Platinum 20%. Stunned: the same again." The
numbers come from `GachaDefaults`.

A small note, always shown: "Tiers go by the usual value of each kind of animal. The one you get can
be worth more or less, depending on its age and health."

Under the Platinum row, a small note, always shown (key `AGM_Option_PlatinumNote`):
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
| Its mod is on the off-by-default list | "left out: its mod is off by default" |
| No market value listed, or 0 | "left out: no market value" |

A creature that fits several shows the first one in this order.

Changes apply when the window closes.
