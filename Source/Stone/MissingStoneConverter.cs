using System;
using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// A machine built from the stone of a mod that has since been removed has no def any more. The
    /// game asks its converters about every def name in a save, so this one hands it the granite
    /// kind, and the machine stays where it was with its orders.
    /// </summary>
    public class MissingStoneConverter : BackCompatibilityConverter
    {
        private const string MachineDefName = "AGM_GachaMachine";

        // The building, and what the game makes from it: blueprint, frame and reinstall blueprint.
        // The longer blueprint prefix comes first.
        private static readonly string[] Prefixes = { "Blueprint_Install_", "Blueprint_", "Frame_", "" };

        public override bool AppliesToVersion(int majorVer, int minorVer) => true;

        /// <summary>The granite name for a variant that isn't loaded, or null for anything else.</summary>
        public override string BackCompatibleDefName(Type defType, string defName, bool forDefInjections = false, XmlNode node = null)
        {
            if (defName == null || (defType != typeof(ThingDef) && defType != typeof(BuildableDef)))
            {
                return null;
            }

            foreach (string prefix in Prefixes)
            {
                if (defName.StartsWith(prefix + MachineDefName + "_", StringComparison.Ordinal))
                {
                    // A stone that is still loaded keeps its own machine.
                    return DefDatabase<ThingDef>.GetNamedSilentFail(defName) == null ? prefix + MachineDefName : null;
                }
            }

            return null;
        }

        public override Type GetBackCompatibleType(Type baseType, string providedClassName, XmlNode node) => null;

        public override void PostExposeData(object obj)
        {
        }

        /// <summary>
        /// Adds the converter to the game's list, which is private. One warning if the game no
        /// longer has it; such a machine is then lost, as without the converter.
        /// </summary>
        internal static void Register()
        {
            var chain = AccessTools.Field(typeof(BackCompatibility), "conversionChain")?.GetValue(null) as List<BackCompatibilityConverter>;
            if (chain == null)
            {
                Log.Warning("[Animal Gacha Machine] A machine made of a removed mod's stone can't be kept: the game's save conversion list has changed.");
                return;
            }

            chain.Add(new MissingStoneConverter());
        }
    }
}
