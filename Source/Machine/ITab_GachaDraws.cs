using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace AnimalGachaMachine
{
    /// <summary>
    /// The orders tab. The vanilla add list can't show an order greyed out with the reason it can't
    /// be placed (a tier with no animals), so the list is filled here; the bills themselves are drawn
    /// by the game.
    /// </summary>
    public class ITab_GachaDraws : ITab_Bills
    {
        // The game's own limit and layout for a bills tab.
        private const int MaxBills = 15;
        private const float PasteSize = 24f;

        private float viewHeight = 1000f;
        private Vector2 scrollPosition;
        private Bill mouseoverBill;

        /// <summary>Another mod has changed the game's Bills tab, so that one is shown instead.</summary>
        private bool useGameTab;

        private Building_GachaMachine Machine => (Building_GachaMachine)SelThing;

        public override void OnOpen()
        {
            base.OnOpen();

            // Asked here and not every frame, because the lookup is slow.
            MethodInfo fill = AccessTools.Method(typeof(ITab_Bills), "FillTab");
            useGameTab = fill != null && Harmony.GetPatchInfo(fill)?.Owners.Count > 0;
        }

        protected override void FillTab()
        {
            if (useGameTab)
            {
                base.FillTab();
                return;
            }

            PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.BillsTab, KnowledgeAmount.FrameDisplayed);
            DoPasteButton(new Rect(size.x - 48f, 3f, PasteSize, PasteSize));
            Rect listing = new Rect(0f, 0f, size.x, size.y).ContractedBy(10f);
            mouseoverBill = Machine.billStack.DoListing(listing, Options, ref scrollPosition, ref viewHeight);
        }

        public override void TabUpdate()
        {
            if (useGameTab)
            {
                base.TabUpdate();
                return;
            }

            if (mouseoverBill != null)
            {
                mouseoverBill.TryDrawIngredientSearchRadiusOnMap(Machine.Position);
                mouseoverBill = null;
            }
        }

        private List<FloatMenuOption> Options()
        {
            Building_GachaMachine machine = Machine;
            var options = new List<FloatMenuOption>();
            List<GachaOrder> orders = GachaOrders.For(machine);
            for (int i = 0; i < orders.Count; i++)
            {
                GachaOrder order = orders[i];
                RecipeDef recipe = order.recipe;
                if (order.disabledReason != null)
                {
                    options.Add(new FloatMenuOption($"{order.label} ({order.disabledReason})", null) { orderInPriority = -recipe.displayPriority });
                    continue;
                }

                int index = i;
                options.Add(new FloatMenuOption(
                    order.label,
                    () => GachaOrders.Add(machine, recipe),
                    shownItemForIcon: recipe.UIIconThing,
                    mouseoverGuiAction: rect => BillUtility.DoBillInfoWindow(index, order.label, rect, recipe),
                    extraPartWidth: 29f,
                    extraPartOnGUI: rect => Widgets.InfoCardButton(rect.x + 5f, rect.y + (rect.height - 24f) / 2f, recipe),
                    orderInPriority: -recipe.displayPriority));
            }

            if (options.Count == 0)
            {
                options.Add(new FloatMenuOption("NoneBrackets".Translate(), null));
            }

            return options;
        }

        private void DoPasteButton(Rect rect)
        {
            Bill copied = BillUtility.Clipboard;
            if (copied == null)
            {
                return;
            }

            Building_GachaMachine machine = Machine;
            bool fits = machine.def.AllRecipes.Contains(copied.recipe) && copied.recipe.AvailableNow && copied.recipe.AvailableOnNow(machine);
            // Pasting is ordering too, so an empty tier refuses it.
            string emptyTier = fits ? GachaOrders.EmptyTierReason(copied.recipe) : null;
            if (fits && emptyTier == null && machine.billStack.Count < MaxBills)
            {
                if (Widgets.ButtonImageFitted(rect, TexButton.Paste, Color.white))
                {
                    Bill bill = copied.Clone();
                    bill.InitializeAfterClone();
                    machine.billStack.AddBill(bill);
                    SoundDefOf.Tick_Low.PlayOneShotOnCamera();
                }

                TooltipHandler.TipRegion(rect, "PasteBillTip".Translate() + ": " + copied.LabelCap);
                return;
            }

            GUI.color = Color.gray;
            Widgets.DrawTextureFitted(rect, TexButton.Paste, 1f);
            GUI.color = Color.white;
            string why = !fits
                ? "ClipboardBillNotAvailableHere".Translate().ToString()
                : "PasteBillTip".Translate() + " (" + (emptyTier ?? "PasteBillTip_LimitReached".Translate().ToString()) + ")";
            TooltipHandler.TipRegion(rect, why + ": " + copied.LabelCap);
        }
    }
}
