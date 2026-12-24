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

  # The options pictures reset first: the Background turns the lucky chances off, and these show
  # what the player sees by default.
  @looks @master-save
  Scenario: Look - the mod options, tiers and chances tab
    Given I reset the gacha options to defaults
    When I open the gacha mod options on the "Tiers and chances" tab
    Then I take a screenshot "options-tiers-and-chances"

  # With one animal moved by hand, so its mark shows.
  @looks @master-save
  Scenario: Look - the mod options, animals tab
    Given I reset the gacha options to defaults
    And "Squirrel" is moved to the "Gold" tier by hand
    When I open the gacha mod options on the "Animals" tab
    Then I take a screenshot "options-animals"

  # C13. The list is set after the window opens, as opening it clears the list's filters.
  @looks @master-save @p13
  Scenario: Look - the animals tab sorted by tier, top of the list
    When I open the gacha mod options on the "Animals" tab
    And I set the animal list's sort to "by tier"
    Then the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier
    And I take a screenshot "options-animals-by-tier"

  @looks @master-save @p13
  Scenario: Look - the animals tab sorted by tier, where Bronze turns into Silver
    When I open the gacha mod options on the "Animals" tab
    And I set the animal list's sort to "by tier"
    And I scroll the options' animal list to the first "Silver" animal
    Then I take a screenshot "options-animals-by-tier-bronze-to-silver"

  @looks @master-save @p13
  Scenario: Look - the animals tab with one tier filtered
    Given "Squirrel" is moved to the "Gold" tier by hand
    When I open the gacha mod options on the "Animals" tab
    And I set the animal list's tier filter to "Gold"
    Then the animal list shows exactly the animals of the "Gold" tier, in the usual order
    And I take a screenshot "options-animals-gold-only"

  # -------------------------------------------------------------------------------------------
  # Second playtest build. The phase tag says from when a scenario can pass (step code: T073).
  # The "options-tiers-and-chances" picture above also shows the second animal column and the
  # note about usual values from phase 8 on.
  # -------------------------------------------------------------------------------------------
  @looks @master-save @p8
  Scenario: Look - the mod options, a creature left out for having no market value
    Given the race of "Squirrel" has no market value listed for this scenario
    When I open the gacha mod options on the "Animals" tab
    And I scroll the options' animal list to "Squirrel"
    Then "Squirrel" is not included
    And I take a screenshot "options-animals-no-market-value"

  # C15. No listed mod is in the test mod list, so Cougar stands in (see gacha-p15-offmods); its
  # row is therefore listed under this mod's name.
  @looks @master-save @p15
  Scenario: Look - the mod options, a creature left out because its mod is off by default
    Given "Cougar" counts as from a mod that is off by default for this scenario
    When I open the gacha mod options on the "Animals" tab
    And I scroll the options' animal list to "Cougar"
    Then "Cougar" is left out because its mod is off by default
    And I take a screenshot "options-animals-mod-off-by-default"

  @looks @master-save @p9
  Scenario: Look - the warning pop-up on the first machine
    Given this colony has not been warned about the gacha machine
    When I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    And a gacha machine stands at (100, 100)
    Then the gacha warning is open, titled "Gacha machine", with the customer's text and one OK button
    And I take a screenshot "warning-popup"

  @looks @master-save @p9
  Scenario: Look - the machine's panel with the pull counts
    Given a gacha machine stands at (100, 100)
    When I move the camera to (100, 100)
    And I zoom the camera to 12 cells
    And a free "Bronze" draw happens at the machine
    And a free "Bronze" draw happens at the machine
    And I select the gacha machine
    And the game runs for 5 ticks
    Then the colony has made 2 pulls, 2 since the last golden token
    And I take a screenshot "panel-pull-counts"

  # A real draw, so the colonist gets the memory.
  @looks @master-save @p9
  Scenario: Look - the mood memory in the colonist's Needs tab
    Given a gacha machine stands at (100, 100)
    And a gacha worker "Hal" stands at (100, 96)
    And the "Bronze" price in silver lies near the machine
    When I order a "Bronze" draw at the machine
    And I let the game run until 1 new animals have come out of the machine, at most 3000 ticks
    And I move the camera to (100, 98)
    And I zoom the camera to 12 cells
    And I open the needs tab of "Hal"
    Then "Hal" has 1 gambling memories giving 1 mood
    And I take a screenshot "mood-needs-tab"

  @looks @master-save @p10
  Scenario: Look - a stunned animal and its message
    Given a gacha machine stands at (100, 100)
    And the arrival option is set to "Stunned"
    # A thrumbo, so the game's "STUN" label doesn't cover the whole animal.
    And only "Thrumbo" is included in its tier
    When I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    And a free "Platinum" draw happens at the machine
    # The sparkles last about 90 ticks and hide the animal; the stun lasts 466.
    And the game runs for 120 ticks
    Then every new animal is stunned
    And I take a screenshot "arrival-stunned"

  @looks @master-save @p10
  Scenario: Look - an enraged animal and its message
    Given a gacha machine stands at (100, 100)
    And the arrival option is set to "Enraged"
    When I move the camera to (100, 100)
    And I zoom the camera to 8 cells
    And a free "Bronze" draw happens at the machine
    # As above. An enraged animal runs off in that time, so the camera follows it.
    And the game runs for 120 ticks
    And I move the camera to the new animal
    Then every new animal is in the manhunter state
    And I take a screenshot "arrival-enraged"

  # The eight boxes, with their default numbers (C14).
  @looks @master-save @p13
  Scenario: Look - the mod options with the chance of stunned or enraged picked
    Given I reset the gacha options to defaults
    And the arrival option is set to "Chance"
    When I open the gacha mod options on the "Tiers and chances" tab
    Then the enraged chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    And the stunned chances are 5% for Bronze, 10% for Silver, 15% for Gold and 20% for Platinum
    And I take a screenshot "options-arrival-chance"

  @looks @master-save @p13
  Scenario: Look - the mod options with enraged picked, no number boxes
    Given I reset the gacha options to defaults
    And the arrival option is set to "Enraged"
    When I open the gacha mod options on the "Tiers and chances" tab
    Then I take a screenshot "options-arrival-enraged-no-boxes"
