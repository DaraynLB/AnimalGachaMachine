@p10
Feature: Animal Gacha Machine - how animals arrive, and prizes that vanish
  Spec 001, User Story 5, scenarios 6 to 12 (C6, FR-033, FR-037). Second playtest build, phase 10
  (tasks T067). A prize vanishes when a step destroys the drawn animal, as some modded creatures
  destroy themselves. "The new animal" is the last one to have come out and still on the map.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  # -------------------------------------------------------------------------------------------
  # The arrival option
  # -------------------------------------------------------------------------------------------
  @us5 @c6 @master-save
  Scenario: US5-6 - animals arrive neutral by default
    Then the arrival option is "Neutral"
    When a free "Bronze" draw happens at the machine
    Then every new animal is wild, not tame and not hostile
    And no new animal is stunned

  @us5 @c6 @master-save
  Scenario: US5-7 - stunned: a colonist's draw gives a stunned animal and the message says so
    Given the arrival option is set to "Stunned"
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is stunned
    And a message says the new animal came from the "Bronze" tier stunned

  # 7.77 seconds at normal speed is 466 ticks.
  @us5 @c6 @master-save
  Scenario: US5-7 - stunned lasts 466 ticks, the animal doesn't move, then behaves normally
    Given the arrival option is set to "Stunned"
    When a free "Bronze" draw happens at the machine
    Then every new animal has 466 ticks of stun left
    When the game runs for 450 ticks
    Then every new animal is stunned
    And no new animal has moved
    When the game runs for 30 ticks
    Then no new animal is stunned
    And every new animal is wild, not tame and not hostile

  @us5 @c6 @master-save
  Scenario: US5-7 - both animals of a lucky draw arrive stunned, and the letter says so for each
    Given the arrival option is set to "Stunned"
    And the second animal chance is set to 100%
    When a free "Bronze" draw happens at the machine
    Then 2 new animals have come out of the machine
    And every new animal is stunned
    And the lucky letter says of every new animal that it is stunned

  @us5 @c6 @master-save
  Scenario: US5-8 - enraged: the animal is a manhunter and the message warns the player
    Given the arrival option is set to "Enraged"
    When a free "Bronze" draw happens at the machine
    Then every new animal is in the manhunter state
    And a warning message says the new animal came from the "Bronze" tier enraged

  @us5 @c6 @master-save
  Scenario: US5-8 - both animals of a lucky draw arrive enraged, and the letter warns about each
    Given the arrival option is set to "Enraged"
    And the second animal chance is set to 100%
    When a free "Bronze" draw happens at the machine
    Then 2 new animals have come out of the machine
    And every new animal is in the manhunter state
    And the lucky letter says of every new animal that it is enraged

  # FR-033: the default chances (confirmed by the customer, question 18): enraged by tier, and
  # stunned equally often. Bounds are 5 standard deviations over 10,000 rolls, so a correct build
  # fails this by chance less than once in 100,000 runs.
  @us5 @c6 @master-save
  Scenario: US5-9 - a chance of stunned or enraged follows the tier
    Then over 10000 arrival rolls in the "Bronze" tier with the option "Chance" an animal is enraged 391 to 609 times and stunned 391 to 609 times
    And over 10000 arrival rolls in the "Silver" tier with the option "Chance" an animal is enraged 850 to 1150 times and stunned 850 to 1150 times
    And over 10000 arrival rolls in the "Gold" tier with the option "Chance" an animal is enraged 1321 to 1679 times and stunned 1321 to 1679 times
    And over 10000 arrival rolls in the "Platinum" tier with the option "Chance" an animal is enraged 1800 to 2200 times and stunned 1800 to 2200 times

  @us5 @c6 @edge @master-save
  Scenario: US5-9 - the other three choices are never left to chance
    Then over 1000 arrival rolls in the "Platinum" tier with the option "Neutral" an animal is enraged 0 to 0 times and stunned 0 to 0 times
    And over 1000 arrival rolls in the "Platinum" tier with the option "Stunned" an animal is enraged 0 to 0 times and stunned 1000 to 1000 times
    And over 1000 arrival rolls in the "Platinum" tier with the option "Enraged" an animal is enraged 1000 to 1000 times and stunned 0 to 0 times

  @us5 @c6 @master-save
  Scenario: US5-9 - each animal of a lucky draw is rolled by itself
    Given the arrival option is set to "Chance"
    And the second animal chance is set to 100%
    Then 100 free lucky draws from the "Bronze" tier report each animal's own arrival, and in some the two differ

  # -------------------------------------------------------------------------------------------
  # C14, FR-040, US5-16: draws use the player's own chances
  # -------------------------------------------------------------------------------------------
  @us5 @c14 @master-save @p13
  Scenario: US5-16 - a tier's own numbers are used and the other tiers keep theirs
    Given the "Bronze" stunned chance is set to 0%
    And the "Bronze" enraged chance is set to 100%
    Then over 1000 arrival rolls in the "Bronze" tier with the option "Chance" an animal is enraged 1000 to 1000 times and stunned 0 to 0 times
    And over 10000 arrival rolls in the "Silver" tier with the option "Chance" an animal is enraged 850 to 1150 times and stunned 850 to 1150 times
    And over 10000 arrival rolls in the "Gold" tier with the option "Chance" an animal is enraged 1321 to 1679 times and stunned 1321 to 1679 times
    And over 10000 arrival rolls in the "Platinum" tier with the option "Chance" an animal is enraged 1800 to 2200 times and stunned 1800 to 2200 times

  # Enraged and stunned have their own numbers. Bounds are 5 standard deviations over 10,000 rolls.
  @us5 @c14 @master-save @p13
  Scenario: US5-16 - different enraged and stunned numbers each come out as often as set
    Given the "Silver" enraged chance is set to 30%
    And the "Silver" stunned chance is set to 50%
    Then over 10000 arrival rolls in the "Silver" tier with the option "Chance" an animal is enraged 2770 to 3230 times and stunned 4750 to 5250 times

  @us5 @c14 @edge @master-save @p13
  Scenario: US5-16 - two numbers that make 100 leave no animal neutral
    Given the "Gold" enraged chance is set to 60%
    And the "Gold" stunned chance is set to 40%
    Then over 10000 arrival rolls in the "Gold" tier with the option "Chance" an animal is enraged 5755 to 6245 times and stunned 3755 to 4245 times
    And over 1000 arrival rolls in the "Gold" tier with the option "Chance" no animal is neutral

  @us5 @c14 @edge @master-save @p13
  Scenario: US5-16 - with both numbers at 0 every animal is neutral
    Given the "Platinum" enraged chance is set to 0%
    And the "Platinum" stunned chance is set to 0%
    Then over 1000 arrival rolls in the "Platinum" tier with the option "Chance" an animal is enraged 0 to 0 times and stunned 0 to 0 times

  @us5 @c14 @master-save @p13
  Scenario: US5-16 - a real draw uses the tier's enraged number
    Given the arrival option is set to "Chance"
    And the "Bronze" stunned chance is set to 0%
    And the "Bronze" enraged chance is set to 100%
    When a free "Bronze" draw happens at the machine
    Then every new animal is in the manhunter state
    And a warning message says the new animal came from the "Bronze" tier enraged

  @us5 @c14 @master-save @p13
  Scenario: US5-16 - a real draw uses the tier's stunned number
    Given the arrival option is set to "Chance"
    And the "Gold" enraged chance is set to 0%
    And the "Gold" stunned chance is set to 100%
    When a free "Gold" draw happens at the machine
    Then every new animal is stunned
    And a message says the new animal came from the "Gold" tier stunned

  @us5 @c14 @edge @master-save @p13
  Scenario: US5-16 - the other three arrival options ignore the numbers
    Given the "Bronze" stunned chance is set to 0%
    And the "Bronze" enraged chance is set to 100%
    Then over 1000 arrival rolls in the "Bronze" tier with the option "Neutral" an animal is enraged 0 to 0 times and stunned 0 to 0 times
    And over 1000 arrival rolls in the "Bronze" tier with the option "Stunned" an animal is enraged 0 to 0 times and stunned 1000 to 1000 times

  @us5 @c6 @edge @master-save
  Scenario: US5-6 - the arrival choice is kept after a restart, and reset returns it to neutral
    Given the arrival option is set to "Enraged"
    When I write the gacha options to a temporary file and read them back
    Then the arrival option is "Enraged"
    When I reset the gacha options to defaults
    Then the arrival option is "Neutral"
    And every gacha option is at its default

  # -------------------------------------------------------------------------------------------
  # Vanished prizes
  # -------------------------------------------------------------------------------------------
  @us5 @bug @master-save
  Scenario: US5-10 - a prize that vanishes is replaced once, free, with a different animal of its tier
    Given a gacha worker "Hal" stands at (100, 96)
    And 2 times the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 8 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 2 new animals have come out of the machine
    And the replacement is a different kind of animal from the "Bronze" tier
    And the new animal is within 3 cells of the machine
    And a message says the vanished animal was replaced by the new one from the "Bronze" tier
    When the game runs for 120 ticks
    Then 2 new animals have come out of the machine
    And exactly 1 times the "Bronze" price in silver has been used up
    And the colony has made 1 pulls, 1 since the last golden token
    And "Hal" has 1 gambling memories giving 1 mood

  # Late in the watched second, and with lucky drops on for the replacement: no new rolls.
  @us5 @bug @edge @master-save
  Scenario: US5-10 - a prize that vanishes late in the first second is still replaced, without new lucky rolls
    Given a free "Bronze" draw happens at the machine
    When the game runs for 50 ticks
    And both lucky drop chances are set to 100%
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 2 new animals have come out of the machine
    And no golden token is on the map
    And no gacha letter was sent

  @us5 @bug @c6 @master-save
  Scenario: US5-10 - the replacement arrives the way the option says
    Given the arrival option is set to "Stunned"
    And a free "Bronze" draw happens at the machine
    When the game runs for 8 ticks
    And the new animal removes itself without dying
    And the game runs for 2 ticks
    Then the new animal is stunned
    And the message about the replacement says that it is stunned

  # A replacement is watched too, up to three of them. After the third the payment comes back.
  @us5 @bug @edge @master-save
  Scenario: US5-10 - replacements that vanish are replaced up to three times, then the payment is returned
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 4 new animals have come out of the machine
    And every new animal is a different kind
    When the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 4 new animals have come out of the machine
    And a message says the last vanished animal could not be replaced and the payment was returned
    And no silver has been used up

  @us5 @bug @master-save
  Scenario: US5-11 - nothing can replace the paid animal: the silver is returned and a message says so
    Given only "Squirrel" is included in its tier
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 8 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 1 new animals have come out of the machine
    And a message says the last vanished animal could not be replaced and the payment was returned
    And no silver has been used up

  @us5 @bug @edge @master-save
  Scenario: US5-11 - nothing can replace a golden token draw's animal: the token is returned
    Given only "Squirrel" is included in its tier
    And a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    When I order a golden token "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then no golden token is on the map
    When the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 1 golden tokens are on the map
    And a message says the last vanished animal could not be replaced and the payment was returned

  @us5 @bug @edge @master-save
  Scenario: US5-11 - a free second animal that vanishes with nothing to replace it is only reported
    Given only "Squirrel" is included in its tier
    And the second animal chance is set to 100%
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 2 new animals have come out of the machine, at most 3000 ticks
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 2 new animals have come out of the machine
    And a message says the free vanished animal could not be replaced
    And exactly 1 times the "Bronze" price in silver has been used up

  @us5 @bug @edge @master-save
  Scenario: US5-11 - the machine is gone when the prize vanishes: the payment is returned where the animal was
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the gacha machine is destroyed
    And the new animal removes itself without dying
    And the game runs for 5 ticks
    Then 1 new animals have come out of the machine
    And a message says the last vanished animal could not be replaced and the payment was returned
    And no silver has been used up

  # -------------------------------------------------------------------------------------------
  # US5-12 - only an animal that is gone without dying is replaced
  # -------------------------------------------------------------------------------------------
  @us5 @bug @master-save
  Scenario: US5-12 - a drawn animal that dies in the first second is not replaced
    Given a free "Bronze" draw happens at the machine
    When the game runs for 8 ticks
    And the new animal dies
    And the game runs for 120 ticks
    Then 1 new animals have come out of the machine
    And no message says a gacha animal vanished

  @us5 @bug @master-save
  Scenario: US5-12 - a drawn animal that walks away is not replaced
    Given a free "Bronze" draw happens at the machine
    When the game runs for 8 ticks
    And the new animal is moved 20 cells away from the machine
    And the game runs for 120 ticks
    Then 1 new animals have come out of the machine
    And no message says a gacha animal vanished

  # Carried, or latched on to someone: off the map but not destroyed.
  @us5 @bug @edge @master-save
  Scenario: US5-12 - a drawn animal that is off the map but not destroyed is not replaced
    Given a free "Bronze" draw happens at the machine
    When the game runs for 8 ticks
    And the new animal is taken off the map without being destroyed
    And the game runs for 120 ticks
    Then 1 new animals have come out of the machine
    And no message says a gacha animal vanished

  @us5 @bug @edge @master-save
  Scenario: US5-12 - an animal that vanishes after the first second is not replaced
    Given a free "Bronze" draw happens at the machine
    When the game runs for 90 ticks
    And the new animal removes itself without dying
    And the game runs for 30 ticks
    Then 1 new animals have come out of the machine
    And no message says a gacha animal vanished
