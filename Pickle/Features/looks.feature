Feature: Animal Gacha Machine - look states
  One scenario per way the mod can look, each ending in a named screenshot for the Lead
  Developer's look check (tasks T044). Run with -Filter @looks. The screenshot is the point; the
  assertions only show the state was reached. Lucky drops are off except where asked for.

  Background:
    Given the gacha options are at their defaults
    And both lucky drop chances are set to 0%
    And the master test save "gacha-base" is up to date
    And the save "gacha-base" is loaded
    And the loaded map matches the master test map definition

  @looks @master-save
  Scenario: Look - the machine idle
    Given a gacha machine stands at (100, 100)
    When the game runs for 5 ticks
    And I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    Then I take a screenshot "idle"

  # All variants must look the same: no metal tint.
  @looks @master-save
  Scenario: Look - different stones and metals side by side
    Given a gacha machine of "BlocksGranite" blocks and "Steel" metal stands at (98, 100)
    And a gacha machine of "BlocksMarble" blocks and "Gold" metal stands at (100, 100)
    And a gacha machine of "BlocksSandstone" blocks and "Uranium" metal stands at (102, 100)
    When the game runs for 5 ticks
    And I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    Then I take a screenshot "materials-no-tint"

  @looks @master-save
  Scenario: Look - the blueprint and the frame
    Given a gacha machine blueprint and frame of "BlocksMarble" blocks and "Gold" metal stand at (99, 100) and (101, 100)
    When the game runs for 5 ticks
    And I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    Then I take a screenshot "blueprint-and-frame"

  @looks @master-save
  Scenario: Look - the build menu entry
    Given materials for the gacha machine lie on the map
    When I open the build menu at the gacha machine's entry
    Then I take a screenshot "build-menu-entry"

  @looks @master-save
  Scenario: Look - the build menu's list of stones
    Given materials for the gacha machine lie on the map
    When I open the build menu at the gacha machine's entry
    And I click the gacha machine's build menu entry
    Then I take a screenshot "build-menu-stones"

  @looks @master-save
  Scenario: Look - the orders that can be added
    Given a gacha machine stands at (100, 100)
    When I move the camera to (100, 100)
    And I zoom the camera to 12 cells
    And I open the orders tab of the gacha machine
    And I open the machine's add bill list
    Then I take a screenshot "orders-add-list"

  @looks @master-save
  Scenario: Look - the add bill list with an empty tier greyed out
    Given a gacha machine stands at (100, 100)
    And every animal in the "Gold" tier is excluded
    When I move the camera to (100, 100)
    And I zoom the camera to 12 cells
    And I open the orders tab of the gacha machine
    And I open the machine's add bill list
    Then neither "Gold" draw can be ordered, saying "no animals in this tier: check the mod options"
    And I take a screenshot "orders-empty-tier-add-list"

  @looks @master-save
  Scenario: Look - a placed order for a tier that became empty
    Given a gacha machine stands at (100, 100)
    And I order a "Gold" draw at the machine
    And every animal in the "Gold" tier is excluded
    When I move the camera to (100, 100)
    And I zoom the camera to 12 cells
    And I open the orders tab of the gacha machine
    Then every "Gold" order at the machine shows the reason "no animals in this tier: check the mod options"
    And I take a screenshot "orders-empty-tier-waiting"

  @looks @master-save
  Scenario: Look - a normal draw's sparkle and message
    Given a gacha machine stands at (100, 100)
    When I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    And a free "Bronze" draw happens at the machine
    And the game runs for 10 ticks
    Then 1 new animals have come out of the machine
    And I take a screenshot "draw-normal-sparkle"

  @looks @master-save
  Scenario: Look - a lucky draw's effect and letter
    Given a gacha machine stands at (100, 100)
    And both lucky drop chances are set to 100%
    When I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    And a free "Bronze" draw happens at the machine
    And the game runs for 10 ticks
    Then 2 new animals have come out of the machine
    And I take a screenshot "draw-lucky-effect"

  @looks @master-save
  Scenario: Look - the golden token on the ground
    Given a gacha machine stands at (100, 100)
    And 1 golden tokens lie near the machine
    When I move the camera to the golden token
    And I zoom the camera to 8 cells
    And I select the golden token
    And the game runs for 5 ticks
    Then I take a screenshot "golden-token"

  @looks @master-save
  Scenario: Look - the mod options, tiers and chances tab
    When I open the gacha mod options on the "Tiers and chances" tab
    Then I take a screenshot "options-tiers-and-chances"

  # With one animal moved by hand, so its mark shows.
  @looks @master-save
  Scenario: Look - the mod options, animals tab
    Given "Squirrel" is moved to the "Gold" tier by hand
    When I open the gacha mod options on the "Animals" tab
    Then I take a screenshot "options-animals"
