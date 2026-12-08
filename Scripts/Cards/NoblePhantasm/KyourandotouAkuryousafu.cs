using Fgo.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards.NoblePhantasm;

public class KyourandotouAkuryousafu() : NobleCardModel(3, CardType.Attack, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<CursePower>(),
        HoverTipFactory.FromPower<DoomPower>(),
        HoverTipFactory.FromPower<DisastrousCursePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Damage(32),
        ModCardVars.Power<CursePower>(3),
        ModCardVars.Power<DoomPower>(24),
        ModCardVars.Power<DisastrousCursePower>(1)
    ];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);

        await PowerCmd.Apply<CursePower>(choiceContext, CombatState!.HittableEnemies,
            DynamicVars[nameof(CursePower)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<DoomPower>(choiceContext, CombatState!.HittableEnemies,
            DynamicVars[nameof(DoomPower)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<DisastrousCursePower>(choiceContext, CombatState!.HittableEnemies,
            DynamicVars[nameof(DisastrousCursePower)].BaseValue, Owner.Creature, this);
    }
}
