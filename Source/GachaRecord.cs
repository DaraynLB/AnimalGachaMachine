using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// What the colony remembers about the machine, one per game and saved with it. The game adds it
    /// by itself, also to a save made before this version, which then starts at zero.
    /// </summary>
    public class GachaRecord : GameComponent
    {
        private int totalPulls;
        private int pullsSinceToken;
        private bool warningShown;

        public GachaRecord(Game game)
        {
        }

        /// <summary>The running game's record, or null when no game is running.</summary>
        public static GachaRecord Current => Verse.Current.Game?.GetComponent<GachaRecord>();

        public int TotalPulls => totalPulls;

        public int PullsSinceToken => pullsSinceToken;

        /// <summary>True once the warning pop-up has opened in this colony.</summary>
        public bool WarningShown
        {
            get => warningShown;
            set => warningShown = value;
        }

        /// <summary>Counts one successful draw. A dropped token starts the second count again.</summary>
        public void CountPull(bool droppedToken)
        {
            totalPulls++;
            pullsSinceToken = droppedToken ? 0 : pullsSinceToken + 1;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref totalPulls, "totalPulls");
            Scribe_Values.Look(ref pullsSinceToken, "pullsSinceToken");
            Scribe_Values.Look(ref warningShown, "warningShown");
        }
    }
}
