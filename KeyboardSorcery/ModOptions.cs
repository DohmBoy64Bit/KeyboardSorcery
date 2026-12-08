using ThunderRoad;

namespace KeyboardSorcery
{
    public static class KeyboardSorceryOptions
    {
        [ModOptionCategory("Keyboard Sorcery", 1)]
        [ModOptionOrder(1)]
        [ModOptionFloatValues(30f, 360f, 10f)]
        [ModOption("Turn Speed", "Keyboard turn speed in degrees per second for Q/E.")]
        public static float TurnSpeed { get; set; } = 90f;

        [ModOptionCategory("Keyboard Sorcery", 1)]
        [ModOptionOrder(2)]
        [ModOption("Debug Logging", "Write KeyboardSorcery debug lines to Player.log.")]
        public static bool DebugLogging { get; set; } = false;

        [ModOptionCategory("Keyboard Sorcery", 1)]
        [ModOptionOrder(3)]
        [ModOption("Projectile Release Assist",
            "Fire projectile and gravity spells forward when the trigger is released with a stationary hand.")]
        public static bool ProjectileReleaseAssist { get; set; } = true;
    }
}
