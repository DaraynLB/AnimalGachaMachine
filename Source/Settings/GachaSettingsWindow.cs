using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// Draws the mod options. A typed number goes to its setter only when the field is left or the
    /// window closes, so the setter's limits don't change it halfway through typing.
    /// </summary>
    public static class GachaSettingsWindow
    {
        private const float RowHeight = 30f;
        private const float RowGap = 4f;
        private const float NameWidth = 160f;
        private const float FieldWidth = 140f;
        private const float ColumnGap = 20f;
        private const float SliderWidth = 320f;
        private const float ResetWidth = 200f;
        private const float Margin = 18f;

        // Nine digits always fit in an int.
        private const int MaxDigits = 9;

        private const string FieldPrefix = "AGM_Field_";

        // The Animals tab: its controls, then the columns of one row.
        private const float ScrollBarWidth = 16f;
        private const float ButtonWidth = 140f;
        private const float SourceWidth = 260f;
        private const float AnimalRowHeight = 30f;
        private const float BoxSize = 24f;
        private const float IconSize = 28f;
        private const float AnimalNameWidth = 180f;
        private const float ValueWidth = 70f;
        private const float TierButtonWidth = 150f;
        private const float MovedWidth = 100f;
        private const float CellGap = 6f;

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));

        private enum Tab
        {
            Tiers,
            Animals
        }

        private static Tab tab;

        // What the animal list shows. A null source means all of them.
        private static string sourceFilter;
        private static string sourceFilterLabel;
        private static string search = "";
        private static Vector2 scrollPosition;

        // The filtered list, and what it was made from.
        private static readonly List<PoolEntry> rows = new List<PoolEntry>();
        private static int rowsVersion = -1;
        private static string rowsSource;
        private static string rowsSearch;

        // The one field being typed in, what it says, and where the number goes.
        private static string editingField;
        private static string editingText;
        private static Action<GachaSettings, int> editingCommit;

        public static void Draw(Rect inRect, GachaSettings settings)
        {
            Rect body = inRect;
            body.yMin += TabDrawer.TabHeight;
            Widgets.DrawMenuSection(body);

            var tabs = new List<TabRecord>
            {
                new TabRecord("AGM_Tab_Tiers".Translate(), () => Show(Tab.Tiers, settings), tab == Tab.Tiers),
                new TabRecord("AGM_Tab_Animals".Translate(), () => Show(Tab.Animals, settings), tab == Tab.Animals)
            };
            TabDrawer.DrawTabs(body, tabs);

            if (tab == Tab.Animals)
            {
                DrawAnimalsTab(body.ContractedBy(Margin), settings);
            }
            else
            {
                DrawTiersTab(body.ContractedBy(Margin), settings);
            }
        }

        private static void Show(Tab next, GachaSettings settings)
        {
            // A number still being typed would otherwise be left behind with its tab.
            FinishEditing(settings);
            tab = next;
        }

        /// <summary>Takes a number still being typed. Called before the options are written.</summary>
        public static void FinishEditing(GachaSettings settings)
        {
            if (editingField == null)
            {
                return;
            }

            if (int.TryParse(editingText, out int value))
            {
                editingCommit(settings, value);
                AnimalGachaMachineMod.ApplySettings();
            }

            StopEditing();
        }

        private static void DrawTiersTab(Rect rect, GachaSettings settings)
        {
            float y = rect.y;
            float priceX = rect.x + NameWidth;
            float startX = priceX + FieldWidth + ColumnGap;
            float secondX = startX + FieldWidth + ColumnGap;
            float countX = secondX + FieldWidth + ColumnGap;

            Text.Anchor = TextAnchor.LowerLeft;
            Widgets.Label(new Rect(priceX, y, FieldWidth, RowHeight), "AGM_Option_Price".Translate());
            Widgets.Label(new Rect(startX, y, FieldWidth, RowHeight), "AGM_Option_Start".Translate());
            Widgets.Label(new Rect(secondX, y, FieldWidth, RowHeight), "AGM_Option_BogoChance".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            y += RowHeight + RowGap;

            foreach (GachaTier tier in Tiers)
            {
                Label(new Rect(rect.x, y, NameWidth, RowHeight), tier.Label());

                NumberField(new Rect(priceX, y, FieldWidth, RowHeight), "price" + tier, settings.PriceOf(tier), settings,
                    (s, value) => s.SetPrice(tier, value));

                var startRect = new Rect(startX, y, FieldWidth, RowHeight);
                switch (tier)
                {
                    case GachaTier.Silver:
                        NumberField(startRect, "start" + tier, settings.SilverStart, settings, (s, value) => s.SilverStart = value);
                        break;
                    case GachaTier.Gold:
                        NumberField(startRect, "start" + tier, settings.GoldStart, settings, (s, value) => s.GoldStart = value);
                        break;
                    case GachaTier.Platinum:
                        NumberField(startRect, "start" + tier, settings.PlatinumStart, settings, (s, value) => s.PlatinumStart = value);
                        break;
                    default:
                        Label(startRect, "0");
                        break;
                }

                // Shown and typed in whole percents; an untouched chance isn't written back.
                NumberField(new Rect(secondX, y, FieldWidth, RowHeight), "second" + tier,
                    Mathf.RoundToInt(settings.BogoChanceOf(tier) * 100f), settings,
                    (s, value) => s.SetBogoChance(tier, value / 100f));

                Label(new Rect(countX, y, rect.xMax - countX, RowHeight), "AGM_Option_Included".Translate(AnimalPool.Included(tier).Count));
                y += RowHeight + RowGap;
            }

            // FR-031: always shown, under the Platinum row. Then FR-038's note about values.
            Note(rect, ref y, "AGM_Option_PlatinumNote".Translate());
            Note(rect, ref y, "AGM_Option_UsualValueNote".Translate());
            y += ColumnGap;

            settings.TokenChance = ChanceRow(rect, ref y, "AGM_Option_TokenChance".Translate(), settings.TokenChance);
            ArrivalRow(rect, ref y, settings);
            y += ColumnGap;

            if (Widgets.ButtonText(new Rect(rect.x, y, ResetWidth, RowHeight), "AGM_Option_Reset".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("AGM_Option_ResetConfirm".Translate(), () =>
                {
                    StopEditing();
                    settings.ResetToDefaults();
                    AnimalGachaMachineMod.ApplySettings();
                }, true));
            }
        }

        /// <summary>The choice of how animals arrive, with the chances under it when it uses them.</summary>
        private static void ArrivalRow(Rect rect, ref float y, GachaSettings settings)
        {
            Label(new Rect(rect.x, y, NameWidth, RowHeight), "AGM_Option_Arrival".Translate());
            if (Widgets.ButtonText(new Rect(rect.x + NameWidth, y, SliderWidth, RowHeight), ArrivalName(settings.ArrivalMode)))
            {
                var options = new List<FloatMenuOption>();
                foreach (ArrivalMode mode in (ArrivalMode[])Enum.GetValues(typeof(ArrivalMode)))
                {
                    options.Add(new FloatMenuOption(ArrivalName(mode), () => settings.ArrivalMode = mode));
                }

                Find.WindowStack.Add(new FloatMenu(options));
            }

            y += RowHeight + RowGap;
            if (settings.ArrivalMode == ArrivalMode.Chance)
            {
                float[] chances = GachaDefaults.ArrivalChances;
                Note(rect, ref y, "AGM_Option_ArrivalChances".Translate(
                    chances[0].ToStringPercent(), chances[1].ToStringPercent(),
                    chances[2].ToStringPercent(), chances[3].ToStringPercent()));
            }
        }

        private static string ArrivalName(ArrivalMode mode) => ("AGM_ArrivalMode_" + mode).Translate();

        /// <summary>A small grey line or two across the tab.</summary>
        private static void Note(Rect rect, ref float y, string text)
        {
            Text.Font = GameFont.Tiny;
            float height = Text.CalcHeight(text, rect.width);
            GUI.color = Color.gray;
            Widgets.Label(new Rect(rect.x, y, rect.width, height), text);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            y += height;
        }

        private static void DrawAnimalsTab(Rect rect, GachaSettings settings)
        {
            // Applied after drawing: it rebuilds the pool the list is drawn from.
            Action change = null;

            float y = rect.y;
            float x = rect.x;
            Label(new Rect(x, y, NameWidth, RowHeight), "AGM_Option_Source".Translate());
            x += NameWidth;
            if (Widgets.ButtonText(new Rect(x, y, SourceWidth, RowHeight), SourceName()))
            {
                Find.WindowStack.Add(new FloatMenu(SourceOptions()));
            }

            x += SourceWidth + ColumnGap;
            string source = sourceFilter;
            if (Button(new Rect(x, y, ButtonWidth, RowHeight), "AGM_Option_IncludeAll".Translate(), source != null))
            {
                change = () => settings.SetSourceIncluded(source, true);
            }

            x += ButtonWidth + CellGap;
            if (Button(new Rect(x, y, ButtonWidth, RowHeight), "AGM_Option_ExcludeAll".Translate(), source != null))
            {
                change = () => settings.SetSourceIncluded(source, false);
            }

            y += RowHeight + RowGap;
            Label(new Rect(rect.x, y, NameWidth, RowHeight), "AGM_Option_Search".Translate());
            search = Widgets.TextField(new Rect(rect.x + NameWidth, y, SourceWidth, RowHeight), search);
            y += RowHeight + ColumnGap / 2f;

            RefreshRows();
            var outRect = new Rect(rect.x, y, rect.width, rect.yMax - y);
            var viewRect = new Rect(0f, 0f, outRect.width - ScrollBarWidth, rows.Count * AnimalRowHeight);
            Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);

            // Only the rows in sight are drawn, so hundreds of animals cost no more than a screenful.
            int first = Mathf.Max(0, Mathf.FloorToInt(scrollPosition.y / AnimalRowHeight));
            int end = Mathf.Min(rows.Count, Mathf.CeilToInt((scrollPosition.y + outRect.height) / AnimalRowHeight));
            for (int i = first; i < end; i++)
            {
                var row = new Rect(0f, i * AnimalRowHeight, viewRect.width, AnimalRowHeight);
                if (i % 2 == 1)
                {
                    Widgets.DrawLightHighlight(row);
                }

                AnimalRow(row, rows[i], settings, ref change);
            }

            Widgets.EndScrollView();

            if (change != null)
            {
                change();
                AnimalGachaMachineMod.ApplySettings();
            }
        }

        private static void AnimalRow(Rect row, PoolEntry animal, GachaSettings settings, ref Action change)
        {
            Widgets.DrawHighlightIfMouseover(row);
            float x = row.x + CellGap;

            bool ticked = animal.included;
            Widgets.Checkbox(x, row.y + (row.height - BoxSize) / 2f, ref ticked, BoxSize);
            if (ticked != animal.included)
            {
                change = () => settings.SetIncluded(animal, ticked);
            }

            x += BoxSize + CellGap;
            Widgets.ThingIcon(new Rect(x, row.y + (row.height - IconSize) / 2f, IconSize, IconSize), animal.race);
            x += IconSize + CellGap;

            Cell(new Rect(x, row.y, AnimalNameWidth, row.height), animal.race.LabelCap);
            x += AnimalNameWidth + CellGap;
            Cell(new Rect(x, row.y, ValueWidth, row.height), animal.marketValue.ToStringMoney());
            x += ValueWidth + CellGap;

            string tier = animal.movedByHand
                ? animal.tier.Label()
                : "AGM_Option_AutoTier".Translate(animal.tier.Label()).ToString();
            if (Widgets.ButtonText(new Rect(x, row.y + 2f, TierButtonWidth, row.height - 4f), tier))
            {
                Find.WindowStack.Add(new FloatMenu(TierOptions(animal, settings)));
            }

            x += TierButtonWidth + CellGap;
            if (animal.movedByHand)
            {
                Cell(new Rect(x, row.y, MovedWidth, row.height), "AGM_Option_Moved".Translate());
            }

            x += MovedWidth + CellGap;
            // The reason reads "left out: ...", so it goes once the animal is ticked on.
            if (animal.specialReasonKey != null && !animal.included)
            {
                Text.Font = GameFont.Tiny;
                GUI.color = Color.gray;
                Cell(new Rect(x, row.y, row.xMax - x, row.height), animal.specialReasonKey.Translate());
                GUI.color = Color.white;
                Text.Font = GameFont.Small;
            }
        }

        /// <summary>One line of a row; text too long for its column is cut short and shown on hover.</summary>
        private static void Cell(Rect rect, string text)
        {
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(rect, text.Truncate(rect.width));
            Text.Anchor = TextAnchor.UpperLeft;
            if (Text.CalcSize(text).x > rect.width)
            {
                TooltipHandler.TipRegion(rect, text);
            }
        }

        private static bool Button(Rect rect, string label, bool enabled)
        {
            GUI.color = enabled ? Color.white : Color.gray;
            bool clicked = Widgets.ButtonText(rect, label, active: enabled);
            GUI.color = Color.white;
            return clicked && enabled;
        }

        private static string SourceName()
        {
            return sourceFilter != null ? sourceFilterLabel : "AGM_Option_AllSources".Translate().ToString();
        }

        /// <summary>All sources, then every one that has an animal, in the pool's order.</summary>
        private static List<FloatMenuOption> SourceOptions()
        {
            var options = new List<FloatMenuOption>
            {
                new FloatMenuOption("AGM_Option_AllSources".Translate(), () => sourceFilter = null)
            };
            foreach ((string id, string label) in AnimalPool.All.Select(e => (e.sourceId, e.sourceLabel)).Distinct())
            {
                options.Add(new FloatMenuOption(label, () =>
                {
                    sourceFilter = id;
                    sourceFilterLabel = label;
                }));
            }

            return options;
        }

        private static List<FloatMenuOption> TierOptions(PoolEntry animal, GachaSettings settings)
        {
            var options = new List<FloatMenuOption>
            {
                new FloatMenuOption("AGM_Option_Auto".Translate(), () =>
                {
                    settings.MoveToAuto(animal);
                    AnimalGachaMachineMod.ApplySettings();
                })
            };
            foreach (GachaTier tier in Tiers)
            {
                options.Add(new FloatMenuOption(tier.Label(), () =>
                {
                    settings.MoveToTier(animal, tier);
                    AnimalGachaMachineMod.ApplySettings();
                }));
            }

            return options;
        }

        /// <summary>Filters again when the pool, the source or the search has changed.</summary>
        private static void RefreshRows()
        {
            bool filterChanged = rowsSource != sourceFilter || rowsSearch != search;
            if (!filterChanged && rowsVersion == AnimalPool.Version)
            {
                return;
            }

            if (filterChanged)
            {
                scrollPosition = Vector2.zero;
            }

            rowsVersion = AnimalPool.Version;
            rowsSource = sourceFilter;
            rowsSearch = search;
            string wanted = search.Trim();
            rows.Clear();
            rows.AddRange(AnimalPool.All.Where(e =>
                (sourceFilter == null || e.sourceId == sourceFilter)
                && (e.race.label ?? e.race.defName).IndexOf(wanted, StringComparison.CurrentCultureIgnoreCase) >= 0));
        }

        private static void Label(Rect rect, string text)
        {
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(rect, text);
            Text.Anchor = TextAnchor.UpperLeft;
        }

        private static void NumberField(Rect rect, string key, int value, GachaSettings settings, Action<GachaSettings, int> commit)
        {
            string name = FieldPrefix + key;
            bool editing = editingField == name;
            string shown = editing ? editingText : value.ToString();

            GUI.SetNextControlName(name);
            string typed = Widgets.TextField(rect, shown);
            if (typed != shown)
            {
                // Another field may still be waiting; take its number first.
                if (!editing)
                {
                    FinishEditing(settings);
                }

                editingField = name;
                editingText = new string(typed.Where(char.IsDigit).Take(MaxDigits).ToArray());
                editingCommit = commit;
                return;
            }

            if (!editing)
            {
                return;
            }

            bool focused = GUI.GetNameOfFocusedControl() == name;
            bool clickedAway = Event.current.rawType == EventType.MouseDown && !Mouse.IsOver(rect);
            if (!focused || clickedAway)
            {
                FinishEditing(settings);
                if (focused)
                {
                    GUI.FocusControl(null);
                }
            }
        }

        private static void StopEditing()
        {
            editingField = null;
            editingText = null;
            editingCommit = null;
        }

        /// <summary>A slider in whole percents. An untouched chance is returned exactly as it was.</summary>
        private static float ChanceRow(Rect rect, ref float y, string label, float chance)
        {
            Label(new Rect(rect.x, y, NameWidth, RowHeight), label);
            float percent = chance * 100f;
            float picked = Widgets.HorizontalSlider(new Rect(rect.x + NameWidth, y + 8f, SliderWidth, RowHeight - 8f), percent, 0f, 100f);
            float result = Mathf.Approximately(picked, percent) ? chance : Mathf.Round(picked) / 100f;
            Label(new Rect(rect.x + NameWidth + SliderWidth + ColumnGap, y, FieldWidth, RowHeight), result.ToStringPercent());
            y += RowHeight + RowGap;
            return result;
        }
    }
}
