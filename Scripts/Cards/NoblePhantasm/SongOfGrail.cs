using Fgo.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards.NoblePhantasm;

/// <summary>
///     白之圣杯啊，咏唱吧: 多人专用宝具。为全体存活友方回复生命并施加毅力。
/// </summary>
public class SongOfGrail() : NobleCardModel(1, CardType.Skill, TargetType.Self)
{
    public override CardMultiplayerConstraint MultiplayerConstraint =>
        CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<GutsPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Heal(6),
        ModCardVars.Power<GutsPower>(6)
    ];

    protected override void OnUpgrade()
    {
        DynamicVars.Heal.UpgradeValueBy(1);
        DynamicVars[nameof(GutsPower)].UpgradeValueBy(3);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var allies = CombatState!.GetTeammatesOf(Owner.Creature)
            .Where(ally => ally is { IsAlive: true })
            .ToList();

        foreach (var ally in allies)
            await CreatureCmd.Heal(ally, DynamicVars.Heal.BaseValue);

        await PowerCmd.Apply<GutsPower>(choiceContext, allies,
            DynamicVars[nameof(GutsPower)].BaseValue, Owner.Creature, this);
    }
}
