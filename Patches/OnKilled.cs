using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz.CharacterController;

namespace DemonTidesAP.Patches;

[HarmonyPatch(typeof(BeebzCharacterController), "OnHealthFullyDepleted")]
public static class OnKilled
{
    public static DateTime lastDeath = DateTime.MinValue;

    static void Postfix(ref BeebzCharacterController __instance)
    {
        DateTime now = DateTime.Now;

        if (now - lastDeath > TimeSpan.FromSeconds(1))
        {
            Core.SendDeathLink();
            Core.deathLinkRecieved = false;
        }

        lastDeath = now;
    }
}