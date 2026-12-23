@p8
Feature: Animal Gacha Machine - creatures with no market value
  Spec 001, change C3 after the first playtest (FR-022, research.md R16). Second playtest build,
  phase 8 (tasks T056). The new prices, second animal chances and token value are in
  gacha-foundation, gacha-us1-draw, gacha-us2-lucky and gacha-us3-options.

  No creature mod is needed: each step changes Cougar's listed market value, rebuilds the pool,
  checks, and puts the value back before it ends, pass or fail. The three creatures added by name
  to the attack-on-sight cases need their own mod and are checked outside this repo (T068).

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  @us4 @c3 @master-save
  Scenario: C3 - a creature with no market value listed is left out by default, says why and can be ticked on
    Then no market value listed on the race of "Cougar" leaves it out for having no market value, and ticking it on includes it in the Bronze tier
    And "Cougar" is included

  @us4 @c3 @master-save
  Scenario: C3 - a creature with a listed market value of 0 is left out the same way
    Then a market value of 0 listed on the race of "Cougar" leaves it out for having no market value, and ticking it on includes it in the Bronze tier
    And "Cougar" is included

  # 1 silver is what the game shows when nothing is listed. Listed on purpose, it counts.
  @us4 @c3 @edge @master-save
  Scenario: C3 - a creature that lists a market value of 1 stays in
    Then a market value of 1 listed on the race of "Cougar" leaves it included
    And "Cougar" is included

  @us4 @c3 @edge @master-save
  Scenario: C3 - Include All for the source ticks on a creature with no market value
    Then no market value listed on the race of "Cougar" is ticked on by Include All for the source "ludeon.rimworld"
    And "Cougar" is included

  # A creature that fits several special cases shows the more useful reason.
  @us4 @c3 @edge @master-save
  Scenario: C3 - a boss, or a creature that attacks on sight, keeps that reason when it has no market value
    Then a fake boss setting and no market value on the race of "Cougar" leave it out as a boss creature
    And a fake creature comp that attacks on sight and no market value on the race of "Cougar" leave it out for attacking on sight
    And "Cougar" is included

  # R16 Verify: with all DLCs, only the dryads have no market value, and they keep their own reason.
  @us4 @c3 @edge @master-save
  Scenario: C3 - no animal of the base game or a DLC is left out for having no market value
    Then no animal from the game or a DLC is left out for having no market value
    And "Thrumbo" is included
    And "Squirrel" is included
    And "Megascarab" is included
