using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Choosing which animals are in the pool, and empty tiers (task T040; see
    /// specs/001-gacha-machine/qa-report.md). All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class PoolSteps
    {
        private const string UnloadedAnimal = "AGM_Test_NoSuchAnimal";
        private const string QuestOnlyAnimal = "AlphaThrumbo";
        private const string BossReason = "left out: a boss creature";
        private const string AttackReason = "left out: attacks colonists on sight";
        private const string NoValueReason = "left out: no market value";

        private static readonly string[] NamedAttackers =
        {
            "AvP_Parasite_Spawn", "AvP_Parasite_Lord", "AvP_Parasite_Prime"
        };

        // The steps' own copy of R8's named bosses and boss setting names, so a slip in the
        // mod's lists shows.
        private static readonly string[] NamedBosses =
        {
            "IsekaiGrandBeast_Midhir", "IsekaiGrandBeast_WhaleOfTheMist", "IsekaiGrandBeast_Corcera",
            "IsekaiArchangel_Common", "IsekaiValkyrie_Common", "IsekaiGoblin_King", "IsekaiKobold_Queen"
        };

        private static readonly string[] BossSettings = { "boss", "isBoss", "worldBoss" };

        // The steps' own copy of FR-041's list, for the same reason.
        private static readonly string[] OffByDefaultMods =
        {
            "poupun.isekaicreaturesaddon", "hito.isekaimonsteraddon", "rh2.faction.void", "sinet.alienxenomorphs"
        };

        private const string ModOffReason = "left out: its mod is off by default";

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));

        private static GachaSettings Settings => AnimalGachaMachineMod.Settings;

        // ====================================================================================
        // Choosing
        // ====================================================================================

        [Given("I exclude all animals from the source {string}")]
        public Task ExcludeSource(PickleContext ctx, string source)
        {
            return Change(() =>
            {
                Source(ctx, source);
                Settings.SetSourceIncluded(source, false);
            });
        }

        [When("I include all animals from the source {string}")]
        public Task IncludeSource(PickleContext ctx, string source)
        {
            return Change(() =>
            {
                Source(ctx, source);
                Settings.SetSourceIncluded(source, true);
            });
        }

        [When("I include {string} in the pool")]
        public Task Include(PickleContext ctx, string animal)
        {
            return Change(() => Settings.SetIncluded(Entry(ctx, animal), true));
        }

        [Given("every animal in the {string} tier is excluded")]
        public Task ExcludeTier(PickleContext ctx, string tier)
        {
            return Change(() =>
            {
                GachaTier t = Tier(ctx, tier);
                foreach (PoolEntry entry in AnimalPool.Included(t).ToList())
                {
                    Settings.SetIncluded(entry, false);
                }
            });
        }

        [Given("the options exclude and move to {string} an animal that isn't loaded")]
        public Task UnloadedChoices(PickleContext ctx, string tier)
        {
            return Change(() =>
            {
                ctx.Require(DefDatabase<ThingDef>.GetNamedSilentFail(UnloadedAnimal) == null, $"{UnloadedAnimal} is loaded");
                Settings.IncludeOverrides[UnloadedAnimal] = false;
                Settings.TierMoves[UnloadedAnimal] = Tier(ctx, tier);
            });
        }

        [Then("the options still name that unloaded animal")]
        public Task UnloadedKept(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(
                Settings.IncludeOverrides.ContainsKey(UnloadedAnimal) && Settings.TierMoves.ContainsKey(UnloadedAnimal),
                $"excluded: {Settings.IncludeOverrides.ContainsKey(UnloadedAnimal)}, moved: {Settings.TierMoves.ContainsKey(UnloadedAnimal)}"));
        }

        // ====================================================================================
        // What is in the pool
        // ====================================================================================

        [Then("{string} is not included")]
        public Task IsNotIncluded(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                PoolEntry entry = Entry(ctx, animal);
                ctx.Assert(!entry.included && !AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is included");
            });
        }

        [Then("no animal from the source {string} is included")]
        public Task SourceExcluded(PickleContext ctx, string source)
        {
            return OnMain(() => CheckNames(ctx, Source(ctx, source).Where(e => e.included), "still included"));
        }

        [Then("every animal from the source {string} is included")]
        public Task SourceIncluded(PickleContext ctx, string source)
        {
            return OnMain(() => CheckNames(ctx, Source(ctx, source).Where(e => !e.included), "left out"));
        }

        [Then("no tier's draws can pick an animal from the source {string}")]
        public Task SourceNotPickable(PickleContext ctx, string source)
        {
            return OnMain(() =>
            {
                Source(ctx, source);
                CheckNames(ctx, Tiers.SelectMany(AnimalPool.Included).Where(e => e.sourceId == source), "can still be picked");
            });
        }

        [Then("{int} picks from the {string} tier give no other animal from the source {string} than {string}")]
        public Task PicksFromSource(PickleContext ctx, int picks, string tier, string source, string animal)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                ThingDef race = RequireThingDef(ctx, animal);
                Source(ctx, source);
                for (int i = 0; i < picks; i++)
                {
                    ctx.Require(AnimalPool.TryPick(t, out PoolEntry entry), $"the {tier} tier is empty");
                    ctx.Assert(entry.sourceId != source || entry.race == race, $"pick {i + 1} gave {entry.race.defName}");
                }
            });
        }

        [Then("every animal that is not a special case is included")]
        public Task OrdinaryIncluded(PickleContext ctx)
        {
            return OnMain(() =>
            {
                ctx.Require(AnimalPool.All.Count > 0, "the pool is empty");
                CheckNames(ctx, AnimalPool.All.Where(e => !IsSpecialCase(e) && !e.included), "left out");
            });
        }

        [Then("every special case animal loaded is left out, with its reason shown")]
        public Task SpecialCasesLeftOut(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<PoolEntry> special = AnimalPool.All.Where(IsSpecialCase).ToList();
                ctx.Attach("special-cases", special.Count == 0
                    ? "no special case animal is loaded"
                    : string.Join("\n", special.Select(e => $"{e.race.defName}: {Reason(e)}")));
                CheckNames(ctx, special.Where(e => e.included || AnimalPool.Included(e.tier).Contains(e)), "not left out");
                CheckNames(ctx, special.Where(e => e.specialReasonKey == null || !e.specialReasonKey.CanTranslate()), "without a reason");
                CheckNames(ctx, special.Where(e => !e.race.race.Dryad && IsBoss(e) && e.specialReasonKey != "AGM_Special_Boss"),
                    "a boss with another reason");
                List<PoolEntry> rest = special.Where(e => !e.race.race.Dryad && !IsBoss(e) && e.race.defName != QuestOnlyAnimal).ToList();
                CheckNames(ctx, rest.Where(e => AttacksOnSight(e) && !HasAttackReason(e)),
                    "an attacker without the attack-on-sight reason");
                CheckNames(ctx, rest.Where(e => !AttacksOnSight(e) && FromOffByDefaultMod(e) && Reason(e) != ModOffReason),
                    "a creature of a listed mod without that reason");
                CheckNames(ctx, rest.Where(e => !AttacksOnSight(e) && !FromOffByDefaultMod(e) && Reason(e) != NoValueReason),
                    "a creature with no market value without that reason");
            });
        }

        // ====================================================================================
        // Attack on sight (question 16)
        // ====================================================================================

        [Then("a fake creature comp with always hostile {word} and attack range {int} on the race of {string} leaves it out for attacking on sight, and ticking it on includes it")]
        public Task FakeAttacker(PickleContext ctx, string hostile, int range, string animal)
        {
            return OnMain(() =>
            {
                ctx.Require(hostile == "true" || hostile == "false", $"expected \"true\" or \"false\", not \"{hostile}\"");
                var comp = new FakeAttackProperties { alwaysHostile = hostile == "true", aggroRangeCells = range };
                WithComp(ctx, animal, comp, race =>
                {
                    PoolEntry entry = AnimalPool.EntryFor(race);
                    CheckLeftOutAsAttacker(ctx, entry);
                    Settings.SetIncluded(entry, true);
                    AnimalGachaMachineMod.ApplySettings();
                    entry = AnimalPool.EntryFor(race);
                    ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is still left out after ticking it on");
                });
            });
        }

        [Then("a fake creature comp with always hostile false and attack range 0 on the race of {string} leaves it included")]
        public Task FakeCalmComp(PickleContext ctx, string animal)
        {
            return OnMain(() => WithComp(ctx, animal, new FakeAttackProperties(),
                race => CheckIncludedWithoutReason(ctx, AnimalPool.EntryFor(race))));
        }

        [Then("a fake creature comp with attack settings that are text, not numbers or true or false, on the race of {string} leaves it included")]
        public Task FakeTextComp(PickleContext ctx, string animal)
        {
            return OnMain(() => WithComp(ctx, animal, new FakeTextAttackProperties(),
                race => CheckIncludedWithoutReason(ctx, AnimalPool.EntryFor(race))));
        }

        [Then("a fake creature comp that attacks on sight on the race of {string} is ticked on by Include All for the source {string}")]
        public Task FakeAttackerIncludeAll(PickleContext ctx, string animal, string source)
        {
            return OnMain(() => WithComp(ctx, animal, new FakeAttackProperties { alwaysHostile = true }, race =>
            {
                CheckLeftOutAsAttacker(ctx, AnimalPool.EntryFor(race));
                ctx.Require(Source(ctx, source).Any(e => e.race == race), $"{animal} does not come from \"{source}\"");
                Settings.SetSourceIncluded(source, true);
                AnimalGachaMachineMod.ApplySettings();
                PoolEntry entry = AnimalPool.EntryFor(race);
                ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is still left out after Include All");
            }));
        }

        [Then("a fake boss setting and a fake creature comp that attacks on sight on the race of {string} leave it out as a boss creature")]
        public Task FakeAttackingBoss(PickleContext ctx, string animal)
        {
            return OnMain(() => WithExtension(ctx, animal, false, new FakeBossExtension { boss = true },
                _ => WithComp(ctx, animal, new FakeAttackProperties { alwaysHostile = true },
                    race => CheckLeftOutAsBoss(ctx, AnimalPool.EntryFor(race)), requireIncluded: false)));
        }

        [Then("{string} is left out for attacking on sight")]
        public Task LeftOutAsAttacker(PickleContext ctx, string animal)
        {
            return OnMain(() => CheckLeftOutAsAttacker(ctx, Entry(ctx, animal)));
        }

        // ====================================================================================
        // Bosses (change request C1)
        // ====================================================================================

        [Then("{string} is left out as a boss creature")]
        public Task LeftOutAsBoss(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = DefDatabase<ThingDef>.GetNamedSilentFail(animal);
                ctx.Require(race != null, DefDatabase<PawnKindDef>.GetNamedSilentFail(animal) != null
                    ? $"\"{animal}\" is only a PawnKindDef; name the race's ThingDef"
                    : $"there is no ThingDef \"{animal}\" (typo, or a mod missing from the test mod list?)");
                CheckLeftOutAsBoss(ctx, Entry(ctx, animal));
            });
        }

        [Then("a fake mod extension with {string} true on the {word} of {string} leaves it out as a boss creature, and ticking it on includes it")]
        public Task FakeBossSetting(PickleContext ctx, string setting, string word, string animal)
        {
            return OnMain(() =>
            {
                ctx.Require(BossSettings.Contains(setting), $"there is no boss setting \"{setting}\"");
                ctx.Require(word == "race" || word == "kind", $"expected \"race\" or \"kind\", not \"{word}\"");
                var extension = new FakeBossExtension
                {
                    boss = setting == "boss",
                    isBoss = setting == "isBoss",
                    worldBoss = setting == "worldBoss"
                };

                WithExtension(ctx, animal, word == "kind", extension, race =>
                {
                    PoolEntry entry = AnimalPool.EntryFor(race);
                    CheckLeftOutAsBoss(ctx, entry);
                    Settings.SetIncluded(entry, true);
                    AnimalGachaMachineMod.ApplySettings();
                    entry = AnimalPool.EntryFor(race);
                    ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is still left out after ticking it on");
                });
            });
        }

        [Then("a fake mod extension with every boss setting false on the race of {string} leaves it included")]
        public Task FakeSettingsFalse(PickleContext ctx, string animal)
        {
            return OnMain(() => WithExtension(ctx, animal, false, new FakeBossExtension(),
                race => CheckIncludedWithoutReason(ctx, AnimalPool.EntryFor(race))));
        }

        [Then("a fake mod extension with a {string} setting that is text, not true or false, on the race of {string} leaves it included")]
        public Task FakeTextSetting(PickleContext ctx, string setting, string animal)
        {
            return OnMain(() =>
            {
                ctx.Require(setting == "boss", $"the text extension only has a \"boss\" setting, not \"{setting}\"");
                WithExtension(ctx, animal, false, new FakeTextExtension(),
                    race => CheckIncludedWithoutReason(ctx, AnimalPool.EntryFor(race)));
            });
        }

        // ====================================================================================
        // No market value (change C3)
        // ====================================================================================

        [Then("no market value listed on the race of {string} leaves it out for having no market value, and ticking it on includes it in the Bronze tier")]
        public Task NoValueListed(PickleContext ctx, string animal)
        {
            return OnMain(() => WithMarketValue(ctx, animal, null, race => CheckNoValueThenTickOn(ctx, race)));
        }

        [Then("a market value of {int} listed on the race of {string} leaves it out for having no market value, and ticking it on includes it in the Bronze tier")]
        public Task WorthlessValue(PickleContext ctx, int value, string animal)
        {
            return OnMain(() => WithMarketValue(ctx, animal, value, race => CheckNoValueThenTickOn(ctx, race)));
        }

        [Then("a market value of {int} listed on the race of {string} leaves it included")]
        public Task ListedValue(PickleContext ctx, int value, string animal)
        {
            return OnMain(() => WithMarketValue(ctx, animal, value,
                race => CheckIncludedWithoutReason(ctx, AnimalPool.EntryFor(race))));
        }

        [Then("no market value listed on the race of {string} is ticked on by Include All for the source {string}")]
        public Task NoValueIncludeAll(PickleContext ctx, string animal, string source)
        {
            return OnMain(() => WithMarketValue(ctx, animal, null, race =>
            {
                CheckLeftOutForNoValue(ctx, AnimalPool.EntryFor(race));
                ctx.Require(Source(ctx, source).Any(e => e.race == race), $"{animal} does not come from \"{source}\"");
                Settings.SetSourceIncluded(source, true);
                AnimalGachaMachineMod.ApplySettings();
                PoolEntry entry = AnimalPool.EntryFor(race);
                ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is still left out after Include All");
            }));
        }

        [Then("a fake boss setting and no market value on the race of {string} leave it out as a boss creature")]
        public Task WorthlessBoss(PickleContext ctx, string animal)
        {
            return OnMain(() => WithExtension(ctx, animal, false, new FakeBossExtension { boss = true },
                _ => WithMarketValue(ctx, animal, null,
                    race => CheckLeftOutAsBoss(ctx, AnimalPool.EntryFor(race)), requireIncluded: false)));
        }

        [Then("a fake creature comp that attacks on sight and no market value on the race of {string} leave it out for attacking on sight")]
        public Task WorthlessAttacker(PickleContext ctx, string animal)
        {
            return OnMain(() => WithComp(ctx, animal, new FakeAttackProperties { alwaysHostile = true },
                _ => WithMarketValue(ctx, animal, null,
                    race => CheckLeftOutAsAttacker(ctx, AnimalPool.EntryFor(race)), requireIncluded: false)));
        }

        [Then("no animal from the game or a DLC is left out for having no market value")]
        public Task GameAnimalsHaveValues(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<PoolEntry> worthless = AnimalPool.All.Where(e => Reason(e) == NoValueReason).ToList();
                ctx.Attach("no-market-value", worthless.Count == 0
                    ? "no animal is left out for having no market value"
                    : string.Join("\n", worthless.Select(e => $"{e.race.defName} ({e.sourceId})")));
                CheckNames(ctx, worthless.Where(e => e.race.modContentPack?.IsOfficialMod == true), "without a market value");
            });
        }

        [Then("{string} is left out for having no market value")]
        public Task LeftOutForNoValue(PickleContext ctx, string animal)
        {
            return OnMain(() => CheckLeftOutForNoValue(ctx, Entry(ctx, animal)));
        }

        // ====================================================================================
        // Orders of a tier
        // ====================================================================================

        [Then("neither {string} draw can be ordered, saying {string}")]
        public Task NeitherOrderable(PickleContext ctx, string tier, string reason)
        {
            return OnMain(() =>
            {
                foreach (GachaOrder order in Orders(ctx, tier))
                {
                    ctx.Assert(string.Equals(order.disabledReason, reason, StringComparison.Ordinal),
                        $"{order.recipe.defName}: {order.disabledReason ?? "can be ordered"}");
                }
            });
        }

        [Then("both {string} draws can be ordered")]
        public Task BothOrderable(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                foreach (GachaOrder order in Orders(ctx, tier))
                {
                    ctx.Assert(order.disabledReason == null, $"{order.recipe.defName}: {order.disabledReason}");
                }
            });
        }

        [Then("every {string} order at the machine shows the reason {string}")]
        public Task OrdersShowReason(PickleContext ctx, string tier, string reason)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                List<Bill> bills = DrawSteps.Machine(ctx).billStack.Bills
                    .Where(b => b.recipe.GetModExtension<GachaDrawExtension>()?.tier == t)
                    .ToList();
                ctx.Require(bills.Count > 0, $"the machine has no {tier} order");

                // The line the game draws under a bill is not public.
                var status = AccessTools.PropertyGetter(typeof(Bill_GachaDraw), "StatusString");
                ctx.Require(status != null, "the bill's status line was not found");
                foreach (Bill bill in bills)
                {
                    ctx.Assert(bill is Bill_GachaDraw, $"the order is a {bill.GetType().Name}, not a Bill_GachaDraw");
                    ctx.Assert(!bill.ShouldDoNow(), $"{bill.recipe.defName} would still be worked on");
                    string shown = (string)status.Invoke(bill, null);
                    ctx.Assert(shown != null && shown.Contains(reason), $"{bill.recipe.defName} shows \"{shown}\"");
                }
            });
        }

        // ====================================================================================
        // What came out
        // ====================================================================================

        [Then("every new animal is a {string}")]
        public Task ArrivalsAre(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = RequireThingDef(ctx, animal);
                TestState state = TestState.For(ctx);
                state.Observe(RequireMap(ctx));
                ctx.Require(state.arrivals.Count > 0, "no new animal has come out of the machine");
                List<string> others = state.arrivals.Values.Where(a => a.pawn.def != race).Select(a => a.pawn.def.defName).ToList();
                ctx.Assert(others.Count == 0, "also came out: " + string.Join(", ", others));
            });
        }

        [Then("{int} free draws from the {string} tier give only {string}, second animals included", TimeoutSeconds = 300)]
        public async Task FreeDrawsGiveOnly(PickleContext ctx, int count, string tier, string animal)
        {
            for (int done = 0; done < count; done++)
            {
                await OnMain(() =>
                {
                    ThingDef race = RequireThingDef(ctx, animal);
                    Building_GachaMachine machine = DrawSteps.Machine(ctx);
                    ctx.Require(GachaDraw.TryDraw(machine, Tier(ctx, tier), false, out DrawResult result), $"a free {tier} draw failed");
                    List<string> others = result.animals.Where(a => a.def != race).Select(a => a.def.defName).ToList();
                    CommonSteps.RemoveDrawn(ctx, result.animals);

                    ctx.Assert(others.Count == 0, $"draw {done + 1} gave " + string.Join(", ", others));
                });
                await ctx.WaitFrames(1);
            }
        }

        // ====================================================================================
        // Helpers
        // ====================================================================================

        private static Task Change(Action change)
        {
            return OnMain(() =>
            {
                change();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        /// <summary>The rules of research R8 and R16 and FR-041, worked out here rather than read from the reason.</summary>
        private static bool IsSpecialCase(PoolEntry entry) =>
            entry.race.race.Dryad || IsBoss(entry) || entry.race.defName == QuestOnlyAnimal || AttacksOnSight(entry)
            || FromOffByDefaultMod(entry) || HasNoListedValue(entry);

        private static bool FromOffByDefaultMod(PoolEntry entry)
        {
            string id = entry.race.modContentPack?.PackageId.ToLowerInvariant();
            if (id != null && id.EndsWith("_steam"))
            {
                id = id.Substring(0, id.Length - "_steam".Length);
            }

            return OffByDefaultMods.Contains(id);
        }

        private static bool HasNoListedValue(PoolEntry entry)
        {
            StatModifier listed = entry.race.statBases?.FirstOrDefault(m => m.stat == StatDefOf.MarketValue);
            return listed == null || listed.value <= 0f;
        }

        private static bool AttacksOnSight(PoolEntry entry) =>
            NamedAttackers.Contains(entry.race.defName) || entry.race.comps != null && entry.race.comps.Any(c => c != null
                && (ValueOf(c, "alwaysHostile") is true
                    || ValueOf(c, "aggroRangeCells") is int cells && cells > 0
                    || ValueOf(c, "aggroRangeCells") is float distance && distance > 0f));

        private static object ValueOf(object owner, string name)
        {
            try
            {
                // The same lookup as the mod's: instance fields, no private ones of a base type.
                var field = owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                return field?.GetValue(owner);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static bool HasAttackReason(PoolEntry entry) => Reason(entry) == AttackReason;

        private static void CheckLeftOutAsAttacker(PickleContext ctx, PoolEntry entry)
        {
            string name = entry.race.defName;
            ctx.Assert(!entry.included && !AnimalPool.Included(entry.tier).Contains(entry), $"{name} is included");
            ctx.Assert(HasAttackReason(entry), $"{name} shows \"{Reason(entry)}\", not an attack-on-sight reason");
        }

        /// <summary>As <see cref="WithExtension"/>, with a comp on the animal's race.</summary>
        private static void WithComp(PickleContext ctx, string animal, CompProperties comp, Action<ThingDef> check, bool requireIncluded = true)
        {
            PoolEntry entry = Entry(ctx, animal);
            ctx.Require(!requireIncluded || entry.included && entry.specialReasonKey == null, $"{animal} is already left out or a special case");
            ThingDef race = entry.race;
            bool hadNoList = race.comps == null;
            try
            {
                if (hadNoList)
                {
                    race.comps = new List<CompProperties>();
                }

                race.comps.Add(comp);
                AnimalGachaMachineMod.ApplySettings();
                check(race);
            }
            finally
            {
                race.comps?.Remove(comp);
                if (hadNoList)
                {
                    race.comps = null;
                }

                Settings.ResetToDefaults();
                AnimalGachaMachineMod.ApplySettings();
            }
        }

        /// <summary>
        /// Gives the animal's race another listed market value, or none when
        /// <paramref name="value"/> is null, rebuilds the pool, runs the check and puts the race's
        /// own list back, pass or fail. Main thread only, in one go.
        /// </summary>
        private static void WithMarketValue(PickleContext ctx, string animal, int? value, Action<ThingDef> check, bool requireIncluded = true)
        {
            PoolEntry entry = Entry(ctx, animal);
            ctx.Require(!requireIncluded || entry.included && entry.specialReasonKey == null, $"{animal} is already left out or a special case");
            ThingDef race = entry.race;
            List<StatModifier> original = race.statBases;
            try
            {
                List<StatModifier> changed = original?.Where(m => m.stat != StatDefOf.MarketValue).ToList() ?? new List<StatModifier>();
                if (value.HasValue)
                {
                    changed.Add(new StatModifier { stat = StatDefOf.MarketValue, value = value.Value });
                }

                race.statBases = changed;
                StatDefOf.MarketValue.Worker.TryClearCache();
                AnimalGachaMachineMod.ApplySettings();
                check(race);
            }
            finally
            {
                race.statBases = original;
                StatDefOf.MarketValue.Worker.TryClearCache();
                Settings.ResetToDefaults();
                AnimalGachaMachineMod.ApplySettings();
            }
        }

        private static void CheckLeftOutForNoValue(PickleContext ctx, PoolEntry entry)
        {
            string name = entry.race.defName;
            ctx.Assert(!entry.included && !AnimalPool.Included(entry.tier).Contains(entry), $"{name} is included");
            ctx.Assert(Reason(entry) == NoValueReason, $"{name} shows \"{Reason(entry)}\", not \"{NoValueReason}\"");
        }

        private static void CheckNoValueThenTickOn(PickleContext ctx, ThingDef race)
        {
            PoolEntry entry = AnimalPool.EntryFor(race);
            CheckLeftOutForNoValue(ctx, entry);
            Settings.SetIncluded(entry, true);
            AnimalGachaMachineMod.ApplySettings();
            entry = AnimalPool.EntryFor(race);
            ctx.Assert(entry.included && entry.tier == GachaTier.Bronze && AnimalPool.Included(GachaTier.Bronze).Contains(entry),
                $"{race.defName} is not in the Bronze tier after ticking it on ({entry.tier}, included: {entry.included})");
        }

        private static bool IsBoss(PoolEntry entry) =>
            entry.kind.isBoss
            || HasBossSetting(entry.race.modExtensions)
            || HasBossSetting(entry.kind.modExtensions)
            || NamedBosses.Contains(entry.race.defName);

        private static bool HasBossSetting(List<DefModExtension> extensions) =>
            extensions != null && extensions.Any(x => x != null && BossSettings.Any(name => IsTrue(x, name)));

        private static bool IsTrue(DefModExtension extension, string name) => ValueOf(extension, name) is true;

        private static string Reason(PoolEntry entry) =>
            entry.specialReasonKey == null ? "no reason" : entry.specialReasonKey.Translate().ToString();

        private static void CheckLeftOutAsBoss(PickleContext ctx, PoolEntry entry)
        {
            string name = entry.race.defName;
            ctx.Assert(!entry.included && !AnimalPool.Included(entry.tier).Contains(entry), $"{name} is included");
            ctx.Assert(Reason(entry) == BossReason, $"{name} shows \"{Reason(entry)}\", not \"{BossReason}\"");
        }

        private static void CheckIncludedWithoutReason(PickleContext ctx, PoolEntry entry)
        {
            string name = entry.race.defName;
            ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{name} is left out");
            ctx.Assert(entry.specialReasonKey == null, $"{name} has the reason \"{Reason(entry)}\"");
        }

        /// <summary>
        /// Puts a fake extension on the animal's race or pool kind, rebuilds the pool, runs the check
        /// and takes it all off again, pass or fail: the game is shared between scenarios. Main
        /// thread only, in one go, so nothing else sees the changed def.
        /// </summary>
        private static void WithExtension(PickleContext ctx, string animal, bool onKind, DefModExtension extension, Action<ThingDef> check)
        {
            PoolEntry entry = Entry(ctx, animal);
            ctx.Require(entry.included && entry.specialReasonKey == null, $"{animal} is already left out or a special case");
            ThingDef race = entry.race;
            Def def = onKind ? (Def)entry.kind : race;
            bool hadNoList = def.modExtensions == null;
            try
            {
                if (hadNoList)
                {
                    def.modExtensions = new List<DefModExtension>();
                }

                def.modExtensions.Add(extension);
                AnimalGachaMachineMod.ApplySettings();
                check(race);
            }
            finally
            {
                def.modExtensions?.Remove(extension);
                if (hadNoList)
                {
                    def.modExtensions = null;
                }

                Settings.IncludeOverrides.Remove(race.defName);
                AnimalGachaMachineMod.ApplySettings();
            }
        }

        private static void CheckNames(PickleContext ctx, IEnumerable<PoolEntry> wrong, string what)
        {
            List<string> names = wrong.Select(e => e.race.defName).ToList();
            ctx.Assert(names.Count == 0, what + ": " + string.Join(", ", names));
        }

        /// <summary>A source with no animal is a setup error, so no check passes on nothing.</summary>
        private static List<PoolEntry> Source(PickleContext ctx, string source)
        {
            List<PoolEntry> entries = AnimalPool.All.Where(e => e.sourceId == source).ToList();
            ctx.Require(entries.Count > 0, $"no animal comes from the source \"{source}\"");
            return entries;
        }

        /// <summary>The silver and golden token orders of one tier, as the orders tab gets them.</summary>
        private static List<GachaOrder> Orders(PickleContext ctx, string tier)
        {
            GachaTier t = Tier(ctx, tier);
            List<GachaOrder> orders = GachaOrders.For(DrawSteps.Machine(ctx))
                .Where(o => o.recipe.GetModExtension<GachaDrawExtension>().tier == t)
                .ToList();
            ctx.Require(orders.Count == 2, $"the machine lists {orders.Count} {tier} draws");
            return orders;
        }

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }

        private static PoolEntry Entry(PickleContext ctx, string animal)
        {
            PoolEntry entry = AnimalPool.EntryFor(RequireThingDef(ctx, animal));
            ctx.Require(entry != null, $"{animal} is not in the pool");
            return entry;
        }
    }

    /// <summary>Stands in for another mod's boss marker.</summary>
    public class FakeBossExtension : DefModExtension
    {
        public bool boss;
        public bool isBoss;
        public bool worldBoss;
    }

    /// <summary>Stands in for another mod's attack-on-sight comp.</summary>
    public class FakeAttackProperties : CompProperties
    {
        public bool alwaysHostile;
        public int aggroRangeCells;
    }

    /// <summary>Attack settings that are not true or false or a number.</summary>
    public class FakeTextAttackProperties : CompProperties
    {
        public string alwaysHostile = "true";
        public string aggroRangeCells = "2";
    }

    /// <summary>A setting with a boss name that is not true or false.</summary>
    public class FakeTextExtension : DefModExtension
    {
        public string boss = "true";
    }
}
