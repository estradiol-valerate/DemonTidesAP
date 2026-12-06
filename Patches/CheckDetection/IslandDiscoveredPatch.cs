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
public static class IslandDiscoveredPatch
{
    static void Postfix(SaveData __instance, string id)
    {
        Core.Logger.Msg($"id detected: {id}");
        if (!IslandLockingHelper.IDstoNames.ContainsKey(id)) return;

        string check_name = $"{IslandLockingHelper.IDstoNames[id]} Discovered";
        Core.LocationDetected(check_name);
    }
}
