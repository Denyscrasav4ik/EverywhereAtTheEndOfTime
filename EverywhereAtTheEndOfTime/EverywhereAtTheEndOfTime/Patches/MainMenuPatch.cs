using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(MainMenu))]
internal static class MainMenuPatch
{
    private static MainMenu menu = default!;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MainMenu), "Start")]
    internal static void Start(MainMenu __instance)
    {
        menu = __instance;

        UpdateMenuTexture();
        UpdateAboutMenuTexts();

        if (__instance.aboutNotif != null)
        {
            __instance.aboutNotif.SetActive(
                PlayerPrefs.GetInt("NotifChecked", 0) != -10
            );
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MainMenu), "UpdateNotif")]
    internal static bool UpdateNotif(MainMenu __instance)
    {
        if (__instance.aboutNotif != null)
        {
            __instance.aboutNotif.SetActive(false);
        }

        PlayerPrefs.SetInt("NotifChecked", -10);
        PlayerPrefs.Save();

        return false;
    }

    internal static void UpdateMenuTexture()
    {
        menu.transform.Find("Image").GetComponent<Image>().sprite =
            EatEoTPlugin.menuSprite;
    }

    internal static void UpdateAboutMenuTexts()
    {
        foreach (var about in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (about.name != "About")
                continue;

            if (about.IsChildOf(menu.transform))
                continue;

            foreach (var tm in about.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tm.name == "DevUpdateTitle")
                {
                    tm.text = "Dev Story";
                }

                if (tm.name == "DevUpdateText")
                {
                    tm.text = "Basically, I stumbled upon the DEMENTIA+ mod, and thought that the concept was kinda cool, but I also thought that the idea could also be turned into a psychological horror game. I don't know whether I succeded, but I hope I did.\nAs for the story of the mod itself, none of the ideas I had made logical sense, so it's up to your interpretation.";
                }
            }
        }
    }
}
