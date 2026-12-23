using System.Text;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// A work table; its orders are the only state of its own, and the base class saves them. The
    /// counts it shows belong to the colony (<see cref="GachaRecord"/>).
    /// </summary>
    public class Building_GachaMachine : Building_WorkTable
    {
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (!respawningAfterLoad)
            {
                WarnOnce();
            }
        }

        public override string GetInspectString()
        {
            string own = base.GetInspectString();
            GachaRecord record = GachaRecord.Current;
            if (record == null)
            {
                return own;
            }

            var text = new StringBuilder(own?.TrimEnd() ?? string.Empty);
            text.AppendLineIfNotEmpty();
            text.AppendLine("AGM_Panel_Pulls".Translate(record.TotalPulls));
            text.Append("AGM_Panel_SinceToken".Translate(record.PullsSinceToken));
            return text.ToString();
        }

        /// <summary>The warning pop-up, when the colony's first machine is finished.</summary>
        private void WarnOnce()
        {
            GachaRecord record = GachaRecord.Current;
            if (record == null || record.WarningShown || Faction != Faction.OfPlayer || Current.ProgramState != ProgramState.Playing)
            {
                return;
            }

            record.WarningShown = true;
            Find.WindowStack.Add(new Dialog_MessageBox("AGM_Warning_Text".Translate(), title: "AGM_Warning_Title".Translate()));
        }
    }
}
