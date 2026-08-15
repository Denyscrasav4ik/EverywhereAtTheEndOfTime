using HarmonyLib;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(Ambience), "Initialize")]
internal static class AmbienceInitializePatch
{
    [HarmonyPrefix]
    private static void Prefix(Ambience __instance)
    {
        __instance.minDelay = 10f;
        __instance.maxDelay = 30f;

        SoundObject[] allGameSounds = Resources.FindObjectsOfTypeAll<SoundObject>();

        SoundObject[] ambienceSounds = new SoundObject[allGameSounds.Length];

        for (int i = 0; i < allGameSounds.Length; i++)
        {
            SoundObject clonedSound = ScriptableObject.Instantiate(allGameSounds[i]);

            clonedSound.volumeMultiplier = 0.15f;
            clonedSound.subtitle = false;

            ambienceSounds[i] = clonedSound;
        }

        __instance.sounds = ambienceSounds;
    }
}
