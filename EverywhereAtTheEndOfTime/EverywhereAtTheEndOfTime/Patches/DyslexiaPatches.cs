using HarmonyLib;
using EverywhereAtTheEndOfTime.Extensions;
using TMPro;
using UnityEngine;

namespace EverywhereAtTheEndOfTime;

[HarmonyPatch]
internal class DyslexiaPatches
{
    [HarmonyPatch(typeof(ElevatorScreen), nameof(ElevatorScreen.UpdateFloorDisplay))]
    [HarmonyPostfix]
    public static void ScrambleElevatorFloorText(TMP_Text ___floorText)
    {
        if (___floorText != null && !string.IsNullOrEmpty(___floorText.text))
        {
            ___floorText.text = ___floorText.text.FilterText(localizeText: false);
        }
    }

    [HarmonyPatch(typeof(ElevatorScreen), "Results")]
    [HarmonyPostfix]
    public static void ScrambleElevatorResultsText(BigScreen ___bigScreen)
    {
        if (___bigScreen == null) return;

        ___bigScreen.resultsText.FilterGameObjectText();
        ___bigScreen.timeText.FilterGameObjectText();
        ___bigScreen.pointsText.FilterGameObjectText();
        ___bigScreen.multiplierText.FilterGameObjectText();
        ___bigScreen.totalText.FilterGameObjectText();
        ___bigScreen.gradeText.FilterGameObjectText();
        ___bigScreen.gradeBonusText.FilterGameObjectText();
        ___bigScreen.timeBonusText.FilterGameObjectText();
    }

    [HarmonyPatch(typeof(HudManager), "Update")]
    [HarmonyPrefix]
    public static void ScramblePointText(HudManager __instance)
    {
        if (__instance.ReflectionGetVariable("pointsAnimator") is PointsAnimation pointsAnimation)
        {
            pointsAnimation.totalTmp.text = "???";
            pointsAnimation.totalTmp.color = Color.white;
        }
    }

    [HarmonyPatch(typeof(HudManager), "UpdateNotebookText")]
    [HarmonyPostfix]
    public static void ScrambleNotebookText(HudManager __instance)
    {
        __instance.GetComponentsInChildren<TextMeshProUGUI>()[1].text = "?/?";
    }

    [HarmonyPatch(typeof(ElevatorScreen), "Update")]
    [HarmonyPrefix]
    public static void ScrambleElevatorText(ElevatorScreen __instance)
    {
        if (__instance.ReflectionGetVariable("floorText") is TMP_Text tMP_Text)
        {
            tMP_Text.text = "???";
            tMP_Text.alignment = TextAlignmentOptions.Top;
        }

        if (__instance.ReflectionGetVariable("seedText") is TMP_Text tMP_Text2)
        {
            tMP_Text2.text = tMP_Text2.text.FilterText(localizeText: false);
        }
    }

    [HarmonyPatch(typeof(ElevatorScreen), "UpdateFloorDisplay")]
    [HarmonyPrefix]
    public static bool DementiaElevatorPatchBugFix()
    {
        return false;
    }
}
