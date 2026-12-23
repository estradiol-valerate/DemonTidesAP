using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz;
using Il2CppFabraz.UI;
using MelonLoader;
using UnityEngine;

namespace DemonTidesAP.Patches;

[HarmonyPatch(typeof(TitleMenu), "InitializeSaveInfo")]
public static class RandomStartingIsland
{
    public static void Prefix(ref RewardMenu __instance)
    {
        if (Core.RandomStartingIslandEnabled)
        {
            Core.saveDataManager.defaultSaveData.CurrentIsland = IslandLockingHelper.NamesToIDs[Core.RandomStartingIslandName];
            Core.savingRenabled = false;
        }
    }
}