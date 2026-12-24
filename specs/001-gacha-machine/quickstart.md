# Quickstart: checking the Animal Gacha Machine

## Needs

- RimWorld 1.7, the Harmony mod, Pickle, .NET 10 SDK.
- The master test save, which the steps build themselves when it's missing or out of date.

## Run

1. Build: `dotnet build` in `Source/`, and in `Pickle/Steps/` for the test steps. The build copies
   the mod to the game's `Mods` folder.
2. While building a phase: `run-tests.ps1 -Mod AnimalGachaMachine -Filter <feature file or line>`,
   plus `loads-cleanly`.
3. Before merging: `run-tests.ps1 -Mod AnimalGachaMachine`, every scenario.
4. Look check: `run-tests.ps1 -Mod AnimalGachaMachine -Filter @looks`.

Expected: exit code 0, and no errors or warnings in the log from our mod.

## Where each scenario is checked

| Spec scenario | How |
|---|---|
| 1.1 build menu and cost | Pickle: one variant per loaded stone, costs, no research. Manual M1: the two menus |
| 1.2 orders and prices | Pickle: recipe list and labels |
| 1.3, 1.6, 1.7, 1.10 paying, missing silver, interruption, repeat | Pickle: real bill and colonist |
| 1.4 wild, random age and gender | Pickle: one draw, then many draws |
| 1.5 sparkle and message | Pickle: message. `@looks` and manual M2: sparkle |
| 1.8 blocked cells | Pickle |
| 1.9 DLC and modded animals | Pickle: pool sources. Manual M3 with an animal mod |
| 2.1 to 2.3 lucky drops at 100% and 0% | Pickle |
| 2.4 default chances | Pickle: 10,000 rolls |
| 2.5 to 2.9 golden token | Pickle, including save and load |
| 3.1 options window | Manual M4 |
| 3.2 to 3.6 option changes | Pickle through the settings |
| 4.1 to 4.7 pool choices | Pickle through the settings. Manual M4: the window |
| 5.1, 5.2 warning pop-up | Pickle: first machine, second machine, after a load. `@looks`: the window |
| 5.3 to 5.5 mood and counter | Pickle: real colonist and bill; save and load. `@looks`: the panel |
| 5.6 to 5.9 arrival option | Pickle: each choice, then 10,000 rolls. `@looks`: stunned, enraged |
| 5.10 to 5.12 vanished prize | Pickle: the step removes the animal itself |
| 5.13, 5.14 Bills tab mods | Pickle: a stand-in patch on the game's tab. With the real mod: the `agm-bill-menu` setup, outside this repo |
| No market value (C3) | Pickle: listed, not listed, 0. With real creature mods: the `agm-playtest-bugs` setup, outside this repo |
| Edge: removed stone mod | Pickle: ask the converter for an unknown variant name. Manual M5 |
| Edge: price 0, both lucky drops, machine destroyed mid-draw, boundary value | Pickle |
| Edge: options naming an animal that isn't loaded, special cases left out, ranges kept in order | Pickle through the settings |
| Edge: machine walled in | Pickle: nobody starts, nothing spent |
| Edge: no DLC; animal mod added later; added to an existing save | `loads-cleanly` with the base game only, and manual M3 on an existing save |
| Success: 300+ animals in the window | Manual M4 with a large animal mod |

## Manual checks

- **M1** Click gacha machine in Architect → Misc, pick marble, then a metal other than steel. Both
  choices show in the cost, and the finished machine isn't tinted by the metal.
- **M2** Watch a normal draw and a lucky one. The lucky one is clearly bigger and has a sound.
- **M3** With an animal mod on, its animals are in the options under the mod's name and can come out.
- **M4** Open the options. Both tabs scroll and filter smoothly, and changes are there after a
  restart.
- **M5** Build a machine from a modded stone, save, turn that mod off and load. The machine is still
  there, now the granite kind, with its orders.

## Look states for `@looks`

The machine idle, a normal draw's sparkle, a lucky draw's effect, the golden token on the ground,
the orders tab with an empty tier, and the build menu entry. Added for the second playtest build: the
warning pop-up, the machine's panel with the pull counts, a stunned and an enraged animal with their
messages, the Tiers and chances tab with the third arrival choice picked, the Animals tab with a
creature left out for having no market value, and the mood in the colonist's Needs tab. Added for C15: the Animals tab with a creature
left out because its mod is off by default (`options-animals-mod-off-by-default`).
