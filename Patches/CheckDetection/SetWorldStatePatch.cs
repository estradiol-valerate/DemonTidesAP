using Archipelago.MultiClient.Net.Models;
using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz;
using Il2CppFabraz.SaveData;
using Il2CppFabraz.UI;
using Il2CppRotaryHeart.Lib.SerializableDictionary;
using MelonLoader;
using UnityEngine;

namespace DemonTidesAP.Patches.CheckDetection;

[HarmonyPatch(typeof(SaveData), "SetWorldState")]
public static class SetWorldStatePatch
{
    static bool Prefix(SaveData __instance, string id)
    {
        string[] boss_unlock_ids =
        {
            "2773652e-19f8-4f80-8d32-218614bf4fce",
            "Region_FrigidPeaks_85fc6df5-36f4-4628-a6cb-084c958906d3",
            "Region_FrigidPeaks_48b34028-ef31-4927-a98c-7e006ee5ffe8",
            "Region_FrigidPeaks_c8ec375c-fbaa-4db4-89cb-a1fe116a3c4d",
            "4ad6679e-6327-4fc0-b018-473648c7314c"
        };

        if (Core.Debug) Core.Logger.Msg($"id detected: {id}");
        if (IslandLockingHelper.IDstoNames.ContainsKey(id))
        {
            string check_name = $"{IslandLockingHelper.IDstoNames[id]} Discovered";
            Core.LocationDetected(check_name);
        }

        if (BossUnlockCheckHelper.IDsToNames.ContainsKey(id) && !Core.ActivatingBoss)
        {
            string check_name = $"{BossUnlockCheckHelper.IDsToNames[id]}";
            Core.LocationDetected(check_name);
        }

        if (!Core.ActivatingBoss && (!(((!Core.Connected && !Core.Debug)) || !boss_unlock_ids.Contains(id)))) return false;
        return true;
    }
}
