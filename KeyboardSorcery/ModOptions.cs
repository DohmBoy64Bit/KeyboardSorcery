using ThunderRoad;

namespace KeyboardSorcery
{
    public static class KeyboardSorceryOptions
    {
        [ModOptionCategory("KeyboardSorcery", 1)]
        [ModOptionOrder(1)]
        [ModOptionFloatValues(30f, 360f, 10f)]
        [ModOption("Turn Speed", "Keyboard turn speed in degrees per second for Q/E.")]
        public static float TurnSpeed { get; set; } = 90f;
    }
}
