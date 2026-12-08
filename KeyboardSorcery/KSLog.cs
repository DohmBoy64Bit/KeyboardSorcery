using UnityEngine;

namespace KeyboardSorcery
{
    internal static class KSLog
    {
        public static void Info(string message)
        {
            if (KeyboardSorceryOptions.DebugLogging)
            {
                Debug.Log(message);
            }
        }

        public static void Warn(string message)
        {
            Debug.LogWarning(message);
        }

        public static void Error(string message)
        {
            Debug.LogError(message);
        }
    }
}
