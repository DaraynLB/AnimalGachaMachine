Feature: Animal Gacha Machine - lucky drops and the golden token
  Spec 001, User Story 2 (tasks T030). Chances are tested at 0% and 100%, and over 1,000 rolls.
  The fanfare's sparkle size and sound are checked by hand and in looks.feature; here the letter
  stands for "bigger fanfare".

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  @us2 @master-save
  Scenario: US2-1 - at 100% buy one get one, a Silver draw gives two Silver animals for one price and a letter
    Given the second animal chance is set to 100%
    And a gacha worker "Hal" stands at (100, 96)
    And 2 times the "Silver" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Silver" draw at the machine
    And I let the game run until 2 new animals have come out of the machine, at most 6000 ticks
    And the game runs for 600 ticks
    Then 2 new animals have come out of the machine
    And exactly 1 times the "Silver" price in silver has been used up
    And every new animal is from the "Silver" tier
    And every new animal is wild, not tame and not hostile
    And a lucky letter titled "Lucky draw!" names every new animal and the "Silver" tier and points at one of them
    And no golden token is on the map

  @us2 @master-save
  Scenario: US2-2 - at 100% golden token, a draw gives the animal, a token next to the machine and a letter
    Given def "AGM_GoldenToken" exists
    And the golden token chance is set to 100%
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then 1 new animals have come out of the machine
    And 1 golden tokens are on the map
    And a golden token lies near the machine
    And a lucky letter titled "Golden token!" names every new animal and the "Bronze" tier and points at one of them

  @us2 @master-save
  Scenario: US2-3 - at 0% there is never a second animal or a token, only the sparkle and message
    Then 40 free draws from the "Bronze" tier give one animal each, no token, no letter and only the normal message

  # SC-004, checked over 10,000 rolls per tier with bounds of 5 standard deviations (inside SC-004's
  # ranges; the token 0.5 to 1.5%), so a correct build fails by chance less than once in 100,000 runs.
  @us2 @master-save @p8
  Scenario: US2-4 - at the default chances, 10,000 rolls per tier give its second animal chance and 1% tokens
    Given the gacha options are at their defaults
    Then over 10000 lucky rolls in the "Bronze" tier a second animal comes up 850 to 1150 times and a golden token 50 to 150 times
    And over 10000 lucky rolls in the "Silver" tier a second animal comes up 572 to 828 times and a golden token 50 to 150 times
    And over 10000 lucky rolls in the "Gold" tier a second animal comes up 391 to 609 times and a golden token 50 to 150 times
    And over 10000 lucky rolls in the "Platinum" tier a second animal comes up 214 to 386 times and a golden token 50 to 150 times

  @us2 @master-save
  Scenario: US2-5 - there is a golden token draw for each tier, after the four silver draws
    Then def "AGM_TokenDraw_Bronze" exists
    And def "AGM_TokenDraw_Silver" exists
    And def "AGM_TokenDraw_Gold" exists
    And def "AGM_TokenDraw_Platinum" exists
    And the machine lists exactly the four silver draws and then the four golden token draws
    And each golden token order asks for exactly 1 golden token and no silver

  @us2 @master-save
  Scenario: US2-6 - a Platinum golden token draw uses the token and no silver
    Given a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    And the "Platinum" price in silver lies near the machine
    And I note the silver on the map
    When I order a golden token "Platinum" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is from the "Platinum" tier
    And no golden token is on the map
    And no silver has been used up
    And a message names the new animal and says it came from the "Platinum" tier

  @us2 @master-save
  Scenario: US2-7 - a golden token draw with no token waits, even with plenty of silver
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Platinum" price in silver lies near the machine
    And I note the silver on the map
    When I order a golden token "Bronze" draw at the machine
    And the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up

  @us2 @master-save @p8
  Scenario: US2-8 - a golden token is still there after saving and loading, and can be spent
    Given a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    Then the golden token can be stored, stacked and sold, is worth 2250 silver and no trader stocks it
    When I save and reload the game
    Then 1 golden tokens are on the map
    When I order a golden token "Gold" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is from the "Gold" tier
    And no golden token is on the map
    And the master test save "gacha-base" was not changed

  # Also the edge case "both lucky drops on one draw".
  @us2 @edge @master-save
  Scenario: US2-9 - a token draw rolls both lucky drops itself: two animals, a new token and one Jackpot letter
    Given both lucky drop chances are set to 100%
    And a gacha worker "Hal" stands at (100, 96)
    And 1 golden tokens lie near the machine
    When I order a golden token "Bronze" draw at the machine
    And I let the game run until 2 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 600 ticks
    Then 2 new animals have come out of the machine
    And every new animal is from the "Bronze" tier
    And 1 golden tokens are on the map
    And a lucky letter titled "Jackpot!" names every new animal and the "Bronze" tier and points at one of them
    And exactly 1 gacha letters were sent
