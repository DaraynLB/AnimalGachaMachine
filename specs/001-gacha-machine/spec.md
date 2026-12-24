# Feature Specification: Animal Gacha Machine v1

**Feature Branch**: `001-gacha-machine`

**Created**: 2026-12-21

**Status**: Scenarios approved by the customer on 2026-12-21; planned the same day (see plan.md)

**Input**: The approved PRD, `docs/PRD.md` (approved by the customer on 2026-12-20). Every rule and number below comes from it unless it is listed under Assumptions as a decision we made for an open question in PRD section 9.

## Clarifications

### Session 2026-12-21

Technical points settled by the Lead Developer:

- Q: The PRD says "500 stone blocks of any kind" and "500 metal of any kind", but a RimWorld building has only one choose-your-material (stuff) slot. → A: The customer wants both to be any kind (questions 13 and 14, below). Decision: the stuff slot is the metal (Metallic, 500), picked when placing like any stuffed building, so modded metals (for example an overhaul mod's iron) work. The stone is picked from a drop-down in the build menu: the mod makes one buildable variant of the machine per stone block type loaded (base game and modded stones), grouped under one Architect entry, each costing 500 of that block plus 500 wood and 500 silver. All variants look and work the same. The plan settles the details (how variants are generated, and whether a finished machine keeps its stone variant). **Owner checkpoint (2026-12-21): approved.** The owner is fine with one variant per stone type, since it's what the customer asked for and no technical issue was found (variants generated as implied defs before def resolution, grouped with the game's existing build-menu drop-down; the only known cost is the removed-stone-mod case in Assumptions).
- Q: The "Silver" tier shares its name with the silver currency. → A: The tier keeps her name; bills and messages say "Silver tier" and give prices as "<n> silver", so the two never read the same.
- Q: Does a second (buy-one-get-one) animal get its own message? → A: No; the lucky-drop letter names both animals.

Answered by the customer (questions 10-14 in questions.md, answers.md 2026-12-21):

- Q10: Default tier ranges and prices? → A: Accepted as proposed: Bronze under 150 market value, 75 silver a draw; Silver 150 to under 300, 200; Gold 300 to under 1,000, 450; Platinum 1,000 and up, 1,500. All adjustable in the mod options.
- Q11: Special-case animals (dryads, story-event-only creatures) left out by default? → A: Yes, left out by default with a note in the options, and she can tick them on. Ordinary insects stay in.
- Q12: Machine look: the game's smashed ruin, or a cleaned-up working vending machine? → A: The cleaned-up, working vending machine in the game's style, new art by our artist.
- Q13: Build cost metal: steel? → A: No: 500 of any metal, since not every game has steel early.
- Q14: Then a fixed stone (granite blocks)? → A: No: any stone blocks too, since not every map has granite. Resolved by the stone drop-down above.

Scenario review (the customer, 2026-12-21): **approved as written**, nothing missing and no scenario changed.

- Q: Is the lucky-drop fanfare the right size? → A: Yes: bigger than normal sparkles, plus the letter announcing the lucky prize (FR-015 stands).
- Q: A machine built from a removed mod's stone may vanish when the save is loaded. → A: She was told this in the scenario list and raised no objection. The plan found a cheap way to avoid it (below).

Settled in the plan (2026-12-21, details in research.md):

- Q: How does the player pick both materials? → A: Click the machine in the build menu, pick the stone, then pick the metal in the game's usual menu. The game's own drop-down would skip the metal choice, so the mod uses a small one of its own (R2).
- Q: What happens to a machine whose stone mod is removed? → A: It stays, with its orders, and becomes the granite kind (R3).
- Q: Which animals are special cases? → A: Dryads, boss creatures (Odyssey's hive queen) and Odyssey's alpha thrumbo, which only appears in its own quest (R8).
- Q: What is a golden token worth? → A: 750 silver, so spending it on a Platinum draw beats selling it (R11). Raised to 2,250 with the new prices (C11, below).
- Q: Does the tier split hold with every DLC? → A: Bronze, Silver and Gold are well filled. Platinum has only the thrumbo unless a mod adds more. Sent to the customer as question 15; the approved numbers stand until she answers (R7).

Answered by the customer during the build (2026-12-21):

- Q15: Platinum holds only the thrumbo without animal mods; keep it? → A: Yes. The approved ranges and prices stay (Platinum 1,000 and up, 1,500 a draw), and the alpha thrumbo stays off by default. She asked for a small note in the mod options that the thrumbo is the only vanilla animal in Platinum, and that the player can move others there (change request C2, FR-031).
- Q16: Many creature-mod animals attack colonists on sight; off by default? → A: Yes. A creature its mod makes attack on sight is a special case: left out by default, with a note in the options saying why. The player can tick it on or use Include All for the mod (research.md R8).

Change request C1 (the customer, 2026-12-21; the owner approved it the same day):

- Anything marked as a boss is off by default, including creature mods with their own bosses. → Special cases also cover a mod's own boss setting and a short list of named bosses that carry no marker (research.md R8). The player can still tick them on.

Settled while the tests were written (2026-12-21):

- Q: User Story 4 scenario 1 said every animal is included by default, but FR-022 leaves special cases out. → A: FR-022 is right (the customer's answer to Q11); the scenario's wording now says so.
- Q: Are the golden token orders listed only while the colony owns a token? → A: No, always, like any workbench order; without a token they wait. They read "Bronze tier draw (golden token)".
- Q: When a draw fails and the payment is returned, how soon does a colonist try again? → A: After the same 600 ticks as a blocked draw, so the message can't repeat in a loop.

### Session 2026-12-23: after the first playtest

The customer asked for these while playing the first test version, and the owner agreed them for this version. They replace anything above that says otherwise.

- C3: a creature with no market value listed, or a listed value of 0, is a special case: off by default, with its reason shown, and the player can tick it on (FR-022, research.md R16).
- C5: a warning pop-up, once per colony, when the first machine is built. Its text is the customer's own (FR-032).
- C6: a mod option for how animals arrive: neutral (default), stunned, a chance of stunned or enraged, or enraged. Stunned lasts 7.77 seconds at normal speed. "Enraged" is the game's manhunter state (FR-033). The chances (Bronze 5%, Silver 10%, Gold 15%, Platinum 20% for enraged, and the same again for stunned) were our suggestion; she confirmed them (question 18).
- C13 (added 2026-12-23): the Animals tab can be sorted by tier and can show one tier at a time (FR-039).
- C14 (added 2026-12-23): the player can change the stunned and enraged chances of each tier. They show only while the arrival option is "a chance of stunned or enraged". Enraged and stunned have their own numbers, and a tier's two together can't exceed 100% (FR-040).
- C15 (added 2026-12-23): every creature from a listed mod starts switched off, with a reason saying so, and the player can tick it on (FR-041). The list: Isekai Creatures (`Poupun.IsekaiCreaturesAddon`), ISEKAI Monster Addon (`hito.isekaimonsteraddon`; confirmed by the customer on 2026-12-23: both ISEKAI creature add-ons belong on the list), [RH2] Faction: V.O.I.D. (`rh2.faction.void`) and Alien: Xenomorphs (`Sinet.AlienXenomorphs`). This answers question 19: the V.O.I.D. creatures stay off. The Steam page names these mods and asks players to report others.
- C7: +1 mood for the colonist who pulls the lever, up to +10, each fading after one day (FR-034).
- C8: a mod that replaces the game's Bills tab also works on the machine (FR-035).
- C9: a pull counter for the whole colony, shown when the machine is selected (FR-036). It starts at 0 in this version, so earlier pulls aren't counted.
- C10: the buy-one-get-one chance is set per tier: Bronze 10%, Silver 7%, Gold 5%, Platinum 3%. The golden token stays at 1% for every tier (FR-013, FR-021).
- C11: new default prices: Bronze 100, Silver 1,000, Gold 2,500, Platinum 4,500. The golden token is worth 2,250, still half a Platinum draw. The value ranges stay as they are; her counts (question 17) show Silver has the second most animals of the four tiers, so a small tier isn't why she saw repeats.

Bugs found in the playtest:

- Q: A prize named in the letter was never there. → A: Some modded creatures remove themselves moments after they appear. A prize that vanishes within a second is now replaced by another animal of the same tier, and a message says so (FR-037, research.md R17). This only looks at whether the animal is still there, never at how it behaves: an after-the-draw safety check on behaviour (C4) was considered and dropped by the owner.
- Q: A creature attacked straight away, although attackers are off by default. → A: It had no market value, so C3 covers it. Three related creatures with a value, which nothing in their data gives away, are added by name to the attack-on-sight cases (research.md R16).
- Q: Gold animals showed values outside the Gold range. → A: Tiers go by the kind's usual value. The value shown on one animal also depends on its age and health. The sorting stays, and a note in the options says so (FR-038).

Settled in the plan for this round:

- Q: Does C3 also cover creatures the game shows as worth 1 silver? → A: Yes. That is the game's stand-in when nothing is listed, so the rule reads what the creature's own data lists, not the value shown. Question 19 asks the customer about one mod whose creatures this switches off; until she answers, they are off like the rest.
- Q: What if a prize vanishes and nothing in the tier can replace it? → A: If it was the paid animal, the payment is returned. A free second animal is just lost, and the message says so.
- Q: Does a draw still count as a pull when its prize vanished and the payment was returned? → A: Yes. The lever was pulled and the lucky chances were rolled, so the pull counts and the colonist keeps the mood. Only a jammed or interrupted draw changes neither.
- Q: What if the third replacement vanishes too? → A: The machine stops there and treats it as having nothing to replace it: the payment is returned for the paid animal, and only a message for a free one.
- Q: What if a prize of a draw that cost nothing (a price of 0) can't be replaced? → A: There is no payment to return, so the message leaves that sentence out.
- Q: With a mod that replaces the Bills tab, is an empty tier still greyed out with its reason? → A: Not in that mod's list, which we don't draw. The order can be placed there, but it waits, spends nothing and shows the reason, as FR-024 already asks of placed orders.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Build the machine and draw an animal (Priority: P1)

The player builds the gacha machine from the start of the game, picks a tier at the machine, and a colonist walks over with that tier's price in silver, pulls the lever, and a random wild animal from that tier poofs in next to the machine with a small cloud of sparkles and a message saying what came out.

**Why this priority**: This is the whole product. Without it nothing else matters; with only this, the mod is already playable and fun.

**Independent Test**: Build the machine on a map with silver, add a draw for one tier, let a colonist do it, and check that the right amount of silver is gone and one wild, neutral animal from that tier stands next to the machine.

**Acceptance Scenarios**:

1. **Given** a new colony with no research done, **When** the player opens the build menu, **Then** the gacha machine is available, it looks like a working vending machine, and its cost is 500 wood, 500 stone blocks of any kind, 500 metal of any kind and 500 silver, with the stone block type and the metal chosen when placing it (for example granite blocks and steel, or marble blocks and a modded iron).
2. **Given** a built gacha machine, **When** the player looks at what can be ordered at it, **Then** there is one draw for each tier (Bronze, Silver, Gold, Platinum), each showing that tier's price in silver.
3. **Given** a built machine, a Bronze draw ordered at it, and at least the Bronze price in silver on the map, **When** a colonist does the draw, **Then** the colonist brings the Bronze price in silver to the machine, pulls the lever, exactly that much silver is used up, and one animal from the Bronze tier appears next to the machine.
4. **Given** the default options and a draw that has just produced an animal, **When** the player looks at the animal, **Then** it belongs to no faction (wild), is not tame, is not hostile or manhunting, and its age and gender are random (babies and elderly animals can come out).
5. **Given** any draw, **When** the animal appears, **Then** a small cloud of sparkles plays where it appears and a message names the animal and the tier it came from.
6. **Given** a draw ordered but less than the tier's price in silver on the map (or the silver is out of reach), **When** colonists look for work, **Then** no one starts the draw, no silver is used and no animal appears, just as a workbench bill waits for missing ingredients.
7. **Given** a colonist is on the way to the machine with the silver, **When** the job is interrupted before the lever is pulled, **Then** no silver is used up and no animal appears; the silver stays on the map.
8. **Given** the cells next to the machine are all blocked (walls, other buildings, items, pawns), **When** a draw finishes, **Then** the animal appears at the nearest free cell it can stand on.
9. **Given** the player has an animal mod and a DLC with animals active, **When** the player makes many draws, **Then** animals from the base game, the DLC and the mod can all come out, insects included, each from the tier its market value puts it in.
10. **Given** the player has ordered the same draw with "repeat" or a count (like any workbench bill), **When** colonists work through it, **Then** each draw charges the price again, and there is no cooldown or daily limit; only silver stops it.

---

### User Story 2 - Lucky drops and the golden token (Priority: P2)

Every so often a draw gets lucky: a free second animal from the same tier (10% in Bronze, 7% in Silver, 5% in Gold, 3% in Platinum), or a golden token (1%) the player keeps and later spends on a free draw from any tier, Platinum included. Lucky drops get a bigger fanfare than a normal draw.

**Why this priority**: This is the "slightly addictive" part of the goal, but the machine already works without it.

**Independent Test**: With the lucky-drop chance forced to 100% (through the mod options), make a draw and check that two animals appear and only one price is paid; with the token chance forced to 100%, check a token appears; then spend the token on a Platinum draw and check no silver is used.

**Acceptance Scenarios**:

1. **Given** the buy-one-get-one chance is at 100%, **When** a Silver draw finishes, **Then** two animals from the Silver tier appear next to the machine, only one Silver price was paid, and the bigger fanfare plays.
2. **Given** the golden token chance is at 100%, **When** any draw finishes, **Then** a golden token item appears next to the machine as well as the animal, and the bigger fanfare plays.
3. **Given** both chances are at 0%, **When** many draws are made, **Then** no second animal and no token ever appears, and only the normal sparkle and message play.
4. **Given** the default chances, **When** a large number of draws is made in each tier, **Then** a second animal comes out on roughly 10% of Bronze, 7% of Silver, 5% of Gold and 3% of Platinum draws, and a token on roughly 1% of draws in every tier, within normal random variation.
5. **Given** the colony owns a golden token, **When** the player looks at the machine's orders, **Then** there is a "use golden token" draw for each tier, Platinum included.
6. **Given** a golden token draw for Platinum is ordered and a token is on the map, **When** a colonist does it, **Then** the colonist carries the token to the machine, the token is used up, no silver is used, and one Platinum animal appears.
7. **Given** a golden token draw is ordered but no token is on the map, **When** colonists look for work, **Then** no one starts it, as with missing silver.
8. **Given** the colony has a golden token, **When** the game is saved and loaded, **Then** the token is still there and can still be spent.
9. **Given** a golden token draw, **When** it finishes, **Then** it can itself roll buy-one-get-one and a new golden token, like any draw.

---

### User Story 3 - Tune tiers, prices and chances in the mod options (Priority: P3)

The player opens the mod options and changes the price of each tier, the market value range of each tier, the two lucky-drop chances, and moves single animals to a different tier (useful for modded animals with odd prices). Changes take effect in game.

**Why this priority**: Every option has a sensible default, so the mod plays well without this; it is there to fix tiers that don't feel right.

**Independent Test**: Change the Gold price, move one animal from Bronze to Platinum, and raise the Silver tier's upper value; check the machine shows the new price, the moved animal only comes from Platinum draws, and animals are re-sorted to the new ranges.

**Acceptance Scenarios**:

1. **Given** the mod options, **When** the player opens them, **Then** each tier shows its price per draw, its market value range and its second animal chance (10%, 7%, 5% and 3% by default), the golden token chance shows 1%, and each animal shows the tier it is in.
2. **Given** the player changes the Gold price per draw, **When** a Gold draw is next made, **Then** the colonist brings and uses the new price.
3. **Given** the player moves an animal to a different tier, **When** draws are made, **Then** that animal comes only from its new tier, and the move is still there after restarting the game.
4. **Given** the player changes a tier's market value range, **When** the change is saved, **Then** animals are sorted into tiers again by the new ranges, and every animal the player moved by hand stays where they put it.
5. **Given** the player changes a lucky-drop chance, **When** draws are made, **Then** the new chance is used. Changing one tier's second animal chance leaves the other tiers' as they were.
6. **Given** the player has changed options, **When** they reset them to defaults, **Then** prices, ranges, chances, manual tier moves and pool choices return to their defaults.

---

### User Story 4 - Choose which animals are in the pool (Priority: P4)

In the mod options the player picks a source of animals (the base game, a DLC or a mod) from a drop-down list and hits Include All or Exclude All for it, or ticks animals on and off one by one. Excluded animals never come out of the machine, including from buy-one-get-one and golden token draws.

**Why this priority**: The customer asked for it at sign-off; it matters most for big animal mods, but the machine works without it since everything is included by default.

**Independent Test**: Pick an animal source, Exclude All, tick one animal back on, then make many draws from that animal's tier and check no other animal from that source comes out and the ticked one can.

**Acceptance Scenarios**:

1. **Given** default options, **When** the player opens the pool list, **Then** every animal is included, except the special cases (FR-022), which show why they are left out.
2. **Given** the player picks a source from the drop-down, **When** they hit Exclude All, **Then** every animal from that source is unticked and none of them comes out of any draw.
3. **Given** a source has been excluded, **When** the player ticks one of its animals back on, **Then** that animal is drawn as normal from its tier, and the rest of that source still never comes out.
4. **Given** a source with some animals unticked, **When** the player hits Include All, **Then** every animal from that source is ticked and can come out again.
5. **Given** an excluded animal, **When** a buy-one-get-one second animal or a golden token draw is made in its tier, **Then** the excluded animal never comes out.
6. **Given** exclusions have left a tier with no animals, **When** the player looks at the machine's orders, **Then** that tier's draws (silver and golden token) can't be ordered and say why ("no animals in this tier: check the mod options"), and any already-ordered draw for that tier waits without spending anything, until an animal is added back.
7. **Given** the player has changed the pool, **When** the game is restarted, **Then** the choices are kept.

---

### User Story 5 - What the first playtest changed (Priority: P5)

The player is warned once about the machine's surprises, gets a small mood boost and a pull count for pulling the lever, can choose how animals arrive, always gets the prize that was announced or a replacement, and can use a bill menu mod on the machine. (The changed prices, chances and the "no market value" special case are part of the stories above.)

**Why this priority**: The machine works without these; each one came from the customer playing it.

**Independent Test**: Build a first machine and read the pop-up; pull the lever a few times and check the mood, the counter and, with each arrival option, how the animal behaves.

**Acceptance Scenarios**:

1. **Given** a colony that has never built a machine with this version, **When** the first machine is finished, **Then** the warning pop-up appears with the customer's text; **When** another machine is built, or the save is loaded, **Then** it doesn't appear again.
2. **Given** an existing colony that already has a machine, **When** the save is loaded, **Then** no pop-up appears; **When** the next machine is built, **Then** it does.
3. **Given** a colonist finishes a draw, paid with silver or a token, or free, **When** the player looks at the colonist's mood, **Then** "It's not gambling" gives +1; further draws by the same colonist add +1 each up to +10, each fades after one day, and other colonists get nothing.
4. **Given** a draw that is interrupted or jams, **When** the player looks at the colonist's mood and the counter, **Then** neither has changed.
5. **Given** the player selects a machine, **When** they read its panel, **Then** it shows the colony's total pulls and the pulls since the last golden token; the numbers are the same at every machine, survive saving, loading and rebuilding the machine, and the second goes back to 0 when a token drops.
6. **Given** the arrival option is "neutral" (the default), **When** draws are made, **Then** animals arrive as in Story 1, scenario 4.
7. **Given** the option is "stunned", **When** a draw finishes, **Then** every animal it gives can't move or act for 7.77 seconds (466 ticks), then behaves normally, and the text says it is stunned.
8. **Given** the option is "enraged", **When** a draw finishes, **Then** every animal it gives is in the manhunter state, and the text warns the player.
9. **Given** the option is "a chance of stunned or enraged", **When** many draws are made in a tier, **Then** animals arrive enraged about 5% (Bronze), 10% (Silver), 15% (Gold) or 20% (Platinum) of the time, stunned equally often, and otherwise neutral; each animal of a lucky draw is rolled by itself. These are the defaults; scenario 16 covers the player's own numbers.
10. **Given** a drawn animal removes itself without dying within 60 ticks, **When** that happens, **Then** another animal from the same tier, of a different kind, appears by the machine at no cost, and a message names both.
11. **Given** the paid animal vanished and nothing in the tier can replace it, **When** the machine gives up, **Then** the payment is returned beside the machine and a message says so.
12. **Given** a drawn animal dies or walks away within 60 ticks, **When** that happens, **Then** nothing is replaced.
13. **Given** a mod that replaces the game's Bills tab, **When** the player opens the machine's Bills tab, **Then** that mod's window and its switch are shown, and orders added there behave like ours: an empty tier's order waits with the reason, and a failed draw costs nothing.
14. **Given** no such mod, **When** the player opens the Bills tab, **Then** it looks and works as before.
15. **Given** the Animals tab, **When** the player switches Sort to "by tier", **Then** the list runs Bronze to Platinum, keeping the usual order (by mod, then name) inside each tier. Picking one tier in the Tier filter shows only that tier's animals, together with the source and search filters. Include All and Exclude All still act on the whole picked source.
16. **Given** the arrival option is "a chance of stunned or enraged", **When** the player changes a tier's enraged or stunned chance, **Then** draws from that tier use the new number, other tiers are unchanged, the two never add up to more than 100%, the numbers are kept after a restart, and "Reset to defaults" brings back 5, 10, 15 and 20% for both. With any other arrival option the number boxes are not shown.
17. **Given** a mod on the off-by-default list, **When** the player looks at its animals with no choices of their own, **Then** all are unticked, including ones with a market value and no special behaviour, and each says why; a boss or a creature that attacks on sight keeps that reason. Ticking one, or Include All for the mod, puts it in the pool, and that choice is kept. Animals of other mods are unaffected.

---

### Edge Cases

- **Animal mod removed later:** manual tier moves and exclusions for animals that are no longer loaded are ignored quietly (no errors), and come back into effect if the mod is added again.
- **New animal mod added later:** its animals join the pool, included, and are sorted by market value automatically.
- **No DLC:** the mod loads and works with only the base game; DLC animals simply aren't in the list.
- **Special-case animals** (see Assumptions): creatures that are animals in the game's data but only make sense in a special story or event, or are tied to something else, boss creatures (including ones other mods mark as bosses), creatures their mod makes attack colonists on sight, every creature of a mod on the off-by-default list (FR-041), and creatures with no market value, are left out of the pool by default with a reason shown in the options. The player can still tick them on.
- **An animal exactly on a range boundary** goes into the higher tier.
- **Animals whose market value is above the Platinum minimum** (very expensive modded creatures) are Platinum; there is no upper cap.
- **No free cell anywhere near the machine** (it is walled in completely): the draw doesn't start, nothing is spent, and the colonist reports they can't reach or use the machine, like a blocked workbench.
- **The machine is destroyed or deconstructed mid-draw:** the job ends, nothing is spent.
- **Both lucky drops on one draw:** both happen (the rolls are independent).
- **A tier's price set to 0** in the options: draws for that tier are free (allowed; it's the player's choice).
- **The settings make tier ranges overlap or leave a gap:** the options don't allow it (see FR-019).
- **Adding the mod to an existing save:** works; the machine appears in the build menu.

## Requirements *(mandatory)*

### Functional Requirements

**The machine**

- **FR-001**: The gacha machine MUST be buildable from the start of the game with no research, for 500 wood, 500 stone blocks of any kind, 500 metal of any kind and 500 silver. The player picks the metal (any metal loaded, modded metals included) and the stone block type (any loaded, modded stones included) when placing it.
- **FR-002**: The machine MUST look like a cleaned-up, working version of the base game's ancient vending machine, with new art in the game's style, and need no DLC (see Assumptions on the look).
- **FR-003**: Draws MUST be ordered at the machine like workbench bills (with the game's usual repeat, count and pause options), and done by a colonist who walks to the machine; there MUST be no remote draw button.

**Tiers**

- **FR-004**: Every animal in the pool MUST be sorted into exactly one of four tiers, Bronze, Silver, Gold and Platinum, by its market value and the tier value ranges, unless the player has moved it by hand.
- **FR-005**: Each tier MUST have its own price per draw in silver.
- **FR-006**: The pool MUST be built from the animals actually loaded in the game (base game, active DLCs and mods, insects included); no animal is listed by name except the documented special cases.

**A draw**

- **FR-007**: A silver draw MUST use up exactly the tier's price in silver, and only at the moment the animal appears. An interrupted or failed draw MUST use up nothing.
- **FR-008**: A draw MUST produce one animal picked at random, with equal chance, from the included animals in the chosen tier.
- **FR-009**: The animal MUST appear on the nearest free cell next to the machine that it can stand on, searching further out if the adjacent cells are blocked.
- **FR-010**: The animal MUST arrive wild (no faction), not tame, not hostile and not manhunting, with random age (any life stage) and random gender. Only the player's choice in FR-033 can make it arrive stunned or enraged.
- **FR-011**: Every draw MUST show a small cloud of sparkles where the animal appears and a message naming the animal and the tier.
- **FR-012**: There MUST be no research, cooldown or daily cap on draws.

**Lucky drops**

- **FR-013**: Each draw MUST roll its tier's buy-one-get-one chance (default Bronze 10%, Silver 7%, Gold 5%, Platinum 3%); on success a second animal from the same tier appears at no extra cost.
- **FR-014**: Each draw MUST roll a golden token chance (default 1%), independently of buy-one-get-one; on success a golden token item appears next to the machine.
- **FR-015**: A lucky drop MUST get a bigger fanfare than a normal draw: a larger sparkle effect, a sound, and a letter (instead of the plain message) saying what was won.
- **FR-016**: The golden token MUST be an item the colony can keep, store and carry, and it MUST survive save and load.
- **FR-017**: For each tier, Platinum included, the machine MUST offer a "use golden token" draw. A colonist carries one token to the machine; the token is used up instead of silver, only when the animal appears. A token draw rolls lucky drops like any other draw.

**Mod options**

- **FR-018**: The options MUST let the player change the price per draw of each tier.
- **FR-019**: The options MUST let the player change the market value range of each tier. Ranges MUST stay in order with no gaps or overlaps (changing where one tier ends changes where the next begins). After a change, animals MUST be sorted again, keeping every manual tier move.
- **FR-020**: The options MUST let the player move any animal to a different tier by hand, and show which animals have been moved.
- **FR-021**: The options MUST let the player change the buy-one-get-one chance of each tier and the golden token chance, each from 0% to 100%.
- **FR-022**: The options MUST let the player pick a source (base game, each active DLC, each mod that adds animals) from a drop-down, then Include All or Exclude All for that source, and tick single animals on and off. By default every animal is included, except the special cases.
- **FR-023**: Excluded animals MUST never come out of any draw, including buy-one-get-one and golden token draws.
- **FR-024**: A tier with no included animals MUST not be orderable at the machine, with a reason shown, and draws already ordered for it MUST wait without using anything until it has an animal again.
- **FR-025**: All option changes MUST take effect in the running game without a restart, and MUST be kept between game sessions.
- **FR-026**: The options MUST have a reset-to-defaults button, and every option MUST have a sensible default.
- **FR-031**: The options MUST show a small note that, at the default settings, the thrumbo is the only animal from the game itself in the Platinum tier, and that the player can move other animals there (added 2026-12-21, change request C2).
- **FR-027**: The options window MUST stay usable with hundreds of animals (it scrolls, and the player can filter by source).

**After the first playtest (added 2026-12-23)**

- **FR-032**: The first machine finished in a colony MUST show the warning pop-up in contracts/ui-and-text.md, once per colony. It MUST NOT appear when a save is loaded.
- **FR-033**: The options MUST let the player choose how animals arrive: neutral (default), stunned, a chance of stunned or enraged by tier, or enraged. It applies to every animal the machine gives, and the message or letter MUST say when one is stunned or enraged. A mod's own aggressive mental state counts as enraged.
- **FR-034**: A finished draw MUST give the colonist who pulled the lever, and nobody else, the "It's not gambling" memory: +1 mood, up to +10, each lasting one day.
- **FR-035**: When another mod changes the game's Bills tab, the machine MUST show that version of the tab. Draw orders created by any mod MUST follow the same rules as ours.
- **FR-036**: The machine's panel MUST show the colony's total pulls and the pulls since the last golden token. Both MUST be saved with the colony.
- **FR-037**: An animal that disappears without dying within 60 ticks of a draw MUST be replaced as in Story 5, scenarios 10 and 11, with a message naming what the player really has.
- **FR-038**: The options MUST show a small note that tiers go by a kind's usual value, and the animal you get can be worth more or less.
- **FR-039**: The Animals tab MUST offer sorting by tier or by source and name, and a filter showing one tier or all of them. Neither choice is saved or reset with the options.
- **FR-040**: While the arrival option is "a chance of stunned or enraged", the options MUST show eight whole-percent number boxes (enraged and stunned for each tier). Each is 0 to 100, a tier's two MUST NOT add up to more than 100 (the one being set is cut down to fit), and they are saved and reset with the other options. A saved pair over 100% keeps enraged and cuts stunned.
- **FR-041**: Every animal of a mod on the off-by-default list MUST be left out by default, with a reason saying the mod is off by default. The dryad, boss, story-event and attack-on-sight reasons come first; this one comes before "no market value". The player's own choices override it, as for any special case. Adding a mod to the list MUST need only one new entry.

**Robustness**

- **FR-028**: The mod MUST load with no errors or warnings in the dev console, with and without DLCs and animal mods.
- **FR-029**: Saved options that name animals no longer loaded MUST be ignored without errors.
- **FR-030**: Ordered draws, tokens and the machine MUST survive save and load, and the mod MUST work when added to an existing save.

### Key Entities

- **Gacha machine**: the building. Has a list of ordered draws (bills), one kind per tier for silver and one per tier for a golden token.
- **Tier**: Bronze, Silver, Gold or Platinum. Has a price per draw in silver and a market value range.
- **Animal pool**: every animal the game has loaded, each with its source (base game, DLC or mod), its market value, its tier (sorted or moved by hand) and whether it is included.
- **Golden token**: an item, kept by the colony, spent on one free draw from any tier.
- **Mod options**: tier prices, tier value ranges, the second animal chance per tier, the golden token chance, how animals arrive, manual tier moves and pool inclusions.
- **Colony record**: saved with the colony: total pulls, pulls since the last golden token, and whether the warning was shown.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The mod loads with zero errors or warnings in the dev console with the base game only, and with DLCs and at least one animal mod active.
- **SC-002**: A new colony can build the machine with no research for exactly the listed cost.
- **SC-003**: 100% of finished draws charge exactly the tier price (or one token), produce an animal from the chosen tier that is wild, not tame and not hostile, and show the sparkles and message; 0% of interrupted draws charge anything.
- **SC-004**: Over 1,000 draws per tier at default settings, buy-one-get-one happens on 7–13% of Bronze, 4.5–9.5% of Silver, 3–7.5% of Gold and 1.3–5% of Platinum draws, and a golden token drops on 0.2–2% of draws. The test checks this over 10,000 rolls per tier with tighter bounds, so a correct build doesn't fail by bad luck.
- **SC-005**: Over many draws from one tier, both babies and adults of both genders come out.
- **SC-006**: 0 excluded animals come out over 500 draws from a tier that contains excluded animals, and an animal ticked back on after Exclude All does come out.
- **SC-007**: Every option change (prices, ranges, chances, tier moves, pool) is visible in the next draw without restarting the game, and is still there after a restart.
- **SC-008**: The options window opens and scrolls without visible stutter with 300+ animals loaded.
- **SC-009**: A player who has never seen the mod can find the machine, order a draw and get an animal without reading any instructions.

## Assumptions

Decisions for the open questions in PRD section 9. Those the customer answered in `/speckit.clarify` (questions 10-14) are marked with the question number.

- **Default tier ranges (confirmed by the customer, Q10) and prices (hers, C11, 2026-12-23).** From the base game's animal values (most animals are worth 35–700 silver; a thrumbo is 4,000):

  | Tier | Market value range | Price per draw | Examples |
  |---|---|---|---|
  | Bronze | under 150 | 100 | squirrel, hare, chicken, cat |
  | Silver | 150 to under 300 | 1,000 | pig, boar, sheep, emu, lynx |
  | Gold | 300 to under 1,000 | 2,500 | cow, muffalo, cougar, bear, warg, megaspider |
  | Platinum | 1,000 and up | 4,500 | thrumbo, expensive modded creatures |

  The first prices (75, 200, 450 and 1,500) were a little below the average value of each tier's animals. After 200 pulls with many creature mods the customer found the upper tiers too cheap and set these. She knows that without creature mods Silver and Gold animals are worth less than a draw costs.
- **Using the golden token:** confirmed by the customer at sign-off: you pick "use golden token" at the machine and a colonist carries the token over, like paying silver.
- **Animal can't fit next to the machine:** confirmed by the customer at sign-off: it appears at the nearest free spot.
- **Empty tier:** it can't be ordered at the machine, with a note saying why, until an animal is added back (FR-024). Our decision, as the PRD proposed.
- **Special-case animals (confirmed by the customer, Q11).** Left out of the pool by default, with the reason shown in the options, and the player can tick them on: animals tied to something else that would die or behave oddly on their own (for example Ideology's dryads, bound to a gauranlen tree), creatures that are only meant to appear in a story event, boss creatures (including ones other mods mark as bosses), and creatures their mod makes attack colonists on sight. Ordinary insects (megascarab, spelopede, megaspider) are in the pool as the customer asked. Mechanoids and humans are not animals and are never in the pool. The plan lists every special case found with all DLCs loaded.
- **Machine look (customer chose, Q12).** A cleaned-up, working vending machine in the style of the base game's ruined "ancient vending machine", drawn new by our artist. No DLC needed. The customer reviews the art in rounds before the playtest.
- **Build cost materials (customer chose, Q13-14).** 500 of any metal (the stuff slot, picked when placing), 500 of any stone blocks (picked from the machine's drop-down in the build menu, one variant per stone block type), 500 wood, 500 silver.
- **Stone variants and removed mods:** if a mod that added a stone is removed, a machine built with that stone stays and becomes the granite kind, keeping its orders (research.md R3).
- **No power needed:** the machine is magic. The PRD lists no power, so it works without electricity.
- **Lucky drop fanfare (confirmed by the customer in the scenario review):** a larger sparkle effect, a sound and a positive letter (FR-015). A normal draw gets a short message only.
- **Both lucky drops can happen on the same draw**, and a token draw can roll them too.
- **Equal chance per animal** within a tier: the tier decides the price band; inside it each included animal is equally likely.
- **Tier ranges** are set as three boundaries (where Silver, Gold and Platinum start), so tiers can't overlap or leave gaps.
- **The golden token** can be stored, carried and sold like an item; it is never sold by traders. Its market value is 2,250 silver, half a Platinum draw (C11).
- **Taming** is the game's normal process; the machine adds no special taming rules.
