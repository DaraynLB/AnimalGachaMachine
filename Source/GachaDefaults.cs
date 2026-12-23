namespace AnimalGachaMachine
{
    /// <summary>The only place for default numbers.</summary>
    public static class GachaDefaults
    {
        /// <summary>Silver per draw, indexed by <see cref="GachaTier"/>. Copy it; never write to it.</summary>
        public static readonly int[] Prices = { 100, 1000, 2500, 4500 };

        // Market value where each tier starts.
        public const int SilverStart = 150;
        public const int GoldStart = 300;
        public const int PlatinumStart = 1000;

        /// <summary>Chance of a second animal, indexed by <see cref="GachaTier"/>. Copy it; never write to it.</summary>
        public static readonly float[] BogoChances = { 0.10f, 0.07f, 0.05f, 0.03f };

        public const float TokenChance = 0.01f;

        public const ArrivalMode ArrivalMode = AnimalGachaMachine.ArrivalMode.Neutral;

        /// <summary>
        /// In "chance" mode, the default chance of arriving enraged and, the same again, of arriving stunned,
        /// indexed by <see cref="GachaTier"/>. Never write to it.
        /// </summary>
        public static readonly float[] ArrivalChances = { 0.05f, 0.10f, 0.15f, 0.20f };

        /// <summary>7.77 seconds at normal speed.</summary>
        public const int StunTicks = 466;

        /// <summary>How long a drawn animal is watched in case it vanishes.</summary>
        public const int VanishWatchTicks = 60;

        /// <summary>For one prize.</summary>
        public const int MaxReplacements = 3;

        public const int MinPrice = 0;
        public const int MaxPrice = 100000;

        /// <summary>In cells.</summary>
        public const int LandingSearchRadius = 30;

        /// <summary>Wait after a blocked or failed draw.</summary>
        public const int RetryDelayTicks = 600;
    }
}
