@p11
Feature: Animal Gacha Machine - mods that replace the game's Bills tab
  Spec 001, User Story 5, scenarios 13 and 14 (C8, FR-035). Second playtest build, phase 11
  (tasks T071). A stand-in patch on the game's Bills tab plays the other mod, and is taken off
  again at the end of each scenario. "Another mod orders" creates the bill the game's own way,
  as such mods do. The real mod is checked outside this repo (T072).

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  @us5 @c8 @master-save
  Scenario: US5-14 - with no such mod the Bills tab draws our own list
    When I open the orders tab of the gacha machine
    And the game runs for 5 ticks
    Then the gacha orders tab draws the mod's own list

  @us5 @c8 @master-save
  Scenario: US5-13 - another mod's version of the Bills tab is shown on the machine
    Given another mod has replaced the game's Bills tab
    When I open the orders tab of the gacha machine
    Then the other mod's Bills tab was drawn for the gacha machine
    And the gacha orders tab draws nothing of its own

  @us5 @c8 @master-save
  Scenario: US5-13 - an order added by another mod is a gacha order, and is paid and drawn like ours
    Given a gacha worker "Hal" stands at (100, 96)
    And 2 times the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When another mod orders a "Bronze" draw at the machine
    Then the order is a gacha draw order
    When I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 600 ticks
    Then 1 new animals have come out of the machine
    And every new animal is from the "Bronze" tier
    And exactly 1 times the "Bronze" price in silver has been used up
    And "Hal" has 1 gambling memories giving 1 mood

  @us5 @c8 @master-save
  Scenario: US5-13 - another mod's golden token order uses the token and no silver
    Given a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    When another mod orders a golden token "Gold" draw at the machine
    Then the order is a gacha draw order
    When I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is from the "Gold" tier
    And no golden token is on the map

  @us5 @c8 @edge @master-save
  Scenario: US5-13 - another mod's order for an empty tier waits with the reason and spends nothing
    Given a gacha worker "Hal" stands at (100, 96)
    And every animal in the "Gold" tier is excluded
    And the "Gold" price in silver lies near the machine
    And I note the silver on the map
    When another mod orders a "Gold" draw at the machine
    Then every "Gold" order at the machine shows the reason "no animals in this tier: check the mod options"
    When the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up

  @us5 @c8 @edge @master-save
  Scenario: US5-13 - a failed draw from another mod's order costs nothing
    Given only "Squirrel" is included in its tier
    And making a "Squirrel" is broken for this scenario
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When another mod orders a "Bronze" draw at the machine
    And I let the game run until a gacha message says "The gacha machine jammed. The payment was returned.", at most 3000 ticks
    And I draft the gacha worker "Hal"
    Then no new animal has come out of the machine
    And no silver has been used up
    And the order is still waiting with 1 draws to go

  @us5 @c8 @edge @master-save
  Scenario: US5-13 - another mod's order is still a gacha order after saving and loading
    When another mod orders a "Silver" draw at the machine
    And I save and reload the game
    Then the order is a gacha draw order
    And the order is still waiting with 1 draws to go
    And the master test save "gacha-base" was not changed

  # Our change to how the game makes bills leaves every other bench alone.
  @us5 @c8 @edge @master-save
  Scenario: US5-14 - orders for other benches are ordinary bills
    Then a bill the game makes for the recipe "CookMealSimple" is not a gacha draw order
