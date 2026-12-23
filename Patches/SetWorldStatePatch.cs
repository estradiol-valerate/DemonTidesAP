using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz;
using Il2CppFabraz.CharacterController;
using Il2CppFabraz.SaveData;
using Il2CppFabraz.UI;
using MelonLoader;
using UnityEngine;

namespace DemonTidesAP.Patches;

[HarmonyPatch(typeof(SaveData), "SetWorldState")]
public static class SetWorldStatePatch
{
    public static void Postfix(SaveData __instance, string id)
    {
        if(Core.Debug) Core.Logger.Msg($"World state ID: {id}");

        string check_name;
        switch (id)
        {
            case "3fb3080e-e7a1-46c1-bf8c-008dd12cb5af":
                check_name = "Jester";
                break;
            case "d849947e-8d08-47c4-875f-2c5f181b2005":
                check_name = "Tridentarius";
                break;
            case "f8d84de9-b4fd-4946-ac04-d2f518a8e789":
                check_name = "Roc";
                break;
            case "645c9bb6-323c-4ffa-9f37-12169d4f50ce":
                check_name = "Ragnar";
                Core.session.SetGoalAchieved();
                return;
            default:
                check_name = "test failed";
                break;
        }
        if (Core.Debug) Core.Logger.Msg($"Boss Fight: {check_name}");

        Core.LocationDetected(check_name);
    }
}
