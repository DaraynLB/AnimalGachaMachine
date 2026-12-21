using Verse;

namespace AnimalGachaMachine
{
    /// <summary>Holds the options. Created before defs are loaded.</summary>
    public class AnimalGachaMachineMod : Mod
    {
        /// <summary>Set by <see cref="Startup"/> once every def is loaded.</summary>
        internal static bool DefsLoaded;

        public static GachaSettings Settings { get; private set; }

        public AnimalGachaMachineMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<GachaSettings>();
        }

        /// <summary>Puts the current options to work. Does nothing before defs are loaded.</summary>
        public static void ApplySettings()
        {
            if (!DefsLoaded)
            {
                return;
            }

            AnimalPool.Rebuild(Settings);
        }
    }
}
