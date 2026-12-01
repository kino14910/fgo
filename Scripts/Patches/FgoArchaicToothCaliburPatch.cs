using Fgo.Scripts.Cards.NoblePhantasm;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib.Patching.Models;

namespace Fgo.Scripts.Patches;

/// <summary>
///     局中获得古老之牙时，牌组和 NobleDeck 里已存在的「必胜黄金之剑」也要把强化写进 BaseValue。
///     新创建的卡由 Calibur.AfterCreated 处理；读档由 Entry.OnRunLoaded 重放。
/// </summary>
public sealed class FgoArchaicToothCaliburPatch : IPatchMethod
{
    public static string PatchId => "fgo.archaic_tooth.calibur_base_value";

    public static string Description => "Apply Archaic Tooth Calibur bonus to cards already in the deck";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return
        [
            PatchTarget.Method<ArchaicTooth>(nameof(ArchaicTooth.AfterObtained))
        ];
    }

    [HarmonyPostfix]
    private static void Postfix(ArchaicTooth __instance)
    {
        if (__instance.Owner is not { } player) return;
        Calibur.RefreshPlayerCards(player);
    }
}
