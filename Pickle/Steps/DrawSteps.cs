using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using Verse.AI;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Drawing an animal: orders, the colonist, silver, walls and what comes out (task T022; see
    /// specs/001-gacha-machine/qa-report.md). Payment is checked through a real order and a real
    /// colonist. All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class DrawSteps
    {
        private const int NearX = 96;
        private const int NearZ = 95;
        private const int TicksPerChunk = 60;
        private const int DrawsPerFrame = 20;
        private const int AgeDrawsPerCheck = 50;

        // ====================================================================================
        // Options
        // ====================================================================================

        [Given("both lucky drop chances are set to {int}%")]
        public Task BothChances(PickleContext ctx, int percent)
        {
            return OnMain(() =>
            {
                LuckySteps.SetAllSecondChances(percent / 100f);
                AnimalGachaMachineMod.Settings.TokenChance = percent / 100f;
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Given("only {string} is included in its tier")]
        public Task OnlyIncluded(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                PoolEntry only = AnimalPool.EntryFor(RequireThingDef(ctx, name));
                ctx.Require(only != null, $"{name} is not in the pool");
                Dictionary<string, bool> overrides = AnimalGachaMachineMod.Settings.IncludeOverrides;
                foreach (PoolEntry other in AnimalPool.All.Where(e => e.tier == only.tier))
                {
                    overrides[other.race.defName] = other == only;
                }

                AnimalGachaMachineMod.ApplySettings();
                ctx.Require(AnimalPool.Included(only.tier).Count == 1, $"the {only.tier} tier still has other animals");
            });
        }

        // ====================================================================================
        // The colonist
        // ====================================================================================

        [Given("a gacha worker {string} stands at \\({int}, {int})")]
        public Task WorkerStands(PickleContext ctx, string name, int x, int z)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                TestState.For(ctx);
                IntVec3 cell = RequireCell(ctx, map, x, z);
                WorkTypeDef basic = DefDatabase<WorkTypeDef>.GetNamed("BasicWorker");

                Pawn pawn = null;
                for (int attempt = 0; attempt < 30 && pawn == null; attempt++)
                {
                    Pawn candidate = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Colonist, Faction.OfPlayer, forceGenerateNewPawn: true));
                    if (!candidate.WorkTypeIsDisabled(basic)
                        && candidate.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)
                        && candidate.health.capacities.CapableOf(PawnCapacityDefOf.Moving))
                    {
                        pawn = candidate;
                    }
                }

                ctx.Require(pawn != null, "could not generate a colonist who can do basic work");
                pawn.Name = new NameTriple("Test", name, "Worker");
                pawn.inventory?.innerContainer.ClearAndDestroyContents();
                GenSpawn.Spawn(pawn, cell, map);

                pawn.workSettings.EnableAndInitialize();
                foreach (WorkTypeDef work in DefDatabase<WorkTypeDef>.AllDefsListForReading)
                {
                    pawn.workSettings.SetPriority(work, work == basic ? 3 : 0);
                }

                for (int hour = 0; hour < 24; hour++)
                {
                    pawn.timetable.SetAssignment(hour, TimeAssignmentDefOf.Anything);
                }

                if (pawn.needs.food != null)
                {
                    pawn.needs.food.CurLevelPercentage = 1f;
                }

                if (pawn.needs.rest != null)
                {
                    pawn.needs.rest.CurLevelPercentage = 1f;
                }
            });
        }

        [When("I draft the gacha worker {string}")]
        public Task Draft(PickleContext ctx, string name) => SetDrafted(ctx, name, true);

        [When("I release the gacha worker {string}")]
        public Task Release(PickleContext ctx, string name) => SetDrafted(ctx, name, false);

        [Then("nobody has a gacha job")]
        public Task NobodyHasJob(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<string> busy = RequireMap(ctx).mapPawns.AllPawnsSpawned
                    .Where(p => p.CurJob?.bill != null && p.CurJob.targetA.Thing is Building_GachaMachine)
                    .Select(p => p.LabelShort).ToList();
                ctx.Assert(busy.Count == 0, "working at the machine: " + string.Join(", ", busy));
            });
        }

        // ====================================================================================
        // Silver
        // ====================================================================================

        [Given("the {string} price in silver lies near the machine")]
        public Task PriceNear(PickleContext ctx, string tier)
        {
            return OnMain(() => SpawnNear(ctx, ThingDefOf.Silver, Price(ctx, tier)));
        }

        [Given("{int} times the {string} price in silver lies near the machine")]
        public Task PricesNear(PickleContext ctx, int times, string tier)
        {
            return OnMain(() => SpawnNear(ctx, ThingDefOf.Silver, times * Price(ctx, tier)));
        }

        [Given("{int} silver lies near the machine")]
        public Task SilverNear(PickleContext ctx, int count)
        {
            return OnMain(() => SpawnNear(ctx, ThingDefOf.Silver, count));
        }

        [Given("one silver less than the {string} price lies near the machine")]
        public Task OneLessNear(PickleContext ctx, string tier)
        {
            return OnMain(() => SpawnNear(ctx, ThingDefOf.Silver, Price(ctx, tier) - 1));
        }

        [Given("the {string} price in silver lies in a sealed room at \\({int}, {int})")]
        public Task PriceSealed(PickleContext ctx, string tier, int x, int z)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                IntVec3 cell = RequireCell(ctx, map, x, z);
                SpawnStack(ThingDefOf.Silver, Price(ctx, tier), cell, map);
                foreach (IntVec3 offset in GenAdj.AdjacentCells)
                {
                    SpawnWall(cell + offset, map);
                }
            });
        }

        [Given("the {string} price in silver lies in front of the machine")]
        public Task PriceInFront(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                SpawnStack(ThingDefOf.Silver, Price(ctx, tier), machine.InteractionCell, machine.Map);
            });
        }

        [Given("I note the silver on the map")]
        public Task NoteSilver(PickleContext ctx)
        {
            return OnMain(() => { TestState.For(ctx).notedSilver = SilverOnMap(RequireMap(ctx)); });
        }

        [Then("exactly {int} times the {string} price in silver has been used up")]
        public Task PricesUsedUp(PickleContext ctx, int times, string tier)
        {
            return OnMain(() => CheckUsedUp(ctx, times * Price(ctx, tier)));
        }

        [Then("no silver has been used up")]
        public Task NoSilverUsedUp(PickleContext ctx)
        {
            return OnMain(() => CheckUsedUp(ctx, 0));
        }

        // ====================================================================================
        // Orders
        // ====================================================================================

        [When("I order a {string} draw at the machine")]
        public Task Order(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                RecipeDef recipe = DefDatabase<RecipeDef>.GetNamedSilentFail("AGM_Draw_" + Tier(ctx, tier));
                ctx.Require(recipe != null, $"there is no silver draw for {tier}");
                GachaOrders.Add(Machine(ctx), recipe);
            });
        }

        [When("the order is set to repeat {int} times")]
        public Task RepeatTimes(PickleContext ctx, int times)
        {
            return OnMain(() =>
            {
                Bill_GachaDraw bill = OnlyOrder(ctx);
                bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
                bill.repeatCount = times;
            });
        }

        [When("the order is set to repeat forever")]
        public Task RepeatForever(PickleContext ctx)
        {
            return OnMain(() => { OnlyOrder(ctx).repeatMode = BillRepeatModeDefOf.Forever; });
        }

        [Then("the order is still waiting with {int} draws to go")]
        public Task OrderWaiting(PickleContext ctx, int count)
        {
            return OnMain(() =>
            {
                Bill_GachaDraw bill = OnlyOrder(ctx);
                ctx.Assert(bill.repeatMode == BillRepeatModeDefOf.RepeatCount && bill.repeatCount == count,
                    $"the order is {bill.repeatMode.defName} with {bill.repeatCount} to go");
            });
        }

        [Then("the machine lists the silver draws Bronze, Silver, Gold and Platinum first, in that order")]
        public Task SilverDrawsFirst(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                List<GachaOrder> orders = GachaOrders.For(machine);
                List<string> expected = Tiers().Select(t => "AGM_Draw_" + t).ToList();
                List<string> listed = orders.Select(o => o.recipe.defName).ToList();
                ctx.Assert(listed.Take(expected.Count).SequenceEqual(expected), "the machine lists " + string.Join(", ", listed));
                ctx.Assert(orders.Take(expected.Count).All(o => o.disabledReason == null), "a silver draw can't be ordered");

                // Every stone's machine takes the same orders, through the same tab.
                foreach (StoneVariant variant in StoneVariants.All)
                {
                    ctx.Assert(machine.def.AllRecipes.All(r => variant.machine.AllRecipes.Contains(r)), $"{variant.machine.defName} lacks draws");
                    ctx.Assert(variant.machine.inspectorTabs?.Contains(typeof(ITab_GachaDraws)) == true, $"{variant.machine.defName} has no orders tab");
                }
            });
        }

        [Then("each silver order is labelled with its tier and that tier's price in silver")]
        public Task SilverLabels(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach ((GachaTier tier, GachaOrder order) in SilverOrders(ctx))
                {
                    string expected = $"{tier} tier draw ({AnimalGachaMachineMod.Settings.PriceOf(tier)} silver)";
                    ctx.Assert(string.Equals(order.label, expected, StringComparison.Ordinal), $"the {tier} order reads \"{order.label}\", not \"{expected}\"");
                }
            });
        }

        [Then("each silver order asks for exactly its tier's price in silver")]
        public Task SilverIngredients(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach ((GachaTier tier, GachaOrder order) in SilverOrders(ctx))
                {
                    var bill = new Bill_GachaDraw(order.recipe);
                    List<IngredientCount> ingredients = order.recipe.ingredients;
                    ctx.Assert(ingredients.Count == 1 && ingredients[0].IsFixedIngredient && ingredients[0].FixedIngredient == ThingDefOf.Silver,
                        $"the {tier} order doesn't ask for silver alone");
                    int count = ingredients[0].CountRequiredOfFor(ThingDefOf.Silver, order.recipe, bill);
                    ctx.Assert(count == AnimalGachaMachineMod.Settings.PriceOf(tier), $"the {tier} order asks for {count} silver");
                }
            });
        }

        // ====================================================================================
        // Running the game
        // ====================================================================================

        [When("I let the game run until {int} new animals have come out of the machine, at most {int} ticks", TimeoutSeconds = 600)]
        public Task RunUntilAnimals(PickleContext ctx, int count, int ticks)
        {
            return RunUntil(ctx, ticks, $"{count} new animals", map =>
            {
                TestState state = TestState.For(ctx);
                state.Observe(map);
                return state.arrivals.Count >= count;
            });
        }

        [When("I let the game run until {string} is carrying silver to the machine, at most {int} ticks", TimeoutSeconds = 600)]
        public Task RunUntilCarrying(PickleContext ctx, string name, int ticks)
        {
            return RunUntil(ctx, ticks, $"{name} carrying silver to the machine", map =>
            {
                Pawn pawn = Worker(ctx, name);
                return AtGachaBill(pawn) && pawn.carryTracker.CarriedThing?.def == ThingDefOf.Silver;
            });
        }

        [When("I let the game run until {string} is pulling the lever, at most {int} ticks", TimeoutSeconds = 600)]
        public Task RunUntilPulling(PickleContext ctx, string name, int ticks)
        {
            return RunUntil(ctx, ticks, $"{name} pulling the lever", map =>
            {
                Pawn pawn = Worker(ctx, name);
                TestState state = TestState.For(ctx);
                state.Observe(map);
                return AtGachaBill(pawn)
                    && pawn.jobs.curDriver is JobDriver_DoBill driver
                    && driver.ticksSpentDoingRecipeWork > 0
                    && driver.workLeft > 0f;
            });
        }

        // ====================================================================================
        // What came out
        // ====================================================================================

        [Then("{int} new animals have come out of the machine")]
        public Task AnimalsCameOut(PickleContext ctx, int count)
        {
            return OnMain(() => CheckArrivalCount(ctx, count));
        }

        [Then("no new animal has come out of the machine")]
        public Task NoAnimalCameOut(PickleContext ctx)
        {
            return OnMain(() => CheckArrivalCount(ctx, 0));
        }

        [Then("every new animal is from the {string} tier")]
        public Task ArrivalsFromTier(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                foreach (ArrivedAnimal arrival in Arrivals(ctx))
                {
                    ctx.Assert(AnimalPool.Included(t).Any(e => e.race == arrival.pawn.def), $"{arrival.pawn.def.defName} is not in the {tier} tier");
                }
            });
        }

        [Then("every new animal is wild, not tame and not hostile")]
        public Task ArrivalsWild(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach (ArrivedAnimal arrival in Arrivals(ctx))
                {
                    CheckWild(ctx, arrival.pawn);
                }
            });
        }

        [Then("every new animal is on a free standable cell {int} cells from the machine")]
        public Task ArrivalsAtDistance(PickleContext ctx, int cells)
        {
            return OnMain(() =>
            {
                IntVec3 machine = Machine(ctx).Position;
                foreach (ArrivedAnimal arrival in Arrivals(ctx))
                {
                    float distance = (arrival.cell - machine).LengthHorizontal;
                    ctx.Assert(arrival.freeStandable && distance >= cells && distance < cells + 1,
                        $"{arrival.pawn.def.defName} appeared at {arrival.cell}, {distance:0.##} cells away, free and standable: {arrival.freeStandable}");
                }
            });
        }

        [Then("a message names the new animal and says it came from the {string} tier")]
        public Task MessageNamesAnimal(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                List<string> messages = Find.Archive.ArchivablesListForReading.OfType<Message>().Select(m => m.text).ToList();
                foreach (ArrivedAnimal arrival in Arrivals(ctx))
                {
                    string expected = $"{arrival.pawn.kindDef.label} came out of the gacha machine ({t} tier).";
                    ctx.Assert(messages.Any(m => string.Equals(m, expected, StringComparison.OrdinalIgnoreCase)),
                        $"no message \"{expected}\"; the messages are: {string.Join(" | ", messages)}");
                }
            });
        }

        [Then("no gacha letter was sent")]
        public Task NoLetter(PickleContext ctx)
        {
            return OnMain(() =>
            {
                string[] titles = { "Lucky draw!", "Golden token!", "Jackpot!" };
                List<string> sent = Find.Archive.ArchivablesListForReading.OfType<Letter>()
                    .Select(l => l.Label.ToString())
                    .Where(titles.Contains).ToList();
                ctx.Assert(sent.Count == 0, "letters sent: " + string.Join(", ", sent));
            });
        }

        [Then("{int} free draws from the {string} tier all give a wild, calm animal of that tier", TimeoutSeconds = 300)]
        public Task FreeDrawsWild(PickleContext ctx, int count, string tier)
        {
            return FreeDraws(ctx, count, tier, animal => CheckWild(ctx, animal));
        }

        [Then("at most {int} free draws from the {string} tier give both genders, babies and adults", TimeoutSeconds = 600)]
        public async Task FreeDrawsAgesAndGenders(PickleContext ctx, int max, string tier)
        {
            int draws = 0, males = 0, females = 0, youngest = 0, grown = 0;
            while (draws < max && (males == 0 || females == 0 || youngest == 0 || grown == 0))
            {
                await FreeDraws(ctx, Math.Min(AgeDrawsPerCheck, max - draws), tier, animal =>
                {
                    CheckWild(ctx, animal);
                    draws++;
                    if (animal.gender == Gender.Male)
                    {
                        males++;
                    }
                    else if (animal.gender == Gender.Female)
                    {
                        females++;
                    }

                    if (animal.ageTracker.CurLifeStageIndex == 0)
                    {
                        youngest++;
                    }

                    if (animal.ageTracker.CurLifeStageIndex == animal.RaceProps.lifeStageAges.Count - 1)
                    {
                        grown++;
                    }
                });
            }

            await OnMain(() =>
            {
                string counts = $"{males} male, {females} female, {youngest} in the first life stage, {grown} in the last, of {draws} draws";
                ctx.Attach("ages-and-genders", counts);
                ctx.Assert(males > 0 && females > 0 && youngest > 0 && grown > 0, counts);
            });
        }

        // ====================================================================================
        // Walls and the machine
        // ====================================================================================

        [Given("walls fill every cell touching the machine except the spot in front of it")]
        public Task WallsButFront(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                foreach (IntVec3 cell in GenAdj.AdjacentCells.Select(o => machine.Position + o).Where(c => c != machine.InteractionCell))
                {
                    SpawnWall(cell, machine.Map);
                }
            });
        }

        [Given("walls fill every cell touching the machine")]
        public Task WallsAll(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                foreach (IntVec3 offset in GenAdj.AdjacentCells)
                {
                    SpawnWall(machine.Position + offset, machine.Map);
                }
            });
        }

        [Given("walls shut in the machine together with the spot in front of it")]
        public Task WallsPocket(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                IntVec3 front = machine.InteractionCell;
                var pocket = new[] { machine.Position, front };
                foreach (IntVec3 cell in pocket.SelectMany(p => GenAdj.AdjacentCells.Select(o => p + o)).Distinct().Where(c => !pocket.Contains(c)))
                {
                    SpawnWall(cell, machine.Map);
                }
            });
        }

        [When("the gacha machine is destroyed")]
        public Task DestroyMachine(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Building_GachaMachine machine = Machine(ctx);
                Map map = machine.Map;

                // A destroyed building leaves a quarter of its build cost behind, silver included.
                // That silver is new, not payment, so it is added to the noted total; it has to be
                // exactly that much, so a payment lost here or later still shows.
                int leavings = machine.def.costList.Where(c => c.thingDef == ThingDefOf.Silver).Sum(c => c.count) / 4;
                int before = SilverOnMap(map);
                machine.Destroy(DestroyMode.KillFinalize);
                int dropped = SilverOnMap(map) - before;
                ctx.Require(dropped == leavings, $"destroying the machine changed the silver on the map by {dropped}, expected {leavings} of leavings");

                TestState state = TestState.For(ctx);
                if (state.notedSilver.HasValue)
                {
                    state.notedSilver += dropped;
                }
            });
        }

        [Then("the machine has no room to deliver an animal")]
        public Task NoRoom(PickleContext ctx)
        {
            return OnMain(() =>
            {
                bool found = GachaDraw.TryFindLandingCell(Machine(ctx), out IntVec3 cell);
                ctx.Assert(!found, $"there is room at {cell}");
            });
        }

        // ====================================================================================
        // Helpers
        // ====================================================================================

        /// <summary>Ticks the game one at a time until the condition holds, checked after every tick
        /// so a new animal is seen where it appeared.</summary>
        internal static async Task RunUntil(PickleContext ctx, int ticks, string what, Func<Map, bool> done)
        {
            int ran = 0;
            bool reached = false;
            while (!reached && ran < ticks)
            {
                await OnMain(() =>
                {
                    Map map = RequireMap(ctx);
                    reached = done(map);
                    for (int i = 0; i < TicksPerChunk && !reached && ran < ticks; i++)
                    {
                        Find.TickManager.DoSingleTick();
                        ran++;
                        reached = done(map);
                    }
                });
                await ctx.WaitFrames(1);
            }

            await OnMain(() => ctx.Assert(reached, $"not reached in {ticks} ticks: {what}. {Describe(ctx)}"));
        }

        /// <summary>Draws without a colonist or payment; each animal is checked and then removed.</summary>
        private static async Task FreeDraws(PickleContext ctx, int count, string tier, Action<Pawn> check)
        {
            for (int done = 0; done < count; done += DrawsPerFrame)
            {
                int batch = Math.Min(DrawsPerFrame, count - done);
                await OnMain(() =>
                {
                    GachaTier t = Tier(ctx, tier);
                    Building_GachaMachine machine = Machine(ctx);
                    for (int i = 0; i < batch; i++)
                    {
                        ctx.Require(GachaDraw.TryDraw(machine, t, false, out DrawResult result), $"a free {tier} draw failed");
                        ctx.Assert(result.success && result.animals.Count > 0, $"a free {tier} draw reported no animal");
                        try
                        {
                            foreach (Pawn animal in result.animals)
                            {
                                ctx.Assert(animal.Spawned && AnimalPool.Included(t).Any(e => e.race == animal.def),
                                    $"{animal.def.defName} is not a spawned animal of the {tier} tier");
                                check(animal);
                            }
                        }
                        finally
                        {
                            RemoveDrawn(ctx, result.animals);
                        }
                    }
                });
                await ctx.WaitFrames(1);
            }
        }

        private static void CheckWild(PickleContext ctx, Pawn animal)
        {
            bool bonded = animal.relations?.GetFirstDirectRelationPawn(PawnRelationDefOf.Bond) != null;
            bool trained = animal.training != null && animal.training.HasLearned(TrainableDefOf.Tameness);
            ctx.Assert(animal.Faction == null && !bonded && !trained && !animal.InMentalState && !animal.HostileTo(Faction.OfPlayer),
                $"{animal.def.defName}: faction {animal.Faction?.Name ?? "none"}, bonded {bonded}, tame {trained}, "
                + $"mental state {animal.MentalStateDef?.defName ?? "none"}, hostile {animal.HostileTo(Faction.OfPlayer)}");
        }

        private static IEnumerable<GachaTier> Tiers() => (GachaTier[])Enum.GetValues(typeof(GachaTier));

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }

        private static int Price(PickleContext ctx, string tier) => AnimalGachaMachineMod.Settings.PriceOf(Tier(ctx, tier));

        internal static Building_GachaMachine Machine(PickleContext ctx)
        {
            Building_GachaMachine machine = RequireMap(ctx).listerThings.AllThings.OfType<Building_GachaMachine>().FirstOrDefault();
            ctx.Require(machine != null, "there is no gacha machine on the map");
            return machine;
        }

        private static Pawn Worker(PickleContext ctx, string name)
        {
            Pawn pawn = RequireMap(ctx).mapPawns.FreeColonistsSpawned.FirstOrDefault(p => p.LabelShort == name);
            ctx.Require(pawn != null, $"there is no gacha worker \"{name}\"");
            return pawn;
        }

        private static Task SetDrafted(PickleContext ctx, string name, bool drafted)
        {
            return OnMain(() => { Worker(ctx, name).drafter.Drafted = drafted; });
        }

        private static bool AtGachaBill(Pawn pawn)
        {
            return pawn.CurJobDef == JobDefOf.DoBill && pawn.CurJob.targetA.Thing is Building_GachaMachine;
        }

        private static Bill_GachaDraw OnlyOrder(PickleContext ctx)
        {
            BillStack stack = Machine(ctx).billStack;
            ctx.Require(stack.Count == 1, $"the machine has {stack.Count} orders");
            var bill = stack[0] as Bill_GachaDraw;
            ctx.Assert(bill != null, $"the order is a {stack[0].GetType().Name}, not a Bill_GachaDraw");
            return bill;
        }

        private static List<(GachaTier, GachaOrder)> SilverOrders(PickleContext ctx)
        {
            List<GachaOrder> orders = GachaOrders.For(Machine(ctx));
            return Tiers().Select(tier =>
            {
                GachaOrder order = orders.FirstOrDefault(o => o.recipe.defName == "AGM_Draw_" + tier);
                ctx.Require(order != null, $"the machine lists no {tier} silver draw");
                return (tier, order);
            }).ToList();
        }

        private static void SpawnStack(ThingDef def, int count, IntVec3 cell, Map map)
        {
            Thing thing = ThingMaker.MakeThing(def);
            thing.stackCount = count;
            GenSpawn.Spawn(thing, cell, map);
        }

        /// <summary>Stacks on free cells going east from the spot beside the machine, none of them
        /// touching it.</summary>
        internal static void SpawnNear(PickleContext ctx, ThingDef def, int count)
        {
            Building_GachaMachine machine = Machine(ctx);
            Map map = machine.Map;
            var cell = new IntVec3(NearX, 0, NearZ);
            while (count > 0)
            {
                ctx.Require(cell.InBounds(map), "no room for the silver near the machine");
                if (cell.Standable(map) && !cell.GetThingList(map).Any(t => t is Pawn || t.def.category == ThingCategory.Item)
                    && !cell.AdjacentTo8WayOrInside(machine.Position))
                {
                    int stack = Math.Min(count, def.stackLimit);
                    SpawnStack(def, stack, cell, map);
                    count -= stack;
                }

                cell.x++;
            }
        }

        private static void SpawnWall(IntVec3 cell, Map map)
        {
            Thing wall = ThingMaker.MakeThing(ThingDefOf.Wall, ThingDefOf.Steel);
            wall.SetFactionDirect(Faction.OfPlayer);
            GenSpawn.Spawn(wall, cell, map);
        }

        /// <summary>Every piece on the map, including what pawns carry or hold.</summary>
        private static int SilverOnMap(Map map)
        {
            int total = map.listerThings.ThingsOfDef(ThingDefOf.Silver).Sum(t => t.stackCount);
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                Thing carried = pawn.carryTracker?.CarriedThing;
                if (carried?.def == ThingDefOf.Silver)
                {
                    total += carried.stackCount;
                }

                total += pawn.inventory?.innerContainer.Where(t => t.def == ThingDefOf.Silver).Sum(t => t.stackCount) ?? 0;
            }

            return total;
        }

        internal static void CheckUsedUp(PickleContext ctx, int expected)
        {
            int? noted = TestState.For(ctx).notedSilver;
            ctx.Require(noted.HasValue, "the silver on the map was not noted");
            int used = noted.Value - SilverOnMap(RequireMap(ctx));
            ctx.Assert(used == expected, $"{used} silver was used up, expected {expected}");
        }

        private static List<ArrivedAnimal> Arrivals(PickleContext ctx)
        {
            TestState state = TestState.For(ctx);
            state.Observe(RequireMap(ctx));
            ctx.Require(state.arrivals.Count > 0, "no new animal has come out of the machine");
            return state.arrivals.Values.ToList();
        }

        private static void CheckArrivalCount(PickleContext ctx, int expected)
        {
            TestState state = TestState.For(ctx);
            state.Observe(RequireMap(ctx));
            ctx.Assert(state.arrivals.Count == expected,
                $"{state.arrivals.Count} new animals ({string.Join(", ", state.arrivals.Values.Select(a => a.pawn.def.defName))}), expected {expected}");
        }

        private static string Describe(PickleContext ctx)
        {
            Map map = RequireMap(ctx);
            IEnumerable<string> pawns = map.mapPawns.FreeColonistsSpawned.Where(p => !p.Drafted)
                .Select(p => $"{p.LabelShort} at {p.Position} doing {p.CurJobDef?.defName}");
            IEnumerable<string> silver = map.listerThings.ThingsOfDef(ThingDefOf.Silver).Select(t => $"{t.stackCount} at {t.Position}");
            return $"Colonists: {string.Join("; ", pawns)}. Silver: {string.Join("; ", silver)}. Animals seen: {TestState.For(ctx).arrivals.Count}.";
        }
    }
}
