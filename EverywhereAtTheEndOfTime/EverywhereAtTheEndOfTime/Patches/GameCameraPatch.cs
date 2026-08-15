using HarmonyLib;
using System.Reflection;
using UnityEngine;
using EverywhereAtTheEndOfTime.ShaderComponents;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(GameCamera), "Awake")]
public static class GameCameraPatch
{
    [HarmonyPostfix]
    public static void Postfix(GameCamera __instance)
    {
        Traverse traverse = Traverse.Create(__instance);

        FieldInfo[] fields = typeof(GameCamera).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (FieldInfo field in fields)
        {
            if (field.FieldType == typeof(Camera))
            {
                Camera cam = traverse.Field(field.Name).GetValue<Camera>();

                if (cam != null && cam.GetComponent<EatEoTCameraComponent>() == null)
                {
                    cam.gameObject.AddComponent<EatEoTCameraComponent>();
                }
            }
        }
    }
}
