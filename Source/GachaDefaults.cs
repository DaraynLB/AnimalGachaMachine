namespace AnimalGachaMachine
{
    /// <summary>The only place for default numbers.</summary>
    public static class GachaDefaults
    {
        /// <summary>Silver per draw, indexed by <see cref="GachaTier"/>. Copy it; never write to it.</summary>
        public static readonly int[] Prices = { 75, 200, 450, 1500 };

        // Market value where each tier starts.
        public const int SilverStart = 150;
        public const int GoldStart = 300;
        public const int PlatinumStart = 1000;

        public const float BogoChance = 0.10f;
        public const float TokenChance = 0.01f;

        public const int MinPrice = 0;
        public const int MaxPrice = 100000;

        /// <summary>In cells.</summary>
        public const int LandingSearchRadius = 30;

        /// <summary>Wait after a blocked or failed draw.</summary>
        public const int RetryDelayTicks = 600;
    }
}
