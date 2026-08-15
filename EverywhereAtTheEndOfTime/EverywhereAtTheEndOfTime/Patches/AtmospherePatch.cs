using HarmonyLib;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(EnvironmentController))]
public class AtmospherePatches
{
    [HarmonyPatch("InitializeLighting")]
    [HarmonyPrefix]
    private static void PrefixLighting(EnvironmentController __instance)
    {
        int currentFloor = Singleton<BaseGameManager>.Instance.CurrentLevel + 1;

        float darknessFactor = Mathf.Clamp01(1.0f - (currentFloor * 0.2f));

        __instance.standardDarkLevel = new Color(
            __instance.standardDarkLevel.r * darknessFactor,
            __instance.standardDarkLevel.g * darknessFactor,
            __instance.standardDarkLevel.b * darknessFactor,
            __instance.standardDarkLevel.a
        );
    }

    [HarmonyPatch("BeginPlay")]
    [HarmonyPostfix]
    private static void PostfixBeginPlay(EnvironmentController __instance)
    {
        __instance.FlickerLights(true);
    }
}
