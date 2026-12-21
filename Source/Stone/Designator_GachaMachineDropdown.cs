using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// The build menu's one gacha machine entry: pick the stone, then the metal. The game's own
    /// drop-down selects its entry without opening the material menu, so this one hands the click on
    /// to the chosen variant.
    /// </summary>
    public class Designator_GachaMachineDropdown : Designator_Dropdown
    {
        // The game adds "..." while no entry has been chosen yet.
        public override string Label => base.Label.EndsWith("...") ? "AGM_BuildMenuEntry".Translate() + "..." : base.Label;

        public override void ProcessInput(Event ev)
        {
            Map map = Find.CurrentMap;
            var options = new List<FloatMenuOption>();

            // Stones lying on the map come first.
            foreach (Designator_Build des in Elements.OfType<Designator_Build>()
                .Where(d => d.Visible)
                .OrderByDescending(d => OnMap(map, StoneVariants.StoneFor(d.PlacingDef))))
            {
                Designator_Build chosen = des;
                ThingDef stone = StoneVariants.StoneFor(chosen.PlacingDef);
                options.Add(new FloatMenuOption(stone.LabelCap, delegate
                {
                    SetActiveDesignator(chosen);
                    chosen.ProcessInput(ev);
                }, stone));
            }

            if (options.Count > 0)
            {
                Find.WindowStack.Add(new FloatMenu(options));
            }
        }

        /// <summary>Puts this class in the place of the game's drop-down for the machine.</summary>
        internal static void Install()
        {
            List<Designator> designators = GachaDefOf.AGM_GachaMachine.designationCategory?.AllResolvedDesignators;
            int index = designators?.FindIndex(IsMachineDropdown) ?? -1;
            if (index < 0)
            {
                Log.Warning("[Animal Gacha Machine] The build menu drop-down wasn't found, so the metal can't be picked when placing the machine.");
                return;
            }

            var vanilla = (Designator_Dropdown)designators[index];
            var mine = new Designator_GachaMachineDropdown { Order = vanilla.Order };
            foreach (Designator element in vanilla.Elements)
            {
                mine.Add(element);
            }

            designators[index] = mine;
        }

        private static bool IsMachineDropdown(Designator designator)
        {
            return designator is Designator_Dropdown dropdown
                && dropdown.Elements.Any(e => e is Designator_Build build && build.PlacingDef.designatorDropdown == GachaDefOf.AGM_GachaMachineStones);
        }

        private static bool OnMap(Map map, ThingDef stone) => map != null && map.listerThings.ThingsOfDef(stone).Count > 0;
    }
}
