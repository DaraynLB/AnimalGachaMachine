Feature: Animal Gacha Machine - building it, the defaults and the animal pool
  Spec 001 (specs/001-gacha-machine/spec.md), scenarios approved on 2026-12-21. This file is the
  foundation phase (tasks T016): the machine in every stone and metal, the default options and
  the animal pool. Nothing here needs a draw.

  The custom steps are listed in specs/001-gacha-machine/qa-report.md.

  # -------------------------------------------------------------------------------------------
  # US1-1, FR-001, SC-002 - building the machine
  # -------------------------------------------------------------------------------------------
  @us1 @no-fixture
  Scenario: US1-1 - one machine for every stone block type, each costing 500 wood, 500 silver, 500 blocks and 500 metal
    Then there is one gacha machine for every stone block type loaded, and no other
    And every gacha machine costs 500 wood, 500 silver, 500 of its own stone block and 500 of a metal
    And the gacha machine can be made from "Steel"
    And the gacha machine can be made from "Plasteel"
    And the gacha machine can be made from "Silver"
    And the gacha machine can't be made from "WoodLog"
    And the gacha machine can't be made from "BlocksMarble"

  @us1 @no-fixture
  Scenario: US1-1 - no research, no power, one entry under Misc, and a colonist can work at every variant
    Then the gacha machine needs no research
    And every gacha machine is a 1 by 1 Misc building that needs no power
    And the gacha machines share one build menu entry
    And the gacha machine work giver serves every gacha machine

  @us1 @master-save
  Scenario: US1-1 - the build menu lets the player pick the stone and then the metal, and nothing is tinted
    Given the gacha options are at their defaults
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    Then the gacha machine's build menu entry offers every stone block type
    And choosing "BlocksMarble" in the gacha machine's build menu entry opens a metal menu offering "Plasteel"
    And the blueprint, frame and finished gacha machine of "BlocksMarble" blocks and "Plasteel" metal need the right materials and are not tinted
    And the blueprint, frame and finished gacha machine of "BlocksGranite" blocks and "Gold" metal need the right materials and are not tinted

  # -------------------------------------------------------------------------------------------
  # Default numbers. These three lines are the only place in the tests that state the default
  # prices, range starts and chances. Prices and second animal chances are the customer's from
  # after the first playtest (C10, C11).
  # -------------------------------------------------------------------------------------------
  @us3 @no-fixture @p8
  Scenario: US3-1 - the default prices, tier ranges and lucky drop chances are the approved ones
    Given the gacha options are at their defaults
    Then the default price per draw is 100 for Bronze, 1000 for Silver, 2500 for Gold and 4500 for Platinum
    And by default Silver starts at 150, Gold at 300 and Platinum at 1000
    And by default the second animal chance is 10% for Bronze, 7% for Silver, 5% for Gold and 3% for Platinum
    And by default the golden token chance is 1%

  # -------------------------------------------------------------------------------------------
  # US1-9, FR-004, FR-006 - the pool is built from whatever is loaded
  # -------------------------------------------------------------------------------------------
  @us1 @no-fixture
  Scenario: US1-9 - every animal loaded is in the pool once, under its source, in the tier its market value gives
    Given the gacha options are at their defaults
    Then every animal race loaded is in the pool exactly once, with its source
    And every animal in the pool is in the tier its market value gives
    And "Megascarab" is in the pool and included
    And "Spelopede" is in the pool and included
    And "Megaspider" is in the pool and included
    And "Thrumbo" is in the pool and included
    And no human or mechanoid is in the pool
