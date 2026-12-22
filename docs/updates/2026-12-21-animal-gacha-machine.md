# Animal Gacha Machine: Progress Update, December 21 (first test version)

## What we're building

A magic vending machine for your colony. A colonist pays silver and pulls the lever, and a random animal poofs into existence next to the machine. There are four tiers: Bronze (75 silver), Silver (200), Gold (450) and Platinum (1,500). Now and then a draw gets lucky: a second animal for free, a golden token to keep for a free draw later, or both.

The first test version is ready for you to try.

## What we tested today

- Building the machine, ordering draws, paying, and the animals arriving calm and wild
- Lucky draws and golden tokens
- The mod options: prices, tier limits, chances, moving animals between tiers and leaving animals out
- Bosses and creatures that attack on sight being off by default, including a check with the three ISEKAI mods
- How everything looks in the game, compared with the pictures you approved
- A separate review for correctness and one for safety

All automated tests pass.

## Issues we found (and fixed)

- Nearly every creature in the two ISEKAI creature mods attacks on sight, so a drawn one could down your colonist. These are now off by default.
- The build button's picture stuck out above its button. It fits now.
- Both reviews found a few smaller things, which we fixed before this version.

## Decisions you made today

- Platinum stays as it is. The mod options have a note that the thrumbo is the only animal from the game itself in that tier.
- Bosses from other mods are off by default. You can switch them on.
- Creatures that attack on sight are off by default, and the options say why.
- The art: the vending machine turned a little, the golden paw token with glints, and the gold-white sparkle.

## Good to know

- The ISEKAI metal slimes only run away, but they are still left out, and the options give "attacks colonists on sight" as the reason. You can tick them back on.
- A boss from another mod that doesn't mark itself as a boss in a way we can detect will still be in the machine. You can untick it.

## Where this leaves the Animal Gacha Machine

It is waiting for your playtest. We have not tried it together with your full mod list, and a few things can only be checked by hand, such as how the lucky draw sounds. Once you're happy with it, the next step is the release.
