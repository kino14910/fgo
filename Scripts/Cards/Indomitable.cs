using Fgo.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards;

public class Indomitable() : FgoCardModel(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<IndomitableGutsPower>(),
        HoverTipFactory.FromPower<IndomitablePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Power<IndomitableGutsPower>(5),
        ModCardVars.Power<IndomitablePower>(2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Innate
    ];

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(IndomitableGutsPower)].UpgradeValueBy(8);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<IndomitableGutsPower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(IndomitableGutsPower)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<IndomitablePower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(IndomitablePower)].BaseValue, Owner.Creature, this);
    }
}