using HarmonyLib;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch]
internal class GamePatches
{
    [HarmonyPatch(typeof(BaseGameManager), "Initialize")]
    [HarmonyPostfix]
    internal static void Initialize(BaseGameManager __instance)
    {
        GameObject gameObject = new GameObject("AudioReverb");
        AudioReverbZone audioReverbZone = gameObject.AddComponent<AudioReverbZone>();
        audioReverbZone.minDistance = 9999f;
        audioReverbZone.maxDistance = 9999f;
        audioReverbZone.reverbPreset = AudioReverbPreset.User;
        audioReverbZone.decayTime = 8f;
    }

    [HarmonyPatch(typeof(MainGameManager), "CreateHappyBaldi")]
    [HarmonyPrefix]
    internal static bool Start(MainGameManager __instance)
    {
        Singleton<BaseGameManager>.Instance.BeginSpoopMode();
        return false;
    }

    [HarmonyPatch(typeof(MainGameManager), "BeginPlay")]
    [HarmonyPostfix]
    internal static void StartAmbience()
    {
        Singleton<MusicManager>.Instance.QueueFile(EatEoTPlugin.musicBoxSound, loop: true);
    }

    [HarmonyPatch(typeof(Structure_StudentSpawner), "SpawnStudents")]
    [HarmonyPrefix]
    private static bool Prefix(Structure_StudentSpawner __instance, int totalStudents, bool startInLevel)
    {
        return false;
    }

    [HarmonyPatch(typeof(BaldiTV), "Speak")]
    [HarmonyPrefix]
    internal static bool Speak(BaldiTV __instance)
    {
        return false;
    }
}
