Feature: Animal Gacha Machine - drawing an animal
  Spec 001, User Story 1 (tasks T023). Payment is always checked through a real order and a real
  colonist. "Free draws" call the draw itself without a colonist and take no payment; they are
  only used where nothing about paying is being checked.

  Both lucky drop chances are set to 0% here, so a lucky second animal can't upset a count.

  The machine stands at (100, 100) on a cleared test map, its front (where the colonist stands)
  at (100, 99). The starting colonists are drafted far away; each scenario makes its own worker.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  @us1 @master-save
  Scenario: US1-2 - there is a silver draw for each tier, showing and asking that tier's price
    Then def "AGM_Draw_Bronze" exists
    And def "AGM_Draw_Silver" exists
    And def "AGM_Draw_Gold" exists
    And def "AGM_Draw_Platinum" exists
    And def "AGM_Sparkle" exists
    And the machine lists the silver draws Bronze, Silver, Gold and Platinum first, in that order
    And each silver order is labelled with its tier and that tier's price in silver
    And each silver order asks for exactly its tier's price in silver

  # Also covers US1-4 (wild, calm) and US1-5 (the message).
  @us1 @master-save
  Scenario: US1-3 - a colonist pays the Bronze price, and one wild Bronze animal appears next to the machine with a message
    Given a gacha worker "Hal" stands at (100, 96)
    And 2 times the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 600 ticks
    Then 1 new animals have come out of the machine
    And exactly 1 times the "Bronze" price in silver has been used up
    And every new animal is from the "Bronze" tier
    And every new animal is wild, not tame and not hostile
    And a message names the new animal and says it came from the "Bronze" tier
    And no gacha letter was sent

  # A Platinum price is more than one stack of silver (research R6): nine stacks at 4,500 (R23).
  @us1 @master-save @p8
  Scenario: US1-3 - a Platinum draw gathers several stacks of silver and uses up exactly the price
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Platinum" price in silver lies near the machine
    And 100 silver lies near the machine
    And I note the silver on the map
    When I order a "Platinum" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 12000 ticks
    Then exactly 1 times the "Platinum" price in silver has been used up
    And every new animal is from the "Platinum" tier
    And every new animal is wild, not tame and not hostile

  @us1 @master-save
  Scenario: US1-4 - draws from every tier give wild, calm animals of that tier
    Then 5 free draws from the "Bronze" tier all give a wild, calm animal of that tier
    And 5 free draws from the "Silver" tier all give a wild, calm animal of that tier
    And 5 free draws from the "Gold" tier all give a wild, calm animal of that tier
    And 5 free draws from the "Platinum" tier all give a wild, calm animal of that tier

  # SC-005.
  @us1 @master-save
  Scenario: US1-4 - age and gender are random, so babies and adults of both genders come out
    Given only "Squirrel" is included in its tier
    # Only about 1.4% of squirrels are babies: with at most 1000 draws a correct build fails less than once in a million.
    Then at most 1000 free draws from the "Bronze" tier give both genders, babies and adults

  @us1 @master-save
  Scenario: US1-9 - an insect comes out of the machine like any other animal
    Given only "Megaspider" is included in its tier
    Then 1 free draws from the "Gold" tier all give a wild, calm animal of that tier

  # The last two steps are the control: one more silver and the same order goes through.
  @us1 @master-save
  Scenario: US1-6 - with one silver too few nobody starts, and the draw happens once the price is there
    Given a gacha worker "Hal" stands at (100, 96)
    And one silver less than the "Bronze" price lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up
    When 1 silver lies near the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then 1 new animals have come out of the machine

  @us1 @master-save
  Scenario: US1-6 - silver that can't be reached counts as missing
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies in a sealed room at (120, 100)
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up

  @us1 @master-save
  Scenario: US1-7 - a draw interrupted on the way or at the lever uses no silver and gives no animal
    Given a gacha worker "Hal" stands at (100, 90)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until "Hal" is carrying silver to the machine, at most 2000 ticks
    And I draft the gacha worker "Hal"
    And the game runs for 300 ticks
    Then no new animal has come out of the machine
    And no silver has been used up
    When I release the gacha worker "Hal"
    And I let the game run until "Hal" is pulling the lever, at most 2000 ticks
    And I draft the gacha worker "Hal"
    And the game runs for 300 ticks
    Then no new animal has come out of the machine
    And no silver has been used up
    And the order is still waiting with 1 draws to go

  # Every cell touching the machine is a wall or, in front, holds the colonist and the silver.
  @us1 @master-save
  Scenario: US1-8 - with the cells next to the machine blocked, the animal appears at the nearest free cell
    Given walls fill every cell touching the machine except the spot in front of it
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then every new animal is on a free standable cell 2 cells from the machine

  # "Only silver stops it": no cooldown, no daily limit.
  @us1 @master-save
  Scenario: US1-10 - a counted and then a forever order charge the price every time, until the silver runs out
    Given a gacha worker "Hal" stands at (100, 96)
    And 3 times the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And the order is set to repeat 2 times
    And I let the game run until 2 new animals have come out of the machine, at most 5000 ticks
    And the game runs for 600 ticks
    Then 2 new animals have come out of the machine
    And exactly 2 times the "Bronze" price in silver has been used up
    When the order is set to repeat forever
    And I let the game run until 3 new animals have come out of the machine, at most 3000 ticks
    And the game runs for 1000 ticks
    Then 3 new animals have come out of the machine
    And exactly 3 times the "Bronze" price in silver has been used up

  @us1 @edge @master-save
  Scenario: FR-030 - an ordered draw survives saving and loading, and is then done as normal
    Given a gacha worker "Hal" stands at (100, 96)
    When I order a "Bronze" draw at the machine
    And I save and reload the game
    Then the order is still waiting with 1 draws to go
    When the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    Then exactly 1 times the "Bronze" price in silver has been used up
    And the master test save "gacha-base" was not changed

  @us1 @edge @master-save
  Scenario: Edge - a machine walled in completely: nobody starts and nothing is spent
    Given walls fill every cell touching the machine
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And the game runs for 1000 ticks
    Then nobody has a gacha job
    And no new animal has come out of the machine
    And no silver has been used up

  # The colonist can work the machine here, but there is nowhere for an animal to go.
  @us1 @edge @master-save
  Scenario: Edge - a colonist shut in with the machine, with no free cell for an animal: nothing is spent
    Given a gacha worker "Hal" stands at (100, 99)
    And the "Bronze" price in silver lies in front of the machine
    And walls shut in the machine together with the spot in front of it
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And the game runs for 1500 ticks
    Then the machine has no room to deliver an animal
    And no new animal has come out of the machine
    And no silver has been used up
    And the order is still waiting with 1 draws to go

  @us1 @edge @master-save
  Scenario: Edge - the machine destroyed mid-draw: nothing is spent
    Given a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until "Hal" is pulling the lever, at most 2000 ticks
    And the gacha machine is destroyed
    And the game runs for 600 ticks
    Then no new animal has come out of the machine
    And no silver has been used up
