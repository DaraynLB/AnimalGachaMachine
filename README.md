# Animal Gacha Machine

A magic vending machine that dispenses a random animal. Pick a tier (Bronze, Silver, Gold or Platinum), a colonist pays that tier's price in silver and pulls the lever, and an animal from that tier poofs into existence next to the machine in a small cloud of sparkles. Every so often a draw gets lucky: a free second animal, or a rare golden token you can keep and spend later on a free draw from any tier. Any animal in the game can come out, including DLC and modded animals and insects; some special cases, such as bosses, creatures that attack on sight, creatures with no market value and every creature from a few mods whose animals tend to be dangerous surprises, are off until you tick them in the mod options.

The full product requirements are in [docs/PRD.md](docs/PRD.md).

## The machine

Build it from Architect, Misc, with no research: 500 wood, 500 silver, 500 stone blocks and 500 metal. You pick the stone, then the metal. It needs no power.

Tier prices, tier value ranges, the lucky drop chances, how animals arrive and which animals are in the pool can all be changed in the mod options. The list of animals there can be sorted by tier or by mod and name, and filtered by source, tier and name.

## How animals arrive

The mod options offer four choices, for every animal the machine gives. The message or letter says when one is stunned or enraged.

- **Neutral** (the default): a wild animal that is not hostile.
- **Stunned**: it can't move or act for about 8 seconds at normal speed, then behaves normally.
- **A chance of stunned or enraged**: the higher the tier, the higher the chance. By default enraged is 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum, stunned is the same again, and otherwise it arrives neutral. You can change both numbers for each tier; a tier's two add up to at most 100%.
- **Enraged**: it arrives in the manhunter state.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- No DLC needed. DLC animals join the pool when their DLC is active.

## Credits

Built with the help of Claude (Anthropic).
