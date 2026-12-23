using DemonTidesAP.Helpers;
using HarmonyLib;
using Il2CppFabraz.CharacterController;

namespace DemonTidesAP.Patches.Abilities;

[HarmonyPatch(typeof(BeebzCharacterController), "TrySnakeState")]
public static class SnakePatch
{
    static bool Prefix(ref bool __result)
    {
        bool is_snake = (Core.beebzCharacterController.GetCurrentForm() == BeebzCharacterController.FormState.Snake);
        bool in_challenge = Core.beebzCharacterController.challenges.currentChallenge != null;
        if (!(Core.Connected && !is_snake && !SnakeHelper.SnakeUnlocked && !(Core.beebzCharacterController.InWater && !in_challenge)))
            return true;

        __result = false;
        return false;
    }
}