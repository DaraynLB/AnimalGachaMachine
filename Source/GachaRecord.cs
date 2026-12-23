using System;
using System.Collections.Generic;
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

        // Not saved: a save made within that one second only loses a replacement.
        private readonly List<WatchedPrize> watched = new List<WatchedPrize>();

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

        internal void Watch(WatchedPrize prize)
        {
            prize.watchUntilTick = Find.TickManager.TicksGame + GachaDefaults.VanishWatchTicks;
            watched.Add(prize);
        }

        public override void GameComponentTick()
        {
            if (watched.Count == 0)
            {
                return;
            }

            // Taken off the list before they are handled: a replacement adds to the list, and an
            // error must not come back every tick.
            List<WatchedPrize> vanished = null;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < watched.Count; i++)
            {
                WatchedPrize prize = watched[i];
                Pawn animal = prize.animal;
                if (animal.Spawned)
                {
                    prize.cell = animal.Position;
                    prize.map = animal.Map;
                }

                // Only gone without dying counts; carried or otherwise off the map doesn't.
                bool gone = animal.Destroyed && !animal.Dead;
                if (gone)
                {
                    (vanished ??= new List<WatchedPrize>()).Add(prize);
                }

                if (gone || animal.Dead || now >= prize.watchUntilTick)
                {
                    watched.RemoveAt(i--);
                }
            }

            if (vanished == null)
            {
                return;
            }

            // All of them first, so no replacement is a kind that vanished in this same tick.
            foreach (WatchedPrize prize in vanished)
            {
                prize.vanishedKinds.Add(prize.animal.def);
            }

            foreach (WatchedPrize prize in vanished)
            {
                try
                {
                    GachaDraw.Replace(prize);
                }
                catch (Exception ex)
                {
                    Log.Error($"[Animal Gacha Machine] Could not make up for a vanished {prize.animal.def.defName}: {ex}");
                }
            }
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref totalPulls, "totalPulls");
            Scribe_Values.Look(ref pullsSinceToken, "pullsSinceToken");
            Scribe_Values.Look(ref warningShown, "warningShown");
        }
    }
}
