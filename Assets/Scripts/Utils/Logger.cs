using UnityEngine;

namespace CloudBasedPetShelter.Utils
{
    public static class Logger
    {
        public static void Log(string tag, string message)
        {
            Debug.Log($"[{tag}] {message}");
        }

        public static void LogWarning(string tag, string message)
        {
            Debug.LogWarning($"[{tag}] {message}");
        }

        public static void LogError(string tag, string message)
        {
            Debug.LogError($"[{tag}] {message}");
        }

        public static void LogFormat(string tag, string format, params object[] args)
        {
            Debug.LogFormat($"[{tag}] {format}", args);
        }
    }
}
