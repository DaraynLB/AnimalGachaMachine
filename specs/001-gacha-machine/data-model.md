# Data Model: Animal Gacha Machine v1

Decisions behind these shapes are in [research.md](./research.md) (R numbers).

## GachaTier (enum)

`Bronze = 0, Silver = 1, Gold = 2, Platinum = 3`. Saved by name.

## GachaDefaults (constants class)

The only place for default numbers (constitution III).

| Value | Default |
|---|---|
| Price per draw, Bronze / Silver / Gold / Platinum | 75 / 200 / 450 / 1500 |
| Range starts, Silver / Gold / Platinum | 150 / 300 / 1000 |
| Buy-one-get-one chance | 0.10 |
| Golden token chance | 0.01 |
| Price limits | 0 to 100,000 |
| Landing search radius | 30 cells |
| Retry delay after a blocked or failed draw | 600 ticks |

The customer confirmed the Platinum numbers on 2026-12-21 (question 15).

## GachaSettings (ModSettings)

| Field | Type | Rules |
|---|---|---|
| `prices` | int[4] | clamped to the price limits |
| `silverStart`, `goldStart`, `platinumStart` | int | 1 ≤ silver < gold < platinum; a change that breaks the order pushes the later ones up |
| `bogoChance`, `tokenChance` | float | 0 to 1 |
| `tierMoves` | Dictionary<string, GachaTier> | race defName → tier; only animals moved by hand |
| `includeOverrides` | Dictionary<string, bool> | race defName → included; only animals that differ from their default |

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
| `specialReasonKey` | Keyed text for a special case (R8), or null. Boss: the kind's `isBoss`, a true `boss` / `isBoss` / `worldBoss` setting in a mod extension of the race or kind, or one of R8's named bosses (C1) |
| `included` | `includeOverrides` if present, otherwise true unless it's a special case |

Sorting: `value >= platinumStart` → Platinum, else `>= goldStart` → Gold, else `>= silverStart` →
Silver, else Bronze. A value on a boundary goes up.

`AnimalPool` keeps all entries, and for each tier the list of included ones.

## Building_GachaMachine (Building_WorkTable)

No state of its own; the inherited bill stack is saved. One def per stone type:
`AGM_GachaMachine` (granite) and `AGM_GachaMachine_<stone defName>`.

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
                                          → lucky: big effect, sound, letter
                                            normal: sparkle, message
```

`DrawResult` (returned to callers and tests): `success`, `tier`, `usedToken`, `animals` (1 or 2),
`token` (or null).

## AGM_GoldenToken (item)

Plain item def, no code. Saved and stacked by the game.
