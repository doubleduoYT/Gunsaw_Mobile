using System.Reflection.Emit;
using UnityEngine;
using HarmonyLib;

[HarmonyPatch(typeof(GameManager), "Update")]
internal static class PreventAbomination
{
    private static KeyCode AbominationKey() => MultiplayerSession.IsInLobby ? KeyCode.None : KeyCode.R;

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        bool found = false;

        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldc_I4_S && instruction.OperandIs(114))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(PreventAbomination), nameof(AbominationKey));
                found = true;
            }

            yield return instruction;
        }

        if (!found)
        {
            GunsawMultiplayerPlugin.LogInfo("Failed to patch prevent abomination");
        }
    }

    private static void Postfix(GameManager __instance)
    {
        if (!MultiplayerSession.IsInLobby || PlayerScript.player == null || PlayerScript.player.reformText == null) return;
        PlayerScript.player.reformText.SetActive(false);
    }
}
