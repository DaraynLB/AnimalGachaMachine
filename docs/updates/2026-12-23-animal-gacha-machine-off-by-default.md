# Animal Gacha Machine: Progress Update, December 23 (third test version)

## What we're building

A magic vending machine for your colony. A colonist pays silver and pulls the lever, and a random animal poofs into existence next to the machine. This version adds the list of mods whose creatures start switched off.

## What we tested today

- Creatures from a listed mod starting switched off, and saying why
- Ticking them back on, one at a time or with Include All
- Every automated test, with all the DLCs and with the base game only
- How everything looks in the game
- A review for correctness and one for safety

The automated tests use stand-in creatures for the four mods, so please check the real ones in your game.

## Issues we found (and fixed)

- Only small wording fixes in our own notes. The reviews found nothing that changes what you play.

## Decisions you made today

- Creatures from these mods start switched off: Isekai Creatures, ISEKAI Monster Addon, [RH2] Faction: V.O.I.D. and Alien: Xenomorphs.
- The Steam page will name them and ask players to report any other mod that needs it.

## Good to know

- Creatures from the listed mods switch off even if they were on before. The exception: one that was already switched off, and that you ticked on yourself, stays on.
- A creature that was already off for another reason, such as being a boss or attacking on sight, still shows that reason.
- You can still tick any of them on.

## Where this leaves the Animal Gacha Machine

The third test version is ready. Once you're happy with it, the next step is the release.
