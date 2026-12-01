using Fgo.Scripts.Cards.NoblePhantasm;
using Fgo.Scripts.Character;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib.Patching.Models;

namespace Fgo.Scripts.Patches;

/// <summary>
///     古老牙齿的先古事件选项已经自带超越前后卡牌的预览与卡牌悬停提示，这里只追加一条说明：
///     持有该遗物会强化「必胜黄金之剑」。卡牌名取 ModelDb 的本地化标题，且仅对 FGO 角色显示。
/// </summary>
public sealed class FgoOrobasArchaicToothHoverTipPatch : IPatchMethod
{
    private const string LocTable = "static_hover_tips";

    public static string PatchId => "fgo.orobas.archaic_tooth_hover_tip";

    public static string Description => "Add a Calibur enhancement tip to the Archaic Tooth ancient event option";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return
        [
            PatchTarget.Method<AncientEventModel>(
                "RelicOption",
                typeof(RelicModel),
                typeof(string))
        ];
    }

    [HarmonyPostfix]
    private static void Postfix(AncientEventModel __instance, EventOption __result)
    {
        if (__instance.Owner?.Character is not FgoCharacter) return;
        if (__result.Relic is not ArchaicTooth { AncientCard: not null }) return;

        var description = new LocString(
            LocTable,
            "FGO_STATIC_HOVER_TIPS_ARCHAIC_TOOTH_CALIBUR.description");
        description.Add("Card", ModelDb.Card<Calibur>().Title);

        var tip = new HoverTip(
            new LocString(LocTable, "FGO_STATIC_HOVER_TIPS_ARCHAIC_TOOTH_CALIBUR.title"),
            description);

        __result.HoverTips = __result.HoverTips.Append(tip);

        // 预览卡不带 Owner，也无法通过 CardAdded / AfterCreated 触发；显式写入强化后的 BaseValue。
        var preview = ModelDb.Card<Calibur>().ToMutable();
        Calibur.ApplyArchaicToothBonus(preview, force: true);
        __result.HoverTips = __result.HoverTips.Append(HoverTipFactory.FromCard(preview));
    }
}
