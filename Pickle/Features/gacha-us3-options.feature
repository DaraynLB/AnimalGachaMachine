Feature: Animal Gacha Machine - changing tiers, prices and chances
  Spec 001, User Story 3 (tasks T036). Options are changed the way closing the options window
  changes them, without writing the player's settings file. "After restarting the game" is
  checked by writing the options to a temporary file and reading them back. The window itself
  (US3-1, what it shows) is a manual check.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  @us3 @master-save
  Scenario: US3-2 - after the Gold price is changed, the colonist brings and uses the new price
    Given a gacha worker "Hal" stands at (100, 96)
    And 1000 silver lies near the machine
    And I note the silver on the map
    When the "Gold" price is set to 123
    Then each silver order is labelled with its tier and that tier's price in silver
    When I order a "Gold" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then 123 silver has been used up
    And every new animal is from the "Gold" tier

  @us3 @master-save
  Scenario: US3-3 - an animal moved to Platinum comes only from Platinum, and the move is kept
    Given "Squirrel" is in the "Bronze" tier
    When "Squirrel" is moved to the "Platinum" tier by hand
    Then "Squirrel" is in the "Platinum" tier
    And "Squirrel" is marked as moved by hand
    And 500 picks from the "Bronze" tier never give "Squirrel"
    And 500 picks from the "Platinum" tier include "Squirrel"
    When I write the gacha options to a temporary file and read them back
    Then "Squirrel" is in the "Platinum" tier
    And "Squirrel" is marked as moved by hand
    When "Squirrel" is moved back to Auto
    Then "Squirrel" is in the "Bronze" tier
    And "Squirrel" is not marked as moved by hand

  # Squirrel is moved by hand and must stay; Cougar is not, and is sorted again.
  @us3 @master-save
  Scenario: US3-4 - changing a range sorts the animals again and keeps every move made by hand
    Given "Squirrel" is moved to the "Platinum" tier by hand
    And "Cougar" is in the "Gold" tier
    When the "Gold" tier is set to start at 500
    Then "Cougar" is in the "Silver" tier
    And "Squirrel" is in the "Platinum" tier
    And every animal in the pool is in the tier its market value gives
    When I write the gacha options to a temporary file and read them back
    Then the "Gold" tier starts at 500
    And "Cougar" is in the "Silver" tier

  @us3 @edge @master-save
  Scenario: Edge - an animal worth exactly a range's start goes into the higher tier
    When the "Gold" tier is set to start at the market value of "Cougar"
    Then "Cougar" is in the "Gold" tier
    When the "Gold" tier is set to start at 1 above the market value of "Cougar"
    Then "Cougar" is in the "Silver" tier

  @us3 @edge @master-save
  Scenario: Edge - tier ranges can't be made to overlap or leave a gap
    When the "Silver" tier is set to start at 5000
    Then the tier starts are in order, each at least 1 above the one before
    And the "Silver" tier starts at 5000
    When the "Platinum" tier is set to start at 2
    Then the tier starts are in order, each at least 1 above the one before
    And every animal in the pool is in the tier its market value gives

  @us3 @master-save
  Scenario: US3-5 - a changed lucky drop chance is used by the next draw
    When the second animal chance is set to 100%
    Then 1 free draws from the "Bronze" tier give 2 animals each
    When the second animal chance is set to 0%
    Then 5 free draws from the "Bronze" tier give 1 animals each
    When the golden token chance is set to 100%
    And 1 free draws from the "Bronze" tier give 1 animals each
    Then 1 golden tokens are on the map

  # C10: each tier has its own second animal chance, and a draw uses its own tier's.
  @us3 @master-save @p8
  Scenario: US3-5 - changing one tier's second animal chance leaves the other tiers' as they were
    # The Background sets every second animal chance to 0%. Start from the defaults, which differ
    # by tier, so a change that spilled into another tier would show. Tokens stay off.
    When I reset the gacha options to defaults
    And the golden token chance is set to 0%
    And the "Silver" second animal chance is set to 100%
    Then the "Bronze" second animal chance is 10%
    And the "Silver" second animal chance is 100%
    And the "Gold" second animal chance is 5%
    And the "Platinum" second animal chance is 3%
    When the "Bronze" second animal chance is set to 0%
    And the "Gold" second animal chance is set to 0%
    And the "Platinum" second animal chance is set to 0%
    Then 3 free draws from the "Silver" tier give 2 animals each
    And 3 free draws from the "Bronze" tier give 1 animals each
    And 3 free draws from the "Gold" tier give 1 animals each
    And 3 free draws from the "Platinum" tier give 1 animals each

  @us3 @master-save @p8
  Scenario: US3-6 - reset returns prices, ranges, chances, moves and pool choices to their defaults
    When the "Bronze" price is set to 10
    And the "Platinum" price is set to 20
    And the "Silver" tier is set to start at 160
    And both lucky drop chances are set to 50%
    And "Squirrel" is moved to the "Gold" tier by hand
    And I exclude "Cougar" from the pool
    And I reset the gacha options to defaults
    Then every gacha option is at its default
    And "Squirrel" is in the "Bronze" tier
    And "Cougar" is included
    And each silver order asks for exactly its tier's price in silver

  @us3 @master-save @p8
  Scenario: SC-007 - prices, ranges and chances are still there after a restart
    When the "Bronze" price is set to 11
    And the "Silver" price is set to 12
    And the "Gold" price is set to 13
    And the "Platinum" price is set to 14
    And the "Silver" tier is set to start at 160
    And the "Bronze" second animal chance is set to 25%
    And the "Silver" second animal chance is set to 30%
    And the "Gold" second animal chance is set to 35%
    And the "Platinum" second animal chance is set to 40%
    And the golden token chance is set to 5%
    And I write the gacha options to a temporary file and read them back
    Then the "Bronze" price is 11
    And the "Silver" price is 12
    And the "Gold" price is 13
    And the "Platinum" price is 14
    And the "Silver" tier starts at 160
    And the "Bronze" second animal chance is 25%
    And the "Silver" second animal chance is 30%
    And the "Gold" second animal chance is 35%
    And the "Platinum" second animal chance is 40%
    And the golden token chance is 5%

  # -------------------------------------------------------------------------------------------
  # C14, FR-040, User Story 5 scenario 16: the stunned and enraged chances of each tier. Draws
  # with these numbers are in gacha-p10-arrivals; the eight boxes are in looks.feature.
  # -------------------------------------------------------------------------------------------
  @us5 @c14 @master-save @p13
  Scenario: US5-16 - by default the enraged and stunned chances are 5, 10, 15 and 20% for both
    Then the enraged chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    And the stunned chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum

  @us5 @c14 @master-save @p13
  Scenario: US5-16 - changing one number leaves the other seven as they were
    When the "Silver" enraged chance is set to 42%
    Then the enraged chances are 5% for Bronze, 42% for Silver, 15% for Gold and 20% for Platinum
    And the stunned chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    When the "Gold" stunned chance is set to 0%
    Then the enraged chances are 5% for Bronze, 42% for Silver, 15% for Gold and 20% for Platinum
    And the stunned chances are 5% for Bronze, 10% for Silver, 0% for Gold and 20% for Platinum

  # The number being set is the one cut down; the other keeps its value.
  @us5 @c14 @edge @master-save @p13
  Scenario: US5-16 - a tier's two chances never add up to more than 100
    When the "Bronze" enraged chance is set to 70%
    And the "Bronze" stunned chance is set to 50%
    Then the "Bronze" enraged chance is 70%
    And the "Bronze" stunned chance is 30%
    When the "Bronze" enraged chance is set to 100%
    Then the "Bronze" enraged chance is 70%
    And the "Bronze" stunned chance is 30%
    # Gold starts at its default of 15% each, so 90% stunned is cut down to 85%.
    When the "Gold" stunned chance is set to 90%
    Then the "Gold" stunned chance is 85%
    And the "Gold" enraged chance is 15%
    # With enraged out of the way 90% fits, and it's then enraged that is cut down.
    When the "Gold" enraged chance is set to 0%
    And the "Gold" stunned chance is set to 90%
    And the "Gold" enraged chance is set to 90%
    Then the "Gold" stunned chance is 90%
    And the "Gold" enraged chance is 10%

  @us5 @c14 @edge @master-save @p13
  Scenario: US5-16 - each chance stays between 0 and 100
    When the "Platinum" stunned chance is set to 0%
    And the "Platinum" enraged chance is set to 150%
    Then the "Platinum" enraged chance is 100%
    And the "Platinum" stunned chance is 0%
    When the "Platinum" stunned chance is set to 1%
    Then the "Platinum" stunned chance is 0%
    When the "Platinum" enraged chance is set to -5%
    Then the "Platinum" enraged chance is 0%

  @us5 @c14 @master-save @p13
  Scenario: US5-16 - the numbers are kept when another arrival option is picked and after a restart
    Given the arrival option is set to "Chance"
    When the "Bronze" enraged chance is set to 1%
    And the "Bronze" stunned chance is set to 2%
    And the "Silver" enraged chance is set to 33%
    And the "Silver" stunned chance is set to 44%
    And the "Gold" enraged chance is set to 0%
    And the "Gold" stunned chance is set to 100%
    And the "Platinum" enraged chance is set to 60%
    And the "Platinum" stunned chance is set to 40%
    And the arrival option is set to "Neutral"
    And the arrival option is set to "Chance"
    And I write the gacha options to a temporary file and read them back
    Then the enraged chances are 1% for Bronze, 33% for Silver, 0% for Gold and 60% for Platinum
    And the stunned chances are 2% for Bronze, 44% for Silver, 100% for Gold and 40% for Platinum

  @us5 @c14 @master-save @p13
  Scenario: US5-16 - reset to defaults brings back 5, 10, 15 and 20% for both
    When the "Bronze" enraged chance is set to 50%
    And the "Silver" stunned chance is set to 60%
    And the "Gold" enraged chance is set to 0%
    And the "Platinum" stunned chance is set to 80%
    And I reset the gacha options to defaults
    Then the enraged chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    And the stunned chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    And every gacha option is at its default

  # Price 0 with no silver anywhere on the map, then back up again.
  @us3 @edge @master-save
  Scenario: Edge - a price of 0 makes the tier's draws free, and raising it charges again
    Given a gacha worker "Hal" stands at (100, 96)
    When the "Bronze" price is set to 0
    And I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then 1 new animals have come out of the machine
    When the "Bronze" price is set to 40
    And I order a "Bronze" draw at the machine
    And the game runs for 1000 ticks
    Then 1 new animals have come out of the machine
    And nobody has a gacha job
