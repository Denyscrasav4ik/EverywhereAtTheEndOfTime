using HarmonyLib;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(EnvironmentController))]
public class AtmospherePatch
{
    [HarmonyPatch("BeginPlay")]
    [HarmonyPostfix]
    private static void PostfixBeginPlay(EnvironmentController __instance)
    {
        __instance.FlickerLights(true);
    }
}
