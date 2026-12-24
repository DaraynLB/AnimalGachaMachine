# Animal Gacha Machine — Product Requirements Document

**Status:** Approved by the customer on 2026-12-20.

_Draft, written 2026-12-18. Modelled on TattooMagic's docs/PRD.md. Product level only: what the player experiences and why. Technical decisions belong in the specs._

## 1. Summary

A magic vending machine that dispenses a random animal. You pick a tier (Bronze, Silver, Gold or Platinum), a colonist pays that tier's price in silver and pulls the lever, and an animal from that tier poofs into existence next to the machine in a small cloud of sparkles. Every so often a draw gets lucky: a free second animal, or a rare golden token you can keep and spend later on a free draw from any tier. Any animal in the game can come out, including DLC and modded animals and insects. Target version and dependencies are listed in section 4.

## 2. Goals

- A fun, slightly addictive way to spend silver: every pull is a little gamble with an exciting reveal.
- Access to animals you might never see on your map, from cheap critters to thrumbos.
- Works with whatever animals the player has installed, and lets the player fix tiers that don't feel right.

## 3. Non-Goals (v1)

- No tame or bonded animals out of the machine. Everything arrives wild and has to be tamed.
- No hostile or manhunting animals from a draw.
- No research, no cooldown and no daily cap on draws. Silver is the only limit.
- No choosing a specific animal. You choose a tier, not the animal.

## 4. Target Platform & Dependencies

| Item | Decision |
|---|---|
| RimWorld version | 1.7 only (studio policy) |
| Hard dependency | Harmony (the 1.7 version) |
| Soft dependency | None planned. Modded animals are supported as a core feature (section 7). |
| DLC dependency | None required. DLC animals join the pool when the DLC is active. |

_Technical note, 2026-12-21:_ the vending machine look needs no DLC: the ancient vending machine is a base game object. The machine has new art of our own, a cleaned-up, working version of it (the customer's choice; see the v1 spec), so the question about it in section 9 is settled. The mod targets `net10.0` and Harmony 3.0, and adds no Harmony patches in v1.

_Technical note, 2026-12-23:_ the second playtest build adds one Harmony patch, so that orders placed through another mod's version of the Bills tab follow the machine's own rules.

## 5. Core Mechanic

### 5.1 Getting the machine
- Available from the start, no research needed.
- Build cost: 500 wood, 500 stone blocks (any kind), 500 metal (any metal, e.g. steel) and 500 silver.
- It uses the look of the vending machine already in the game.

### 5.2 Tiers
- Every animal is sorted into one of four tiers by its market value: **Bronze, Silver, Gold, Platinum**. Cheap critters are in Bronze, and big-ticket animals like thrumbos are in Platinum.
- Each tier has its own price in silver.
- In the mod options you can manually move any animal to a different tier. This helps with modded animals, whose prices can be odd.

### 5.3 Making a draw
- You choose a tier at the machine. A colonist walks over, pays that tier's price in silver, and pulls the lever. It works like a job at a workbench, not a button you click from anywhere.
- You get one random animal from that tier.
- No limit on draws beyond your silver.

### 5.4 What comes out
- The animal poofs in next to the machine with a small cloud of sparkles.
- It arrives **wild and neutral**: not tame and not hostile. Your handlers tame it as usual.
- Age and gender are fully random, so babies and elderly animals are possible.
- A message says what you got and from which tier.

### 5.5 Lucky drops
- **Buy one, get one free:** 10% chance per draw. You get a second animal from the same tier at no cost.
- **Golden token:** 1% chance per draw. It's an item you keep. Later, it pays for one free draw from any tier, Platinum included.
- Lucky drops get a bigger fanfare than a normal draw.
- Both chances can be changed in the mod options.

### 5.6 Mod options
- Move animals between tiers.
- Change the buy-one-get-one chance (default 10%) and the golden token chance (default 1%).
- Change the price per draw for each tier.
- Change the market value range for each tier. Animals are sorted again to match, and any manual tier moves are kept.
- **Choose which animals are in the pool.** Pick where animals come from (the base game, a DLC or a mod) from a drop-down list, then **Include All** or **Exclude All** for that source, or tick animals on and off one by one. For example: pick an animal mod, hit Exclude All, then tick just the one animal from it you still want. Excluded animals never come out of the machine, including from buy-one-get-one and golden token draws. By default every animal is included.
- Every option has a sensible default, so the mod plays well without touching any settings.

## 6. Starter Content (v1)

_Draft for review. Both the prices and the value ranges are defaults that the player can change in the mod options (section 5.6)._

| Tier | What's in it | Price per draw (default) |
|---|---|---|
| Bronze | Lowest market value animals | _Default to decide_ |
| Silver | Low to mid value | _Default to decide_ |
| Gold | Mid to high value | _Default to decide_ |
| Platinum | Highest value (e.g. thrumbos) | _Default to decide_ |

## 7. Compatibility

- **Modded animals are a first-class requirement.** Animals from other mods enter the pool automatically and get sorted into tiers by market value. The mod options can move them, or leave them out of the pool entirely.
- DLC animals are included when that DLC is active, and the mod works without any DLC.

## 8. Success Criteria

- Loads cleanly with no errors in the dev console, with and without DLCs and animal mods.
- The machine can be built from the start for the listed cost.
- A colonist pays the right price and pulls the lever, and a random animal from the chosen tier appears next to the machine, wild, neutral, with random age and gender.
- The sparkle effect and the "what you got" message appear on every draw, with a bigger fanfare for lucky drops.
- Buy-one-get-one and golden token drops happen at roughly the set chances. The golden token can be kept and later spent on a free draw from any tier.
- Changes in the mod options (tier moves, drop chances, tier prices, tier value ranges, included and excluded animals) take effect in game.
- An excluded animal never comes out of a draw. Include All / Exclude All for a source and individual ticks both work, and an animal ticked back in after Exclude All is drawn as normal.

## 9. Open Questions

- **Default price per tier, and default market value range for each tier.** Both can be changed in the mod options, so only the starting values are a balance call. We decide, and the customer reviews them in the proposal.
- **Where the token is used:** we assume you choose "use golden token" at the machine and a colonist carries the token over, like paying silver. To confirm.
- **Special-case animals:** the customer wants every animal, insects included. We'll check for any that only exist in special events or story moments and raise them if they'd behave oddly. We decide, and the customer confirms.
- **Vending machine look:** whether the existing vending machine art comes from a DLC, and what to use if that DLC isn't installed. We decide.
- **A tier with no animals left:** if exclusions empty a whole tier, we assume that tier can't be chosen at the machine (with a note saying why) until an animal is added back. Buy-one-get-one and golden token draws only use included animals. We decide.
- **When the animal can't fit:** if there's no free space next to the machine, does it appear at the nearest free spot? We assume yes.

## 10. Out of Scope / Future Considerations

- 2026-12-18: Idea received and clarified with the customer. All gameplay questions answered (see section 5).
- 2026-12-18: During sign-off, the customer asked for a mod option to include or exclude animals from the pool, by source (base game, DLC or mod) or one by one. Added to section 5.6.
- 2026-12-23: Changes from the customer's playtest, agreed for this version:
  - Creatures with no market value start switched off, and can be switched on in the mod options.
  - A warning pop-up, once per colony, when the first machine is built.
  - A mod option for how creatures arrive: neutral (default), stunned, a chance of stunned or enraged, or enraged. With the default, section 3's "no hostile animals from a draw" still holds, apart from creatures that attack by their own nature.
  - A small mood buff for the colonist who pulls the lever.
  - A compact bill menu on the machine for players whose mods add one.
  - A pull counter for the colony.
  - The buy-one-get-one chance is set per tier: Bronze 10%, Silver 7%, Gold 5%, Platinum 3%. This replaces the single 10% in section 5.5.
  - New default prices: Bronze 100, Silver 1,000, Gold 2,500, Platinum 4,500.
- 2026-12-23: Two more changes agreed for this version: sorting the animal list by tier in the mod options, or showing one tier at a time; and changing the stunned and enraged chances for each tier, shown only while that arrival choice is picked.
- 2026-12-23: Also agreed for this version: a list of mods whose creatures all start switched off, because they tend to be dangerous surprises. Players can still switch them on in the mod options. The Steam page names these mods and asks players to report others that belong on the list.
- 2026-12-23: **Discount days** (planned for an update after release): now and then, every pull is 10%, 20% or, rarely, 30% off for one day, with a notification and a glowing paw on the machine.
