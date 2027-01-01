using UnityEngine;

public class Logger : MonoBehaviour
{
    public static void Log(object logText)
    {
#if UNITY_ANDROID && UNITY_EDITOR
        Debug.Log(logText);
#elif UNITY_ANDROID && !UNITY_EDITOR
        // Logging disabled in Android builds.
#else
        Debug.Log(logText);
#endif
    }
}
