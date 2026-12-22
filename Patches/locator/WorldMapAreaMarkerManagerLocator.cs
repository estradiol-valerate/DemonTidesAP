using HarmonyLib;
using Il2CppFabraz;
using Il2CppFabraz.UI;

namespace DemonTidesAP.Patches.locator;

[HarmonyPatch(typeof(WorldMapAreaMarkerManager), "Awake")]

public static class WorldMapAreaMarkerManagerLocator
{
    public static bool found = false;

    static void Postfix(WorldMapAreaMarkerManager __instance)
    {
        Core.worldMapAreaMarkerManager = __instance;
    }
}
