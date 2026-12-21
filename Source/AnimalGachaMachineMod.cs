using Verse;

namespace AnimalGachaMachine
{
    /// <summary>Holds the options. Created before defs are loaded.</summary>
    public class AnimalGachaMachineMod : Mod
    {
        /// <summary>Set by <see cref="Startup"/> once every def is loaded.</summary>
        internal static bool DefsLoaded;

        public static GachaSettings Settings { get; private set; }

        public AnimalGachaMachineMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<GachaSettings>();
        }

        /// <summary>Puts the current options to work. Does nothing before defs are loaded.</summary>
        public static void ApplySettings()
        {
            if (!DefsLoaded)
            {
                return;
            }

            AnimalPool.Rebuild(Settings);
            SetPrices();
        }

        /// <summary>Writes each silver draw's price into its recipe's ingredient and label.</summary>
        private static void SetPrices()
        {
            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                GachaDrawExtension draw = recipe.GetModExtension<GachaDrawExtension>();
                if (draw == null || draw.usesToken)
                {
                    continue;
                }

                int price = Settings.PriceOf(draw.tier);
                recipe.ingredients[0].SetBaseCount(price);
                recipe.label = "AGM_Order_Silver".Translate(draw.tier.Label(), price);
                recipe.ClearCachedData();
            }
        }
    }
}
