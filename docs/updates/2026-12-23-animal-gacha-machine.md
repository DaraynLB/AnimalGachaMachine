# Animal Gacha Machine: Progress Update, December 23 (second test version)

## What we're building

A magic vending machine for your colony. A colonist pays silver and pulls the lever, and a random animal poofs into existence next to the machine. This version has the changes you asked for after trying the first one, and fixes for what you found.

## What we tested today

- The new prices and second animal chances
- The warning pop-up, the pull counter and the mood from pulling the lever
- All four ways an animal can arrive: neutral, stunned, a chance of either, or enraged
- Creatures with no market value starting switched off
- Sorting and filtering the animal list by tier
- A prize that vanishes being replaced
- The compact bill menu mod, and some of the creature mods involved in what you reported
- How everything looks in the game
- A review for correctness and one for safety

The automated tests pass with all the DLCs and with the base game only.

## Issues we found (and fixed)

- A lucky draw could name a creature that removed itself as soon as it appeared. The machine now draws a replacement and tells you, or returns the payment if there is nothing to replace it with.
- Creatures with no market value were in the Bronze tier, including ones that attacked. They now start switched off.
- The compact bill menu from your mod now works on the machine.

## Decisions you made today

- New prices: Bronze 100, Silver 1,000, Gold 2,500, Platinum 4,500. A golden token is now worth 2,250.
- A second animal is rarer in higher tiers: 10%, 7%, 5% and 3%. The golden token stays at 1%.
- A warning pop-up, in your words, when a colony's machine is built.
- "It's not gambling": +1 mood for each pull, up to +10, each fading after a day.
- A pull counter on the machine.
- A choice of how animals arrive, with "Neutral" as the default, and your own chances for the mixed choice.
- Sorting the animal list by tier.
- Discount days come in an update after release.

## Good to know

- The pull counter starts at zero with this version.
- With your compact bill menu, a tier with no animals isn't greyed out in the list you add from. The order waits and says why, and no silver is spent.
- The second panel you saw beside the bill list, showing ten times the price, is not fixed: we haven't found which mod draws it. The real price is right.
- The machine can't recognise every dangerous creature, so it is still worth looking through the list.

## Where this leaves the Animal Gacha Machine

The second test version is ready for your playtest. Once you're happy with it, the next step is the release.
