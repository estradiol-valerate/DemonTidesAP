using HarmonyLib;
using Il2CppFabraz;
using Il2CppFabraz.UI;

namespace DemonTidesAP.Patches.locator;

[HarmonyPatch(typeof(GameMenu), "OnEnable")]

public static class GameMenuLocator
{
    public static bool found = false;

    static void Postfix(GameMenu __instance)
    {
        Core.gameMenu = __instance;
    }
}
