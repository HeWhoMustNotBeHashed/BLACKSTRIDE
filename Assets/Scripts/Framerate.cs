using UnityEngine;

public static class FrameRate
{
    [RuntimeInitializeOnLoadMethod]
    private static void Apply()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}