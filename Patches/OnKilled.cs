using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz.CharacterController;

namespace DemonTidesAP.Patches;

[HarmonyPatch(typeof(BeebzCharacterController), "OnHealthFullyDepleted")]
public static class OnKilled
{
    static void Postfix(ref BeebzCharacterController __instance)
    {
        if(Core.Debug) Core.Logger.Msg("Death Detected");
        Core.SendDeathLink();
        Core.deathLinkRecieved = false;
    }
}