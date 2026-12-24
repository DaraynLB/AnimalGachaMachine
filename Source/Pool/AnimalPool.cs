using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>One animal race the machine knows about. Rebuilt, never saved.</summary>
    public class PoolEntry
    {
        public ThingDef race;

        /// <summary>The kind that gets generated.</summary>
        public PawnKindDef kind;

        public string sourceId;
        public string sourceLabel;
        public float marketValue;

        /// <summary>The tier the market value gives.</summary>
        public GachaTier autoTier;

        /// <summary>The tier in use.</summary>
        public GachaTier tier;

        public bool movedByHand;

        /// <summary>Keyed text saying why this animal is a special case, or null.</summary>
        public string specialReasonKey;

        public bool included;
    }

    /// <summary>Every animal loaded in the game, sorted into tiers.</summary>
    public static class AnimalPool
    {
        private const string UnknownSourceId = "unknown";

        // Animals are named in code only for the documented special cases (research R8).
        // This one only makes sense in its own quest.
        private const string QuestOnlyAnimal = "AlphaThrumbo";

        // Bosses of a creature mod that carry no marker to go by.
        private static readonly HashSet<string> UnmarkedBosses = new HashSet<string>
        {
            "IsekaiGrandBeast_Midhir",
            "IsekaiGrandBeast_WhaleOfTheMist",
            "IsekaiGrandBeast_Corcera",
            "IsekaiArchangel_Common",
            "IsekaiValkyrie_Common",
            "IsekaiGoblin_King",
            "IsekaiKobold_Queen"
        };

        // Creatures of a mod that turn on colonists as soon as they appear, with nothing in their
        // data saying so (research R16).
        private static readonly HashSet<string> UnmarkedAttackers = new HashSet<string>
        {
            "AvP_Parasite_Spawn",
            "AvP_Parasite_Lord",
            "AvP_Parasite_Prime"
        };

        // Mods whose creatures all start switched off, by package id (FR-041). One entry per mod.
        public static readonly HashSet<string> OffByDefaultMods = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Poupun.IsekaiCreaturesAddon",
            "hito.isekaimonsteraddon",
            "rh2.faction.void",
            "Sinet.AlienXenomorphs"
        };

        // The ending the game may give a Workshop copy's package id.
        private const string SteamSuffix = "_steam";

        /// <summary>Whether the mod with this package id is on the off-by-default list.</summary>
        public static bool IsOffByDefault(string packageId)
        {
            if (packageId == null)
            {
                return false;
            }

            if (packageId.EndsWith(SteamSuffix, StringComparison.OrdinalIgnoreCase))
            {
                packageId = packageId.Substring(0, packageId.Length - SteamSuffix.Length);
            }

            return OffByDefaultMods.Contains(packageId);
        }

        // Names a mod extension may give its "this is a boss" setting.
        private static readonly string[] BossSettings = { "boss", "isBoss", "worldBoss" };

        private static readonly List<PoolEntry> entries = new List<PoolEntry>();
        private static readonly Dictionary<ThingDef, PoolEntry> byRace = new Dictionary<ThingDef, PoolEntry>();
        private static readonly List<PoolEntry>[] includedByTier =
        {
            new List<PoolEntry>(), new List<PoolEntry>(), new List<PoolEntry>(), new List<PoolEntry>()
        };

        /// <summary>Goes up at every rebuild, so a list made from the old entries knows it is stale.</summary>
        public static int Version { get; private set; }

        /// <summary>All entries: base game first, then DLCs, then mods by name; by label inside a source.</summary>
        public static IReadOnlyList<PoolEntry> All => entries;

        /// <summary>The animals a draw of this tier can give.</summary>
        public static IReadOnlyList<PoolEntry> Included(GachaTier tier) => includedByTier[(int)tier];

        /// <summary>The entry for a race, or null if the race isn't an animal in the pool.</summary>
        public static PoolEntry EntryFor(ThingDef race) => race != null && byRace.TryGetValue(race, out PoolEntry entry) ? entry : null;

        /// <summary>One included animal of the tier, all with the same chance. False if the tier is empty.</summary>
        public static bool TryPick(GachaTier tier, out PoolEntry entry) => includedByTier[(int)tier].TryRandomElement(out entry);

        public static void Rebuild(GachaSettings settings)
        {
            Version++;
            entries.Clear();
            byRace.Clear();
            foreach (List<PoolEntry> list in includedByTier)
            {
                list.Clear();
            }

            Dictionary<ThingDef, PawnKindDef> kinds = KindsByRace();
            var found = new List<(int order, PoolEntry entry)>();
            foreach (KeyValuePair<ThingDef, PawnKindDef> pair in kinds)
            {
                ModContentPack mod = pair.Key.modContentPack;
                PoolEntry entry = MakeEntry(pair.Key, pair.Value, mod, settings);
                int order = mod == null ? 3 : mod.IsCoreMod ? 0 : mod.IsOfficialMod ? 1 : 2;
                found.Add((order, entry));
            }

            foreach ((int _, PoolEntry entry) in found
                .OrderBy(f => f.order)
                .ThenBy(f => f.entry.sourceLabel, StringComparer.OrdinalIgnoreCase)
                .ThenBy(f => f.entry.race.label, StringComparer.OrdinalIgnoreCase))
            {
                entries.Add(entry);
                byRace[entry.race] = entry;
                if (entry.included)
                {
                    includedByTier[(int)entry.tier].Add(entry);
                }
            }
        }

        /// <summary>Every animal race that has a kind: the kind named like the race, otherwise the first.</summary>
        private static Dictionary<ThingDef, PawnKindDef> KindsByRace()
        {
            var kinds = new Dictionary<ThingDef, PawnKindDef>();
            foreach (PawnKindDef kind in DefDatabase<PawnKindDef>.AllDefsListForReading)
            {
                ThingDef race = kind.race;
                if (race?.race == null || !race.race.Animal)
                {
                    continue;
                }

                if (!kinds.ContainsKey(race) || kind.defName == race.defName)
                {
                    kinds[race] = kind;
                }
            }

            return kinds;
        }

        private static PoolEntry MakeEntry(ThingDef race, PawnKindDef kind, ModContentPack mod, GachaSettings settings)
        {
            var entry = new PoolEntry
            {
                race = race,
                kind = kind,
                sourceId = mod?.PackageId ?? UnknownSourceId,
                sourceLabel = SourceLabel(mod),
                marketValue = race.BaseMarketValue,
                specialReasonKey = SpecialReasonKey(race, kind)
            };

            entry.autoTier = TierFor(entry.marketValue, settings);
            entry.movedByHand = settings.TierMoves.TryGetValue(race.defName, out GachaTier moved);
            entry.tier = entry.movedByHand ? moved : entry.autoTier;
            entry.included = settings.IncludeOverrides.TryGetValue(race.defName, out bool included)
                ? included
                : entry.specialReasonKey == null;
            return entry;
        }

        /// <summary>The mod's name; the game's own content is called the base game.</summary>
        private static string SourceLabel(ModContentPack mod)
        {
            if (mod == null)
            {
                return "AGM_UnknownSource".Translate();
            }

            return mod.IsCoreMod ? "AGM_Option_BaseGame".Translate().ToString() : mod.Name;
        }

        /// <summary>A value on a boundary goes up.</summary>
        private static GachaTier TierFor(float value, GachaSettings settings)
        {
            if (value >= settings.PlatinumStart)
            {
                return GachaTier.Platinum;
            }

            if (value >= settings.GoldStart)
            {
                return GachaTier.Gold;
            }

            return value >= settings.SilverStart ? GachaTier.Silver : GachaTier.Bronze;
        }

        private static string SpecialReasonKey(ThingDef race, PawnKindDef kind)
        {
            if (race.race.Dryad)
            {
                return "AGM_Special_Dryad";
            }

            if (kind.isBoss
                || MarkedAsBoss(race.modExtensions)
                || MarkedAsBoss(kind.modExtensions)
                || UnmarkedBosses.Contains(race.defName))
            {
                return "AGM_Special_Boss";
            }

            if (race.defName == QuestOnlyAnimal)
            {
                return "AGM_Special_QuestOnly";
            }

            if (UnmarkedAttackers.Contains(race.defName) || AttacksOnSight(race))
            {
                return "AGM_Special_Attacks";
            }

            if (IsOffByDefault(race.modContentPack?.PackageId))
            {
                return "AGM_Special_ModOffByDefault";
            }

            return HasNoMarketValue(race) ? "AGM_Special_NoValue" : null;
        }

        /// <summary>
        /// No value listed on the race itself, or 0 or less. The game shows a stand-in for an
        /// unlisted value, which other mods can raise, so the shown value can't tell.
        /// </summary>
        private static bool HasNoMarketValue(ThingDef race)
        {
            return !race.StatBaseDefined(StatDefOf.MarketValue)
                || race.statBases.GetStatValueFromList(StatDefOf.MarketValue, 0f) <= 0f;
        }

        /// <summary>
        /// Whether another mod's comp makes the creature attack on sight: at any distance
        /// ("always hostile") or at short range. Read by field name, like the boss settings.
        /// </summary>
        private static bool AttacksOnSight(ThingDef race)
        {
            if (race.comps == null)
            {
                return false;
            }

            foreach (CompProperties comp in race.comps)
            {
                if (comp == null)
                {
                    continue;
                }

                if (Setting(comp, "alwaysHostile") is true)
                {
                    return true;
                }

                object range = Setting(comp, "aggroRangeCells");
                if ((range is int cells && cells > 0) || (range is float distance && distance > 0f))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether another mod's extension has a boss setting that is on. Read by field name, so
        /// no mod has to be referenced.
        /// </summary>
        private static bool MarkedAsBoss(List<DefModExtension> extensions)
        {
            if (extensions == null)
            {
                return false;
            }

            foreach (DefModExtension extension in extensions)
            {
                if (extension == null)
                {
                    continue;
                }

                foreach (string name in BossSettings)
                {
                    if (Setting(extension, name) is true)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>The value of another mod's field, or null if it has none by that name.</summary>
        private static object Setting(object owner, string name)
        {
            try
            {
                FieldInfo field = owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                return field?.GetValue(owner);
            }
            catch (Exception)
            {
                // Another mod's type that can't be read (say, a field of a type that isn't loaded)
                // is not a setting we know, and must not stop the pool from being built.
                return null;
            }
        }
    }
}
