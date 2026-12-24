# Data Model: Animal Gacha Machine v1

Decisions behind these shapes are in [research.md](./research.md) (R numbers).

## GachaTier (enum)

`Bronze = 0, Silver = 1, Gold = 2, Platinum = 3`. Saved by name.

## GachaDefaults (constants class)

The only place for default numbers (constitution III).

| Value | Default |
|---|---|
| Price per draw, Bronze / Silver / Gold / Platinum | 100 / 1000 / 2500 / 4500 |
| Range starts, Silver / Gold / Platinum | 150 / 300 / 1000 |
| Buy-one-get-one chance, Bronze / Silver / Gold / Platinum | 0.10 / 0.07 / 0.05 / 0.03 |
| Golden token chance | 0.01 |
| Arrival mode | Neutral |
| Enraged chance in "chance" mode, and the same again for stunned, Bronze / Silver / Gold / Platinum | 0.05 / 0.10 / 0.15 / 0.20 |
| Stun on arrival | 466 ticks (7.77 seconds) |
| Watch for a vanished animal | 60 ticks |
| Most replacements for one animal | 3 |
| Price limits | 0 to 100,000 |
| Landing search radius | 30 cells |
| Retry delay after a blocked or failed draw, or a returned payment | 600 ticks |

The customer confirmed the ranges on 2026-12-21 (question 15) and set the prices and the second
animal chances on 2026-12-23 (C10, C11).

## ArrivalMode and Arrival (enums)

`ArrivalMode` (the option): `Neutral = 0, Stunned = 1, Chance = 2, Enraged = 3`. Saved by name.
`Arrival` (what one animal got): `Neutral, Stunned, Enraged`.

## GachaSettings (ModSettings)

| Field | Type | Rules |
|---|---|---|
| `prices` | int[4] | clamped to the price limits |
| `silverStart`, `goldStart`, `platinumStart` | int | 1 ≤ silver < gold < platinum; a change that breaks the order pushes the later ones up |
| `bogoChances` | float[4] | each 0 to 1; read with `BogoChanceOf(tier)`, set with `SetBogoChance(tier, chance)` |
| `tokenChance` | float | 0 to 1 |
| `arrivalMode` | ArrivalMode | an unknown value after loading becomes Neutral |
| `tierMoves` | Dictionary<string, GachaTier> | race defName → tier; only animals moved by hand |
| `includeOverrides` | Dictionary<string, bool> | race defName → included; only animals that differ from their default |
| `enragedPercent<Tier>`, `stunnedPercent<Tier>` | int (eight keys) | 0 to 100, at most 100 together per tier; defaults `GachaDefaults.ArrivalChances` |

- Moving an animal back to its sorted tier with "auto" removes its entry. An animal moved by hand
  keeps its entry even if the ranges change so that both agree (FR-019).
- Unknown defNames stay in both dictionaries and are ignored (FR-029).
- Reset restores every field and empties both dictionaries (FR-026).
- A null dictionary after loading becomes an empty one.

## PoolEntry and AnimalPool (static, rebuilt; not saved)

| PoolEntry field | Meaning |
|---|---|
| `race`, `kind` | ThingDef and the PawnKindDef to generate (R7) |
| `sourceId`, `sourceLabel` | package id and name; base game first, then DLCs, then mods by name |
| `marketValue` | `race.BaseMarketValue` |
| `autoTier`, `tier`, `movedByHand` | sorted tier, tier in use, whether `tierMoves` decides it |
| `specialReasonKey` | Keyed text for a special case (R8), or null. Boss: the kind's `isBoss`, a true `boss` / `isBoss` / `worldBoss` setting in a mod extension of the race or kind, or one of R8's named bosses (C1). Attacks on sight: R8's comp settings or one of R16's named attackers. Listed mod: the race's package id is one of the off-by-default mods (FR-041). No market value: none listed on the race, or 0 or less (C3) |
| `included` | `includeOverrides` if present, otherwise true unless it's a special case |

Sorting: `value >= platinumStart` → Platinum, else `>= goldStart` → Gold, else `>= silverStart` →
Silver, else Bronze. A value on a boundary goes up.

`AnimalPool` keeps all entries, and for each tier the list of included ones.

## Building_GachaMachine (Building_WorkTable)

No state of its own; the inherited bill stack is saved. One def per stone type:
`AGM_GachaMachine` (granite) and `AGM_GachaMachine_<stone defName>`. It opens the first-machine
warning when it is built (R19), and its inspect text adds the two pull counts.

## GachaRecord (GameComponent)

| Field | Saved | Rules |
|---|---|---|
| `totalPulls` | yes | +1 for every successful draw: silver, token or free |
| `pullsSinceToken` | yes | +1 for every successful draw, then 0 if that draw dropped a token |
| `warningShown` | yes | true once the pop-up has opened |
| watched animals | no | one entry per drawn animal for 60 ticks: pawn, its last cell and map, machine, tier, the payment it stands for (null for a free second animal), the kinds that vanished so far |

## Bill_GachaDraw (Bill_Production)

No extra saved fields. Tier and payment come from the recipe's `GachaDrawExtension`
(`tier`, `usesToken`).

| State | When | Effect |
|---|---|---|
| Ready | tier has an animal, bill wants more | normal bill |
| Waiting for payment | not enough silver, or no token | vanilla missing-ingredient behaviour |
| Tier empty | no included animal in the tier | `ShouldDoNow` false, reason under the bill, nothing spent |
| Suspended / done | as vanilla | as vanilla |

## One draw

```text
order ready → payment carried to the machine → lever pulled (work)
   → CanFinishNow?  no  → job ends, payment stays on the floor, retry after 600 ticks
                    yes → pick animal and cell → generate → spawn
                            fails 3 times → payment returned, count kept, retry after 600 ticks
                            spawned       → payment destroyed
                                          → roll second animal, roll token
                                          → arrival for each animal (R20)
                                          → lucky: big effect, sound, letter
                                            normal: sparkle, message
                                          → counts, mood for the colonist, watch the animals
within 60 ticks: an animal is gone without dying
   → replacement from the same tier, message naming both; watched in turn, at most 3
   → no replacement possible: the paid animal's payment is returned, message
```

`DrawResult` (returned to callers and tests): `success`, `tier`, `usedToken`, `animals` (1 or 2),
`arrivals` (one per animal, same order), `token` (or null).

## AGM_GoldenToken (item)

Plain item def, no code. Saved and stacked by the game.
