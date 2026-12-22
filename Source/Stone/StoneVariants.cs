using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>A machine def and the stone block it is built from.</summary>
    public class StoneVariant
    {
        public ThingDef machine;
        public ThingDef stone;
    }

    /// <summary>The granite machine and the variants made by <see cref="PatchOperation_StoneVariants"/>.</summary>
    public static class StoneVariants
    {
        private static List<StoneVariant> all;

        /// <summary>Every machine def with its stone block. Read it only once defs are loaded.</summary>
        public static IReadOnlyList<StoneVariant> All => all ??= Find();

        /// <summary>The stone a machine def is built from, or null if it isn't a machine def.</summary>
        public static ThingDef StoneFor(BuildableDef machine)
        {
            foreach (StoneVariant variant in All)
            {
                if (variant.machine == machine)
                {
                    return variant.stone;
                }
            }

            return null;
        }

        /// <summary>Replaces the XML labels with translated ones.</summary>
        internal static void SetLabels()
        {
            foreach (StoneVariant variant in All)
            {
                ThingDef machine = variant.machine;
                // Patched-in defs have no mod of their own.
                machine.modContentPack = GachaDefOf.AGM_GachaMachine.modContentPack;
                machine.label = "AGM_VariantLabel".Translate(variant.stone.label);
                machine.ClearCachedData();

                if (machine.blueprintDef != null)
                {
                    machine.blueprintDef.modContentPack = machine.modContentPack;
                    machine.blueprintDef.label = machine.label + "BlueprintLabelExtra".Translate();
                    machine.blueprintDef.ClearCachedData();
                }

                if (machine.frameDef != null)
                {
                    machine.frameDef.modContentPack = machine.modContentPack;
                    machine.frameDef.label = machine.label + "FrameLabelExtra".Translate();
                    machine.frameDef.ClearCachedData();
                }
            }
        }

        /// <summary>All machines look alike: white for every metal, on the building, its frame and its icon.</summary>
        internal static void RemoveMetalTint()
        {
            var stuffField = AccessTools.Field(typeof(ColorForStuff), "stuff");
            var colorField = AccessTools.Field(typeof(ColorForStuff), "color");
            if (stuffField == null || colorField == null)
            {
                Log.Warning("[Animal Gacha Machine] Could not remove the metal tint: the game's colour fields have changed.");
                return;
            }

            var colors = new List<ColorForStuff>();
            foreach (ThingDef metal in GenStuff.AllowedStuffsFor(GachaDefOf.AGM_GachaMachine))
            {
                var color = new ColorForStuff();
                stuffField.SetValue(color, metal);
                colorField.SetValue(color, Color.white);
                colors.Add(color);
            }

            foreach (StoneVariant variant in All)
            {
                variant.machine.colorPerStuff = colors;
                variant.machine.uiIconColor = Color.white;

                // The frame takes its colour from its own def, not the building's.
                if (variant.machine.frameDef != null)
                {
                    variant.machine.frameDef.colorPerStuff = colors;
                }
            }
        }

        private static List<StoneVariant> Find()
        {
            var found = new List<StoneVariant>();
            string prefix = GachaDefOf.AGM_GachaMachine.defName + "_";
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.thingClass != typeof(Building_GachaMachine))
                {
                    continue;
                }

                string stoneName = def.defName.StartsWith(prefix) ? def.defName.Substring(prefix.Length) : "BlocksGranite";
                ThingDef stone = DefDatabase<ThingDef>.GetNamedSilentFail(stoneName);
                if (stone != null)
                {
                    found.Add(new StoneVariant { machine = def, stone = stone });
                }
            }

            return found;
        }
    }
}
