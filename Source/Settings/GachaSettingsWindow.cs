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

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));

        // The one field being typed in, what it says, and where the number goes.
        private static string editingField;
        private static string editingText;
        private static Action<GachaSettings, int> editingCommit;

        public static void Draw(Rect inRect, GachaSettings settings)
        {
            Rect body = inRect;
            body.yMin += TabDrawer.TabHeight;
            Widgets.DrawMenuSection(body);

            var tabs = new List<TabRecord> { new TabRecord("AGM_Tab_Tiers".Translate(), () => { }, true) };
            TabDrawer.DrawTabs(body, tabs);

            DrawTiersTab(body.ContractedBy(Margin), settings);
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
            float countX = startX + FieldWidth + ColumnGap;

            Text.Anchor = TextAnchor.LowerLeft;
            Widgets.Label(new Rect(priceX, y, FieldWidth, RowHeight), "AGM_Option_Price".Translate());
            Widgets.Label(new Rect(startX, y, FieldWidth, RowHeight), "AGM_Option_Start".Translate());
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

                Label(new Rect(countX, y, rect.xMax - countX, RowHeight), "AGM_Option_Included".Translate(AnimalPool.Included(tier).Count));
                y += RowHeight + RowGap;
            }

            // FR-030: always shown, under the Platinum row.
            Text.Font = GameFont.Tiny;
            string note = "AGM_Option_PlatinumNote".Translate();
            float noteHeight = Text.CalcHeight(note, rect.width);
            GUI.color = Color.gray;
            Widgets.Label(new Rect(rect.x, y, rect.width, noteHeight), note);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            y += noteHeight + ColumnGap;

            settings.BogoChance = ChanceRow(rect, ref y, "AGM_Option_BogoChance".Translate(), settings.BogoChance);
            settings.TokenChance = ChanceRow(rect, ref y, "AGM_Option_TokenChance".Translate(), settings.TokenChance);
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
