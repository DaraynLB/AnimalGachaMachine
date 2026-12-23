# Contract: Defs

Names here are saved in players' games. Don't rename them after the first release.

| Def | Type | Key content |
|---|---|---|
| `AGM_GachaMachine` | ThingDef, `Name="AGM_GachaMachine"` | `Building_GachaMachine`; 1×1, not rotatable, impassable, interaction cell (0,0,-1); `stuffCategories` Metallic, `costStuffCount` 500; `costList` BlocksGranite 500, WoodLog 500, Silver 500; no research; `designationCategory` Misc; `designatorDropdown` `AGM_GachaMachineStones`; `inspectorTabs` `ITab_GachaDraws`; the 8 recipes in `recipes` |
| `AGM_GachaMachine_<stone>` | ThingDef, generated | parent `AGM_GachaMachine`, own label, `costList Inherit="False"` with that stone (research R1) |
| `AGM_GachaMachineStones` | DesignatorDropdownGroupDef | groups the variants |
| `AGM_Draw_Bronze`, `_Silver`, `_Gold`, `_Platinum` | RecipeDef | one fixed ingredient: Silver, count = default price |
| `AGM_TokenDraw_Bronze`, `_Silver`, `_Gold`, `_Platinum` | RecipeDef | one fixed ingredient: 1 `AGM_GoldenToken` |
| `AGM_OperateGachaMachine` | WorkGiverDef | `WorkGiver_DoBill`, work type BasicWorker, `fixedBillGiverDefs` = every variant |
| `AGM_GoldenToken` | ThingDef | item, category `ItemsMisc`, stack 25, market value 2250, Sellable |
| `AGM_NotGambling` | ThoughtDef | `Thought_Memory`, `durationDays` 1, `stackLimit` 10, `stackedEffectMultiplier` 1, one stage with `baseMoodEffect` 1 (added 2026-12-23) |
| `AGM_Sparkle` | FleckDef | our texture, base game shader |

Every RecipeDef: `workerClass` `RecipeWorker_GachaDraw`, `ingredientValueGetterClass`
`IngredientValueGetter_PerItem`, `workAmount` 120, no `products`, no skill, `modExtensions`
`GachaDrawExtension` (`tier`, `usesToken`), `displayPriority` in tier order with silver first.
Ingredient counts and labels in XML are only defaults; settings replace them at startup.

## Patches/StoneVariants.xml

One operation: `<Operation Class="AnimalGachaMachine.PatchOperation_StoneVariants" />`.
It must return true when it finds no other stone (that isn't an error), and it never changes a def
that isn't ours.
