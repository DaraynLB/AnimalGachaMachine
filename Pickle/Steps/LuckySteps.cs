using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Lucky drops and the golden token (task T029; see specs/001-gacha-machine/qa-report.md).
    /// All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class LuckySteps
    {
        private const float NearTokenCells = 3f;

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));
        private static readonly string[] LetterTitles = { "Lucky draw!", "Golden token!", "Jackpot!" };

        // ====================================================================================
        // Options
        // ====================================================================================

        [Given("the second animal chance is set to {int}%")]
        public Task SecondChance(PickleContext ctx, int percent)
        {
            return OnMain(() =>
            {
                SetAllSecondChances(percent / 100f);
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        /// <summary>Every tier's second animal chance. Main thread only.</summary>
        internal static void SetAllSecondChances(float chance)
        {
            foreach (GachaTier tier in Tiers)
            {
                AnimalGachaMachineMod.Settings.SetBogoChance(tier, chance);
            }
        }

        [Given("the golden token chance is set to {int}%")]
        public Task TokenChance(PickleContext ctx, int percent)
        {
            return OnMain(() =>
            {
                AnimalGachaMachineMod.Settings.TokenChance = percent / 100f;
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        // ====================================================================================
        // Tokens
        // ====================================================================================

        [Given("{int} golden tokens lie near the machine")]
        public Task TokensNear(PickleContext ctx, int count)
        {
            return OnMain(() => DrawSteps.SpawnNear(ctx, Token(ctx), count));
        }

        [Then("{int} golden tokens are on the map")]
        public Task TokensOnMap(PickleContext ctx, int count)
        {
            return OnMain(() => CheckTokens(ctx, count));
        }

        [Then("no golden token is on the map")]
        public Task NoToken(PickleContext ctx)
        {
            return OnMain(() => CheckTokens(ctx, 0));
        }

        [Then("a golden token lies near the machine")]
        public Task TokenByMachine(PickleContext ctx)
        {
            return OnMain(() =>
            {
                IntVec3 machine = DrawSteps.Machine(ctx).Position;
                List<Thing> tokens = RequireMap(ctx).listerThings.ThingsOfDef(Token(ctx));
                ctx.Assert(tokens.Any(t => (t.Position - machine).LengthHorizontal <= NearTokenCells),
                    "golden tokens lie at: " + string.Join(", ", tokens.Select(t => t.Position.ToString())));
            });
        }

        [Then("the golden token can be stored, stacked and sold, is worth {int} silver and no trader stocks it")]
        public Task TokenItem(PickleContext ctx, int value)
        {
            return OnMain(() =>
            {
                ThingDef token = Token(ctx);
                ThingCategoryDef misc = DefDatabase<ThingCategoryDef>.GetNamed("ItemsMisc");
                ctx.Assert(token.category == ThingCategory.Item && token.EverHaulable && token.EverStorable(false),
                    "the golden token can't be hauled and stored");
                ctx.Assert(token.thingCategories != null && token.thingCategories.Contains(misc), "the golden token is not in ItemsMisc");
                ctx.Assert(token.stackLimit == 25, $"its stack limit is {token.stackLimit}");
                ctx.Assert(Math.Abs(token.BaseMarketValue - value) < 0.01f, $"it is worth {token.BaseMarketValue}");
                ctx.Assert(token.tradeability == Tradeability.Sellable && !token.tradeability.TraderCanSell(),
                    $"its tradeability is {token.tradeability}");
                ctx.Assert(DefDatabase<TraderKindDef>.AllDefsListForReading.Any(t => t.WillTrade(token)), "no trader buys it");
            });
        }

        // ====================================================================================
        // Token orders
        // ====================================================================================

        [When("I order a golden token {string} draw at the machine")]
        public Task OrderToken(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                RecipeDef recipe = DefDatabase<RecipeDef>.GetNamedSilentFail("AGM_TokenDraw_" + Tier(ctx, tier));
                ctx.Require(recipe != null, $"there is no golden token draw for {tier}");
                GachaOrders.Add(DrawSteps.Machine(ctx), recipe);
            });
        }

        [Then("the machine lists exactly the four silver draws and then the four golden token draws")]
        public Task AllOrders(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<GachaOrder> orders = GachaOrders.For(DrawSteps.Machine(ctx));
                List<string> expected = Tiers.Select(t => "AGM_Draw_" + t).Concat(Tiers.Select(t => "AGM_TokenDraw_" + t)).ToList();
                List<string> listed = orders.Select(o => o.recipe.defName).ToList();
                ctx.Assert(listed.SequenceEqual(expected), "the machine lists " + string.Join(", ", listed));
                ctx.Assert(orders.All(o => o.disabledReason == null), "a draw can't be ordered");
                for (int i = 0; i < Tiers.Length; i++)
                {
                    string label = $"{Tiers[i]} tier draw (golden token)";
                    string actual = orders[Tiers.Length + i].label;
                    ctx.Assert(string.Equals(actual, label, StringComparison.Ordinal), $"the order reads \"{actual}\", not \"{label}\"");
                }
            });
        }

        [Then("each golden token order asks for exactly 1 golden token and no silver")]
        public Task TokenIngredients(PickleContext ctx)
        {
            return OnMain(() =>
            {
                ThingDef token = Token(ctx);
                List<RecipeDef> recipes = GachaOrders.For(DrawSteps.Machine(ctx))
                    .Select(o => o.recipe)
                    .Where(r => r.GetModExtension<GachaDrawExtension>().usesToken)
                    .ToList();
                ctx.Require(recipes.Count == Tiers.Length, $"the machine lists {recipes.Count} golden token orders");
                foreach (RecipeDef recipe in recipes)
                {
                    var bill = new Bill_GachaDraw(recipe);
                    List<IngredientCount> ingredients = recipe.ingredients;
                    ctx.Assert(ingredients.Count == 1 && ingredients[0].IsFixedIngredient && ingredients[0].FixedIngredient == token,
                        $"{recipe.defName} doesn't ask for the golden token alone");
                    int count = ingredients[0].CountRequiredOfFor(token, recipe, bill);
                    ctx.Assert(count == 1, $"{recipe.defName} asks for {count} golden tokens");
                    ctx.Assert(!bill.ingredientFilter.Allows(ThingDefOf.Silver), $"{recipe.defName} accepts silver");
                }
            });
        }

        // ====================================================================================
        // Letters
        // ====================================================================================

        [Then("a lucky letter titled {string} names every new animal and the {string} tier and points at one of them")]
        public Task LuckyLetter(PickleContext ctx, string title, string tier)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                TestState state = TestState.For(ctx);
                state.Observe(RequireMap(ctx));
                List<Pawn> animals = state.arrivals.Values.Select(a => a.pawn).ToList();
                ctx.Require(animals.Count > 0, "no new animal has come out of the machine");

                List<Letter> letters = GachaLetters().Where(l => l.Label.ToString() == title).ToList();
                ctx.Assert(letters.Count == 1, $"{letters.Count} letters titled \"{title}\"; gacha letters: "
                    + string.Join(", ", GachaLetters().Select(l => l.Label.ToString())));
                var letter = letters[0] as ChoiceLetter;
                ctx.Assert(letter != null, "the letter has no text");
                ctx.Assert(letter.def == LetterDefOf.PositiveEvent, $"the letter is a {letter.def.defName}, not a positive one");

                string body = letter.Text.ToString();
                List<string> expected = Bodies(ctx, title, animals.Select(a => a.kindDef.label).ToList(), t);
                ctx.Assert(expected.Any(e => string.Equals(e, body, StringComparison.OrdinalIgnoreCase)),
                    $"the letter reads \"{body}\", not \"{expected[0]}\"");
                ctx.Assert(letter.lookTargets?.targets != null && letter.lookTargets.targets.Any(g => animals.Any(a => g.Thing == a)),
                    "the letter doesn't point at a new animal");
            });
        }

        [Then("exactly {int} gacha letters were sent")]
        public Task LetterCount(PickleContext ctx, int count)
        {
            return OnMain(() =>
            {
                List<Letter> sent = GachaLetters();
                ctx.Assert(sent.Count == count, $"{sent.Count} gacha letters: " + string.Join(", ", sent.Select(l => l.Label.ToString())));
            });
        }

        // ====================================================================================
        // Many draws and rolls
        // ====================================================================================

        /// <summary>One draw per frame: the game drops a message repeated within one frame.</summary>
        [Then("{int} free draws from the {string} tier give one animal each, no token, no letter and only the normal message", TimeoutSeconds = 300)]
        public async Task FreeDrawsPlain(PickleContext ctx, int count, string tier)
        {
            for (int done = 0; done < count; done++)
            {
                await OnMain(() =>
                {
                    GachaTier t = Tier(ctx, tier);
                    Building_GachaMachine machine = DrawSteps.Machine(ctx);
                    var before = new HashSet<IArchivable>(Find.Archive.ArchivablesListForReading);
                    ctx.Require(GachaDraw.TryDraw(machine, t, false, out DrawResult result), $"a free {tier} draw failed");
                    try
                    {
                        ctx.Assert(result.animals.Count == 1 && result.token == null,
                            $"a draw gave {result.animals.Count} animals and {(result.token == null ? "no" : "a")} token");
                        CheckTokens(ctx, 0);

                        List<IArchivable> added = Find.Archive.ArchivablesListForReading.Where(a => !before.Contains(a)).ToList();
                        string expected = $"{result.animals[0].kindDef.label} came out of the gacha machine ({t} tier).";
                        ctx.Assert(added.Count == 1 && added[0] is Message message && string.Equals(message.text, expected, StringComparison.OrdinalIgnoreCase),
                            $"draw {done + 1} should have added only \"{expected}\"; it added: "
                            + string.Join(" | ", added.Select(a => a.ArchivedLabel)));
                    }
                    finally
                    {
                        foreach (Pawn animal in result.animals)
                        {
                            animal.Destroy(DestroyMode.Vanish);
                        }
                    }
                });
                await ctx.WaitFrames(1);
            }
        }

        [Then("over {int} lucky rolls in the {string} tier a second animal comes up {int} to {int} times and a golden token {int} to {int} times")]
        public Task LuckyRolls(PickleContext ctx, int rolls, string tier, int secondMin, int secondMax, int tokenMin, int tokenMax)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                int seconds = 0, tokens = 0;
                for (int i = 0; i < rolls; i++)
                {
                    (bool second, bool token) = GachaDraw.RollLucky(AnimalGachaMachineMod.Settings, t);
                    if (second)
                    {
                        seconds++;
                    }

                    if (token)
                    {
                        tokens++;
                    }
                }

                string counts = $"{seconds} second animals and {tokens} golden tokens in {rolls} rolls";
                ctx.Attach("lucky-rolls-" + t, counts);
                ctx.Assert(seconds >= secondMin && seconds <= secondMax && tokens >= tokenMin && tokens <= tokenMax, counts);
            });
        }

        // ====================================================================================
        // Helpers
        // ====================================================================================

        /// <summary>The letter texts of contracts/ui-and-text.md, for either order of two animals.</summary>
        private static List<string> Bodies(PickleContext ctx, string title, List<string> animals, GachaTier tier)
        {
            const string UseIt = "Use it at the machine for a free draw from any tier.";
            if (title == "Golden token!")
            {
                ctx.Require(animals.Count == 1, $"a golden token letter is for one animal, not {animals.Count}");
                return new List<string> { $"The gacha machine gave you {animals[0]} ({tier} tier) and a golden token. {UseIt}" };
            }

            ctx.Require(animals.Count == 2, $"\"{title}\" is for two animals, not {animals.Count}");
            var pairs = new[] { (animals[0], animals[1]), (animals[1], animals[0]) };
            if (title == "Lucky draw!")
            {
                return pairs.Select(p => $"Buy one, get one free! The gacha machine gave you {p.Item1} and {p.Item2} ({tier} tier).").ToList();
            }

            ctx.Require(title == "Jackpot!", $"there is no gacha letter titled \"{title}\"");
            return pairs.Select(p => $"The gacha machine gave you {p.Item1} and {p.Item2} ({tier} tier), and a golden token. {UseIt}").ToList();
        }

        private static List<Letter> GachaLetters()
        {
            return Find.Archive.ArchivablesListForReading.OfType<Letter>()
                .Where(l => LetterTitles.Contains(l.Label.ToString()))
                .ToList();
        }

        private static ThingDef Token(PickleContext ctx) => RequireThingDef(ctx, "AGM_GoldenToken");

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }

        /// <summary>Stacks on the ground plus anything pawns carry or hold.</summary>
        private static void CheckTokens(PickleContext ctx, int expected)
        {
            Map map = RequireMap(ctx);
            ThingDef def = Token(ctx);
            int total = map.listerThings.ThingsOfDef(def).Sum(t => t.stackCount);
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                Thing carried = pawn.carryTracker?.CarriedThing;
                if (carried?.def == def)
                {
                    total += carried.stackCount;
                }

                total += pawn.inventory?.innerContainer.Where(t => t.def == def).Sum(t => t.stackCount) ?? 0;
            }

            ctx.Assert(total == expected, $"{total} golden tokens are on the map, expected {expected}");
        }
    }
}
