Feature: Animal Gacha Machine - remaining edge cases
  Spec 001 edge cases that need the finished mod (tasks T043). The other edge cases sit with their
  user story: walled in, no room and machine destroyed in gacha-us1-draw, both lucky drops in
  gacha-us2-lucky, price 0, boundary and ranges in gacha-us3-options, special cases and unknown
  animals in gacha-us4-pool.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition
    And a gacha machine stands at (100, 100)

  # A real removed stone mod is a manual check; this asks the converter the game would ask.
  # No reinstall blueprint here: the machine can't be minified, so the game makes no
  # Blueprint_Install_ def for it and no save can hold one.
  @edge @master-save
  Scenario: Edge - a machine of a removed mod's stone is turned into the granite kind
    Then a save's unknown building "AGM_GachaMachine_AGM_TestNoSuchStone" is loaded as "AGM_GachaMachine"
    And a save's unknown building "Blueprint_AGM_GachaMachine_AGM_TestNoSuchStone" is loaded as "Blueprint_AGM_GachaMachine"
    And a save's unknown building "Frame_AGM_GachaMachine_AGM_TestNoSuchStone" is loaded as "Frame_AGM_GachaMachine"
    And the converter leaves the unknown building "AGM_Test_SomethingElse" alone

  @edge @master-save
  Scenario: Edge - a machine of another stone keeps its stone and its order through saving and loading
    Given a gacha machine of "BlocksMarble" blocks and "Plasteel" metal stands at (110, 100)
    And I order a "Bronze" draw at the machine
    When I save and reload the game
    Then the gacha machine at (110, 100) is made of "BlocksMarble" blocks and "Plasteel" metal
    And the order is still waiting with 1 draws to go
    And the master test save "gacha-base" was not changed

  # FR-007: a failed draw uses nothing. The test breaks the one animal left in the tier.
  @edge @master-save
  Scenario: Edge - a draw that can't make its animal gives the silver back
    Given only "Squirrel" is included in its tier
    And making a "Squirrel" is broken for this scenario
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    And I note the silver on the map
    When I order a "Bronze" draw at the machine
    And I let the game run until a gacha message says "The gacha machine jammed. The payment was returned.", at most 3000 ticks
    And I draft the gacha worker "Hal"
    Then no new animal has come out of the machine
    And no silver has been used up
    And the order is still waiting with 1 draws to go
