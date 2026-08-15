using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(StoreRoomFunction))]
internal class StoreRoomPatches
{
    [HarmonyPatch("Initialize")]
    [HarmonyPostfix]
    private static void EraseStoreItemsInit(StoreRoomFunction __instance)
    {
        SetTagsToGone(__instance);
        HidePickups(__instance);
    }

    [HarmonyPatch("Restock")]
    [HarmonyPostfix]
    private static void EraseRestockedItems(StoreRoomFunction __instance)
    {
        SetTagsToGone(__instance);
        HidePickups(__instance);
    }

    [HarmonyPatch("Open")]
    [HarmonyPostfix]
    private static void EraseJohnny(StoreRoomFunction __instance)
    {
        Transform johnnyBase = (Transform)AccessTools.Field(typeof(StoreRoomFunction), "johnnyBase").GetValue(__instance);
        if (johnnyBase != null)
        {
            johnnyBase.gameObject.SetActive(false);
        }
    }

    [HarmonyPatch("OnPlayerEnter")]
    [HarmonyPostfix]
    private static void HideJohnnyHotspot(StoreRoomFunction __instance)
    {
        Transform johnnyHotspot = (Transform)AccessTools.Field(typeof(StoreRoomFunction), "johnnyHotspot").GetValue(__instance);
        if (johnnyHotspot != null)
        {
            johnnyHotspot.gameObject.SetActive(false);
        }
    }

    private static void SetTagsToGone(StoreRoomFunction instance)
    {
        PriceTag[] tags = (PriceTag[])AccessTools.Field(typeof(StoreRoomFunction), "tag").GetValue(instance);
        if (tags != null)
            foreach (PriceTag t in tags) if (t != null) t.SetText("GONE");

        PriceTag[] stickerTags = (PriceTag[])AccessTools.Field(typeof(StoreRoomFunction), "stickerTag").GetValue(instance);
        if (stickerTags != null)
            foreach (PriceTag t in stickerTags) if (t != null) t.SetText("GONE");

        PriceTag mapTag = (PriceTag)AccessTools.Field(typeof(StoreRoomFunction), "mapTag").GetValue(instance);
        if (mapTag != null)
            mapTag.SetText("GONE");

        PriceTag glueStickTag = (PriceTag)AccessTools.Field(typeof(StoreRoomFunction), "glueStickTag").GetValue(instance);
        if (glueStickTag != null)
            glueStickTag.SetText("GONE");
    }

    private static void HidePickups(StoreRoomFunction instance)
    {
        List<Pickup> pickups = (List<Pickup>)AccessTools.Field(typeof(StoreRoomFunction), "pickups").GetValue(instance);
        if (pickups != null)
            foreach (Pickup p in pickups) if (p != null) p.gameObject.SetActive(false);

        Pickup[] stickerPickups = (Pickup[])AccessTools.Field(typeof(StoreRoomFunction), "stickerPickup").GetValue(instance);
        if (stickerPickups != null)
            foreach (Pickup p in stickerPickups) if (p != null) p.gameObject.SetActive(false);

        Pickup mapPickup = (Pickup)AccessTools.Field(typeof(StoreRoomFunction), "mapPickup").GetValue(instance);
        if (mapPickup != null)
            mapPickup.gameObject.SetActive(false);

        Pickup glueStickPickup = (Pickup)AccessTools.Field(typeof(StoreRoomFunction), "glueStickPickup").GetValue(instance);
        if (glueStickPickup != null)
            glueStickPickup.gameObject.SetActive(false);
    }
}

[HarmonyPatch(typeof(PitstopGameManager))]
internal class PitstopPatches
{
    [HarmonyPatch("PrepareLevelData")]
    [HarmonyPostfix]
    private static void DisableFieldTrip(PitstopGameManager __instance, LevelData data)
    {
        Singleton<CoreGameManager>.Instance.tripAvailable = false;

        FieldInfo currentFieldTripInfo = AccessTools.Field(typeof(PitstopGameManager), "currentFieldTrip");
        FieldTripObject currentFieldTrip = (FieldTripObject)currentFieldTripInfo.GetValue(__instance);

        if (currentFieldTrip != null && data.roomAssetsPlacements != null)
        {
            data.roomAssetsPlacements.Remove(currentFieldTrip.tripHub);
        }
    }

    [HarmonyPatch("Initialize")]
    [HarmonyPostfix]
    private static void ClearItems(PitstopGameManager __instance)
    {
        if (__instance.fieldTripPickups != null)
        {
            foreach (Pickup pickup in __instance.fieldTripPickups)
            {
                if (pickup != null && pickup.gameObject != null)
                {
                    UnityEngine.Object.Destroy(pickup.gameObject);
                }
            }

            __instance.fieldTripPickups.Clear();
        }
    }

    [HarmonyPatch("SendJohnny")]
    [HarmonyPrefix]
    private static bool PreventJohnnyArrival()
    {
        return false;
    }
}
