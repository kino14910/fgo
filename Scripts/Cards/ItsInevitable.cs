using Fgo.Scripts.Fields;
using Fgo.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards;

public class ItsInevitable() : FgoCardModel(0, CardType.Attack,
    CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<ItsInevitablePower>(),
        HoverTipFactory.FromCard<Burn>(),
        FgoFieldId.Burning.ToHoverTip()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Damage(4),
        ModCardVars.Power<ItsInevitablePower>(2)
    ];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars[nameof(ItsInevitablePower)].UpgradeValueBy(3);
        AddKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_fire_burst")
            .SpawningHitVfxOnEachCreature()
            .Execute(choiceContext);
        await PowerCmd.Apply<ItsInevitablePower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(ItsInevitablePower)].BaseValue,
            Owner.Creature, this);
        await FgoField.Add(CombatState, FgoFieldId.Burning, 3);
        await CardPileCmd.Add(CombatState!.CreateCard<Burn>(Owner), PileType.Discard);
    }
}