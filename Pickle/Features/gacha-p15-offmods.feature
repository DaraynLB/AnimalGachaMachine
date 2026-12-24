@p15
Feature: Animal Gacha Machine - mods that start switched off
  Spec 001, change C15 (User Story 5 scenario 17, FR-041). Phase 15.

  None of the listed mods is in the test mod list. Where a scenario needs a creature from a listed
  mod, one step makes "Cougar" count as one: for that scenario only, the Cougar race belongs to this
  mod's own content pack and this mod's package id is on the list. Both are put back afterwards,
  pass or fail. Every other animal keeps its own mod. The real mods are a manual check (M21).

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  # Isekai Creatures, ISEKAI Monster Addon, [RH2] Faction: V.O.I.D. and Alien: Xenomorphs. The
  # game may give a Workshop copy's id the ending "_steam". ISEKAI RPG Leveling, the mod the two
  # Isekai add-ons build on, was not named and is not on the list.
  @us5 @c15 @master-save
  Scenario: US5-17 - the list holds exactly the four mods, whatever the letter case or Steam ending
    Then the mods off by default are exactly "poupun.isekaicreaturesaddon", "hito.isekaimonsteraddon", "rh2.faction.void" and "sinet.alienxenomorphs"
    And the package id "Poupun.IsekaiCreaturesAddon" counts as off by default
    And the package id "HITO.ISEKAIMONSTERADDON" counts as off by default
    And the package id "RH2.Faction.VOID_steam" counts as off by default
    And the package id "sinet.alienxenomorphs_STEAM" counts as off by default
    And the package id "jellycreative.isekaileveling" does not count as off by default
    And the package id "ludeon.rimworld" does not count as off by default
    And the package id "sinet.alienxenomorphs.addon" does not count as off by default

  @us5 @c15 @master-save
  Scenario: US5-17 - a creature from a listed mod starts unticked and says why, other mods' animals don't change
    Given "Cougar" counts as from a mod that is off by default for this scenario
    Then "Cougar" is left out because its mod is off by default
    And 500 picks from the "Gold" tier never give "Cougar"
    And "Thrumbo" is included
    And "Squirrel" is included
    And "Megascarab" is included

  @us5 @c15 @master-save
  Scenario: US5-17 - the player's tick is kept, and reset switches the creature off again
    Given "Cougar" counts as from a mod that is off by default for this scenario
    When I include "Cougar" in the pool
    Then "Cougar" is included
    And 500 picks from the "Gold" tier include "Cougar"
    When I write the gacha options to a temporary file and read them back
    Then "Cougar" is included
    When I reset the gacha options to defaults
    Then "Cougar" is left out because its mod is off by default

  @us5 @c15 @master-save
  Scenario: US5-17 - Include All for a listed mod ticks its creatures on
    Given "Cougar" counts as from a mod that is off by default for this scenario
    When I include all animals from the source of "Cougar"
    Then "Cougar" is included
    And 500 picks from the "Gold" tier include "Cougar"

  # One creature, gaining one more special case at each step.
  @us5 @c15 @edge @master-save
  Scenario: US5-17 - the listed mod's reason beats no market value, attack on sight and boss keep theirs
    Given "Cougar" counts as from a mod that is off by default for this scenario
    And the race of "Cougar" has no market value listed for this scenario
    Then "Cougar" is left out because its mod is off by default
    Given the race of "Cougar" has a fake comp that attacks on sight for this scenario
    Then "Cougar" is left out for attacking on sight
    Given the race of "Cougar" has a fake boss setting for this scenario
    Then "Cougar" is left out as a boss creature
