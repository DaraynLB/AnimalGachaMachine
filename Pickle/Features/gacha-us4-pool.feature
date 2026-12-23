Feature: Animal Gacha Machine - choosing which animals are in the pool
  Spec 001, User Story 4 (tasks T041). "ludeon.rimworld" is the base game's source. No animal or
  source is counted, so the scenarios hold with any DLC or animal mod loaded. The window itself
  is a manual check.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  # Also the special case edge: dryads, bosses (vanilla and modded, change request C1), creatures
  # their mod makes attack on sight (question 16), the alpha thrumbo and creatures with no market
  # value (C3), for whichever are loaded.
  @us4 @edge @master-save @p8
  Scenario: US4-1 - by default every animal is included, except the special cases, which say why
    Then every animal that is not a special case is included
    And every special case animal loaded is left out, with its reason shown
    And "Megascarab" is included

  # C1, FR-022: a creature mod's own boss setting on an ordinary animal. No creature mod is
  # needed: each step attaches a fake mod extension, rebuilds the pool, checks, and takes the
  # extension off again before it ends, pass or fail (the game is shared between scenarios).
  @us4 @edge @c1 @master-save
  Scenario: US4-1 C1 - an animal a mod marks as a boss is left out by default and can be ticked on
    Then a fake mod extension with "boss" true on the race of "Cougar" leaves it out as a boss creature, and ticking it on includes it
    And a fake mod extension with "worldBoss" true on the race of "Cougar" leaves it out as a boss creature, and ticking it on includes it
    And a fake mod extension with "isBoss" true on the kind of "Cougar" leaves it out as a boss creature, and ticking it on includes it
    And "Cougar" is included

  @us4 @edge @c1 @master-save
  Scenario: US4-1 C1 - a boss setting that is not true leaves the animal in
    Then a fake mod extension with every boss setting false on the race of "Cougar" leaves it included
    And a fake mod extension with a "boss" setting that is text, not true or false, on the race of "Cougar" leaves it included
    And "Cougar" is included

  # Question 16, FR-022: a creature mod's own comp that makes a creature attack on sight, at any
  # distance ("always hostile") or at short range. Fake comps, as for the boss settings above, so
  # no creature mod is needed. "Attack range" is in cells.
  @us4 @edge @q16 @master-save
  Scenario: US4-1 Q16 - an animal a mod makes attack on sight is left out by default, says why and can be ticked on
    Then a fake creature comp with always hostile true and attack range 0 on the race of "Cougar" leaves it out for attacking on sight, and ticking it on includes it
    And "Cougar" is included

  @us4 @edge @q16 @master-save
  Scenario: US4-1 Q16 - an animal that only attacks at short range is left out too
    Then a fake creature comp with always hostile false and attack range 2 on the race of "Cougar" leaves it out for attacking on sight, and ticking it on includes it
    And "Cougar" is included

  @us4 @edge @q16 @master-save
  Scenario: US4-1 Q16 - a creature comp that never attacks on sight leaves the animal in
    Then a fake creature comp with always hostile false and attack range 0 on the race of "Cougar" leaves it included
    And a fake creature comp with attack settings that are text, not numbers or true or false, on the race of "Cougar" leaves it included
    And "Cougar" is included

  @us4 @edge @q16 @master-save
  Scenario: US4-4 Q16 - Include All for the source ticks on an animal that attacks on sight
    Then a fake creature comp that attacks on sight on the race of "Cougar" is ticked on by Include All for the source "ludeon.rimworld"
    And "Cougar" is included

  @us4 @edge @q16 @c1 @master-save
  Scenario: US4-1 Q16 - a boss that also attacks on sight keeps the boss reason
    Then a fake boss setting and a fake creature comp that attacks on sight on the race of "Cougar" leave it out as a boss creature
    And "Cougar" is included

  @us4 @master-save
  Scenario: US4-2 - Exclude All for a source leaves none of its animals in any draw
    When I exclude all animals from the source "ludeon.rimworld"
    Then no animal from the source "ludeon.rimworld" is included
    And no tier's draws can pick an animal from the source "ludeon.rimworld"

  # SC-006.
  @us4 @master-save
  Scenario: US4-3 - one animal ticked back on is drawn, and the rest of its source never is
    Given I exclude all animals from the source "ludeon.rimworld"
    When I include "Cougar" in the pool
    Then "Cougar" is included
    And 500 picks from the "Gold" tier include "Cougar"
    And 500 picks from the "Gold" tier give no other animal from the source "ludeon.rimworld" than "Cougar"
    And 3 free draws from the "Gold" tier all give a wild, calm animal of that tier

  @us4 @master-save
  Scenario: US4-4 - Include All ticks every animal from the source again
    Given I exclude "Squirrel" from the pool
    And I exclude "Cougar" from the pool
    When I include all animals from the source "ludeon.rimworld"
    Then every animal from the source "ludeon.rimworld" is included
    And 500 picks from the "Bronze" tier include "Squirrel"

  @us4 @master-save
  Scenario: US4-5 - a second animal and a golden token draw never give an excluded animal
    Given only "Cougar" is included in its tier
    And both lucky drop chances are set to 100%
    And a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    When I order a golden token "Gold" draw at the machine
    And I let the game run until 2 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is a "Cougar"
    And 20 free draws from the "Gold" tier give only "Cougar", second animals included

  # The orders are placed while the tier still has animals, then the tier is emptied.
  @us4 @master-save
  Scenario: US4-6 - an empty tier can't be ordered and says why, waiting orders spend nothing until an animal is back
    Given a gacha worker "Hal" stands at (100, 96)
    And I order a "Gold" draw at the machine
    And I order a golden token "Gold" draw at the machine
    And every animal in the "Gold" tier is excluded
    And the "Gold" price in silver lies near the machine
    And 1 golden tokens lie near the machine
    And I note the silver on the map
    Then neither "Gold" draw can be ordered, saying "no animals in this tier: check the mod options"
    And every "Gold" order at the machine shows the reason "no animals in this tier: check the mod options"
    And both "Bronze" draws can be ordered
    When the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up
    And 1 golden tokens are on the map
    When I include "Cougar" in the pool
    Then both "Gold" draws can be ordered
    And I let the game run until 2 new animals have come out of the machine, at most 12000 ticks
    And every new animal is a "Cougar"
    And exactly 1 times the "Gold" price in silver has been used up
    And no golden token is on the map

  @us4 @master-save
  Scenario: US4-7 - pool choices are kept after a restart
    Given I exclude all animals from the source "ludeon.rimworld"
    And I include "Cougar" in the pool
    When I write the gacha options to a temporary file and read them back
    Then "Cougar" is included
    And "Squirrel" is not included
    And "Thrumbo" is not included

  # -------------------------------------------------------------------------------------------
  # C13, FR-039, User Story 5 scenario 15: sorting and filtering the Animals tab's list. "The
  # usual order" is the pool's own (by mod, then name). The list holds excluded animals too. The
  # buttons themselves are in looks.feature and the manual checks.
  # -------------------------------------------------------------------------------------------
  @us5 @c13 @master-save @p13
  Scenario: US5-15 - the list starts by mod and name with every tier, and sorting by tier runs Bronze to Platinum
    Then the animal list shows every animal in the pool in the usual order
    When I set the animal list's sort to "by tier"
    Then the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier
    When I set the animal list's sort to "by mod and name"
    Then the animal list shows every animal in the pool in the usual order

  @us5 @c13 @master-save @p13
  Scenario: US5-15 - the tier filter shows only the picked tier's animals, in either sort
    Given I exclude "Cougar" from the pool
    When I set the animal list's tier filter to "Gold"
    Then the animal list shows exactly the animals of the "Gold" tier, in the usual order
    And the animal list includes "Cougar"
    And the animal list does not include "Squirrel"
    When I set the animal list's sort to "by tier"
    Then the animal list shows exactly the animals of the "Gold" tier, in the usual order
    When I set the animal list's tier filter to "Bronze"
    Then the animal list shows exactly the animals of the "Bronze" tier, in the usual order
    When I set the animal list's tier filter to "All"
    Then the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier

  @us5 @c13 @master-save @p13
  Scenario: US5-15 - the tier filter works together with the source and search filters
    When I set the animal list's source to "ludeon.rimworld"
    And I set the animal list's tier filter to "Gold"
    And I search the animal list for "cou"
    Then the animal list shows exactly the "Gold" animals from the source "ludeon.rimworld" whose name contains "cou"
    And the animal list includes "Cougar"
    When I set the animal list's tier filter to "Bronze"
    Then the animal list does not include "Cougar"

  @us5 @c13 @edge @master-save @p13
  Scenario: US5-15 - an animal moved by hand is sorted and filtered by the tier it is in now
    Given I set the animal list's tier filter to "Bronze"
    And the animal list includes "Squirrel"
    When "Squirrel" is moved to the "Platinum" tier by hand
    Then the animal list does not include "Squirrel"
    When I set the animal list's tier filter to "Platinum"
    Then the animal list includes "Squirrel"
    When I set the animal list's tier filter to "All"
    And I set the animal list's sort to "by tier"
    Then the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier

  # Include All and Exclude All act on the whole picked source, whatever the list shows.
  @us5 @c13 @master-save @p13
  Scenario: US5-15 - Exclude All and Include All still act on the whole source while a tier and a search are set
    Given I set the animal list's source to "ludeon.rimworld"
    And I set the animal list's sort to "by tier"
    And I set the animal list's tier filter to "Gold"
    And I search the animal list for "cou"
    When I press Exclude All on the Animals tab
    Then no animal from the source "ludeon.rimworld" is included
    And no pool choice was changed for an animal from another source than "ludeon.rimworld"
    When I press Include All on the Animals tab
    Then every animal from the source "ludeon.rimworld" is included
    And no pool choice was changed for an animal from another source than "ludeon.rimworld"

  @us4 @edge @master-save
  Scenario: Edge - options naming an animal that isn't loaded are ignored quietly and kept
    Given the options exclude and move to "Platinum" an animal that isn't loaded
    When I write the gacha options to a temporary file and read them back
    Then the options still name that unloaded animal
    And every animal that is not a special case is included
    And 3 free draws from the "Platinum" tier all give a wild, calm animal of that tier
    And no errors were logged
