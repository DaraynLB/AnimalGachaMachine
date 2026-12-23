@p9
Feature: Animal Gacha Machine - the warning, the mood boost and the pull counter
  Spec 001, User Story 5, scenarios 1 to 5 (C5, C7, C9). Second playtest build, phase 9
  (tasks T062).

  The warning pop-up pauses the game. "The loaded map matches the master test map definition"
  marks the colony as already warned, so only the scenarios that say "has not been warned" see it.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition

  # The memory is checked here and not in loads-cleanly, which also runs in earlier phases.
  @us5 @master-save
  Scenario: US5-3 - the mood memory is "It's not gambling", +1 each, up to 10, for one day
    Then def "AGM_NotGambling" exists
    And the gambling memory is called "It's not gambling" and described "Just one more pull. I'll win big this time!"
    And the gambling memory gives 1 mood, stacks to 10 and lasts 1 day

  # -------------------------------------------------------------------------------------------
  # US5-1, US5-2, FR-032 - the warning
  # -------------------------------------------------------------------------------------------
  @us5 @c5 @master-save
  Scenario: US5-1 - the first machine shows the warning with the customer's text, and only the first
    Given this colony has not been warned about the gacha machine
    When a gacha machine stands at (100, 100)
    Then the gacha warning is open, titled "Gacha machine", with the customer's text and one OK button
    When I close the gacha warning
    And a gacha machine stands at (110, 100)
    Then no gacha warning is open
    When I save and reload the game
    Then no gacha warning popped up while the save loaded
    When a gacha machine stands at (120, 100)
    Then no gacha warning is open
    And the master test save "gacha-base" was not changed

  # "Finished": placing the order for a machine isn't enough, a colonist has to complete it.
  @us5 @c5 @master-save
  Scenario: US5-1 - a blueprint or a frame shows no warning, finishing the machine does
    Given this colony has not been warned about the gacha machine
    And a gacha worker "Hal" stands at (100, 96)
    And a gacha machine blueprint and frame of "BlocksMarble" blocks and "Steel" metal stand at (99, 100) and (101, 100)
    Then no gacha warning is open
    When "Hal" completes the gacha machine frame at (101, 100)
    Then the gacha warning is open, titled "Gacha machine", with the customer's text and one OK button

  # A colony from before this version: it has a machine and has never been warned.
  @us5 @c5 @master-save
  Scenario: US5-2 - loading a colony that already has a machine shows nothing, the next machine does
    Given a gacha machine stands at (100, 100)
    And this colony has not been warned about the gacha machine
    When I save and reload the game
    Then no gacha warning popped up while the save loaded
    And this colony is still not marked as warned
    When a gacha machine stands at (110, 100)
    Then the gacha warning is open, titled "Gacha machine", with the customer's text and one OK button
    And the master test save "gacha-base" was not changed

  # -------------------------------------------------------------------------------------------
  # US5-3, FR-034 - the mood boost. Always a real order and a real colonist.
  # -------------------------------------------------------------------------------------------
  @us5 @c7 @master-save
  Scenario: US5-3 - a silver, a token and a free draw each give the puller +1, and nobody else
    Given a gacha machine stands at (100, 100)
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    Then "Hal" has 0 gambling memories giving 0 mood
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then "Hal" has 1 gambling memories giving 1 mood
    And no colonist other than "Hal" has a gambling memory
    When 1 golden tokens lie near the machine
    And I order a golden token "Bronze" draw at the machine
    And I let the game run until 2 new animals have come out of the machine, at most 3000 ticks
    Then "Hal" has 2 gambling memories giving 2 mood
    When the "Bronze" price is set to 0
    And I order a "Bronze" draw at the machine
    And I let the game run until 3 new animals have come out of the machine, at most 3000 ticks
    Then "Hal" has 3 gambling memories giving 3 mood
    And no colonist other than "Hal" has a gambling memory

  @us5 @c7 @edge @master-save
  Scenario: US5-3 - the boost stops at +10
    Given a gacha machine stands at (100, 100)
    And a gacha worker "Hal" stands at (100, 96)
    When the "Bronze" price is set to 0
    And I order a "Bronze" draw at the machine
    And the order is set to repeat 12 times
    And I let the game run until 12 new animals have come out of the machine, at most 12000 ticks
    Then "Hal" has 10 gambling memories giving 10 mood
    And the colony has made 12 pulls, 12 since the last golden token

  @us5 @c7 @master-save
  Scenario: US5-3 - each memory fades by itself after one day
    Given a gacha machine stands at (100, 100)
    And a gacha worker "Hal" stands at (100, 96)
    When the "Bronze" price is set to 0
    And I order a "Bronze" draw at the machine
    And the order is set to repeat 2 times
    And I let the game run until 2 new animals have come out of the machine, at most 5000 ticks
    And I make the oldest gambling memory of "Hal" 58000 ticks older
    And the game runs for 600 ticks
    Then "Hal" has 2 gambling memories giving 2 mood
    When I make the oldest gambling memory of "Hal" 2000 ticks older
    And the game runs for 600 ticks
    Then "Hal" has 1 gambling memories giving 1 mood

  # -------------------------------------------------------------------------------------------
  # US5-4 - nothing for a draw that didn't happen
  # -------------------------------------------------------------------------------------------
  @us5 @c7 @c9 @edge @master-save
  Scenario: US5-4 - a draw interrupted at the lever gives no mood and isn't counted
    Given a gacha machine stands at (100, 100)
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until "Hal" is pulling the lever, at most 2000 ticks
    And I draft the gacha worker "Hal"
    And the game runs for 300 ticks
    Then no new animal has come out of the machine
    And "Hal" has 0 gambling memories giving 0 mood
    And the colony has made 0 pulls, 0 since the last golden token

  @us5 @c7 @c9 @edge @master-save
  Scenario: US5-4 - a draw that jams gives no mood and isn't counted
    Given a gacha machine stands at (100, 100)
    And only "Squirrel" is included in its tier
    And making a "Squirrel" is broken for this scenario
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until a gacha message says "The gacha machine jammed. The payment was returned.", at most 3000 ticks
    And I draft the gacha worker "Hal"
    Then "Hal" has 0 gambling memories giving 0 mood
    And the colony has made 0 pulls, 0 since the last golden token

  # -------------------------------------------------------------------------------------------
  # US5-5, FR-036 - the counter. Free draws count as pulls too (contracts/test-hooks.md).
  # -------------------------------------------------------------------------------------------
  @us5 @c9 @master-save
  Scenario: US5-5 - every machine shows the colony's pulls, and a golden token starts the second count again
    Given a gacha machine stands at (100, 100)
    And a gacha machine stands at (110, 100)
    Then the colony has made 0 pulls, 0 since the last golden token
    And the panel of the gacha machine at (100, 100) shows 0 pulls and 0 since the last golden token
    When 2 free draws from the "Bronze" tier give 1 animals each
    Then the panel of the gacha machine at (100, 100) shows 2 pulls and 2 since the last golden token
    And the panel of the gacha machine at (110, 100) shows 2 pulls and 2 since the last golden token
    When the golden token chance is set to 100%
    And 1 free draws from the "Bronze" tier give 1 animals each
    Then the colony has made 3 pulls, 0 since the last golden token
    When the golden token chance is set to 0%
    And 1 free draws from the "Bronze" tier give 1 animals each
    Then the colony has made 4 pulls, 1 since the last golden token
    And the panel of the gacha machine at (110, 100) shows 4 pulls and 1 since the last golden token

  # One lever pull is one pull, however many animals come out.
  @us5 @c9 @edge @master-save
  Scenario: US5-5 - a buy one get one draw counts as one pull
    Given a gacha machine stands at (100, 100)
    When the second animal chance is set to 100%
    And 1 free draws from the "Bronze" tier give 2 animals each
    Then the colony has made 1 pulls, 1 since the last golden token

  @us5 @c9 @master-save
  Scenario: US5-5 - the counts survive saving, loading and building the machine again
    Given a gacha machine stands at (100, 100)
    When 3 free draws from the "Bronze" tier give 1 animals each
    And I save and reload the game
    Then the colony has made 3 pulls, 3 since the last golden token
    When the gacha machine is destroyed
    And a gacha machine stands at (104, 100)
    Then the panel of the gacha machine at (104, 100) shows 3 pulls and 3 since the last golden token
    And the master test save "gacha-base" was not changed
