Feature: Animal Gacha Machine loads cleanly
  The first check after any change: the mod loads on RimWorld 1.7 after Harmony, its machine
  defs and textures exist, and the game logged no errors, and no warnings involving Animal Gacha
  Machine, on the way up (spec FR-028, SC-001).

  Log rule (as in the studio's other mods): every error fails. A warning fails when its message
  or stack trace involves Animal Gacha Machine (its namespace, including the test steps', its
  package ID, its folder or files, or any of its defs). Other warnings are listed in the report
  with a count, and ignored.

  These scenarios need no save: they run at the main menu. Every phase runs this file, so it
  only checks what exists from the foundation phase on. The defs that arrive later are checked in
  gacha-us1-draw.feature (silver draws, sparkle), gacha-us2-lucky.feature (golden token) and
  gacha-p09-record.feature (the AGM_NotGambling mood memory).

  @smoke @no-fixture
  Scenario: the mod loads after Harmony
    Then mod "daraynlb.animalgachamachine" is loaded
    And mod "daraynlb.animalgachamachine" loads after "brrainz.harmony"

  # The four base game stones besides granite; the granite one is AGM_GachaMachine itself.
  @smoke @no-fixture
  Scenario: the machine, its stone variants and its work giver exist as defs
    Then def "AGM_GachaMachine" exists
    And def "AGM_GachaMachine_BlocksSandstone" exists
    And def "AGM_GachaMachine_BlocksLimestone" exists
    And def "AGM_GachaMachine_BlocksSlate" exists
    And def "AGM_GachaMachine_BlocksMarble" exists
    And def "AGM_GachaMachineStones" exists
    And def "AGM_OperateGachaMachine" exists

  @smoke @no-fixture
  Scenario: the machine, token and sparkle have textures
    Then the texture "AnimalGachaMachine/GachaMachine" exists
    And the texture "AnimalGachaMachine/GoldenToken" exists
    And the texture "AnimalGachaMachine/Sparkle" exists

  @smoke @no-fixture
  Scenario: the game starts without errors, and without warnings involving Animal Gacha Machine
    Then no errors were logged while the game started
    And no warnings involving Animal Gacha Machine were logged while the game started
