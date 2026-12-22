using HarmonyLib;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>Everything that needs the loaded defs.</summary>
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            // No patches yet; later features have one place for them.
            new Harmony("daraynlb.animalgachamachine").PatchAll(typeof(Startup).Assembly);

            StoneVariants.SetLabels();
            StoneVariants.RemoveMetalTint();
            Designator_GachaMachineDropdown.Install();
            MissingStoneConverter.Register();

            AnimalGachaMachineMod.DefsLoaded = true;
            AnimalGachaMachineMod.ApplySettings();
        }
    }
}
