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

        public const int MinPrice = 0;
        public const int MaxPrice = 100000;

        /// <summary>In cells.</summary>
        public const int LandingSearchRadius = 30;

        /// <summary>Wait after a blocked or failed draw.</summary>
        public const int RetryDelayTicks = 600;
    }
}
