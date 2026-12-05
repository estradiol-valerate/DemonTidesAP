using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Il2CppFabraz.Cutscenes;
using System.Text.RegularExpressions;

namespace DemonTidesAP.Patches.CheckDetection;

[HarmonyPatch(typeof(Cutscene), "TriggerCutsceneInternal")]
public static class MemoryCheckDetection
{
    static void Postfix(Cutscene __instance)
    {
        Core.Logger.Msg("Im here");
        if(!Regex.IsMatch(__instance.name, "^Cutscene_RagnarFlashback.$")) return;
        Core.Logger.Msg("Im here2");

        char num = __instance.name[__instance.name.Length - 1];
        string check_name = "";
        switch (num)
        {
            case '1':
                check_name = "Lokitana Memory";
                break;

            case '2':
                check_name = "Shiverbeak Memory";
                break;

            case '3':
                check_name = "Thunitar Memory";
                break;

            default:
                check_name = "Memory Check Test Failed";
                break;

        }

        Core.LocationDetected(check_name);
    }
}
