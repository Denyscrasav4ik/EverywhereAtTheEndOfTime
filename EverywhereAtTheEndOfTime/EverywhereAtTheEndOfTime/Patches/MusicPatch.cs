using HarmonyLib;

namespace EverywhereAtTheEndOfTime;

[HarmonyPatch(typeof(MusicManager), nameof(MusicManager.PlayMidi), new[] { typeof(string), typeof(bool) })]
public static class MusicPatch
{
    [HarmonyPrefix]
    private static bool Prefix(string song)
    {
        return false;
    }
}
