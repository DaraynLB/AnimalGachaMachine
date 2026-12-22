using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>Holds the options. Created before defs are loaded.</summary>
    public class AnimalGachaMachineMod : Mod
    {
        /// <summary>Set by <see cref="Startup"/> once every def is loaded.</summary>
        internal static bool DefsLoaded;

        // Each silver draw's ingredient, kept while a price of 0 takes it out of the recipe.
        private static readonly Dictionary<RecipeDef, IngredientCount> silverIngredients = new Dictionary<RecipeDef, IngredientCount>();

        public static GachaSettings Settings { get; private set; }

        public AnimalGachaMachineMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<GachaSettings>();
        }

        public override string SettingsCategory() => Content.Name;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            GachaSettingsWindow.Draw(inRect, Settings);
        }

        /// <summary>The game calls this when the options window closes.</summary>
        public override void WriteSettings()
        {
            GachaSettingsWindow.FinishEditing(Settings);
            base.WriteSettings();
            ApplySettings();
        }

        /// <summary>Puts the current options to work. Does nothing before defs are loaded.</summary>
        public static void ApplySettings()
        {
            if (!DefsLoaded)
            {
                return;
            }

            AnimalPool.Rebuild(Settings);
            SetOrders();
        }

        /// <summary>
        /// Writes each draw's translated label into its recipe, and each silver draw's price into
        /// its ingredient. A free draw has no ingredient at all: the game's search for a count of 0
        /// fails on a map without silver.
        /// </summary>
        private static void SetOrders()
        {
            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                GachaDrawExtension draw = recipe.GetModExtension<GachaDrawExtension>();
                if (draw == null)
                {
                    continue;
                }

                if (draw.usesToken)
                {
                    recipe.label = "AGM_Order_Token".Translate(draw.tier.Label());
                }
                else
                {
                    int price = Settings.PriceOf(draw.tier);
                    SetPrice(recipe, price);
                    recipe.label = "AGM_Order_Silver".Translate(draw.tier.Label(), price);
                }

                recipe.ClearCachedData();
            }
        }

        private static void SetPrice(RecipeDef recipe, int price)
        {
            if (!silverIngredients.TryGetValue(recipe, out IngredientCount silver))
            {
                silver = recipe.ingredients[0];
                silverIngredients[recipe] = silver;
            }

            recipe.ingredients.Clear();
            if (price > 0)
            {
                silver.SetBaseCount(price);
                recipe.ingredients.Add(silver);
            }
        }
    }
}
