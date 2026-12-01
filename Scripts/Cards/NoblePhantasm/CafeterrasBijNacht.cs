using Fgo.Scripts.Fields;
using Fgo.Scripts.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards.NoblePhantasm;

/// <summary>
///     夜间露天咖啡座（Caféterras bij nacht）: 对所有敌人造成伤害，按概率付与〔眩晕〕，
///     并让战场进入〔都市〕。
/// </summary>
/// <remarks>
///     概率走 <c>Owner.RunState.Rng.Niche</c>，与 <see cref="SkeweredPlasmaBlade" /> 同一条通道。
///     OnPlay 处于被复制的游戏动作内，各端按同一随机序列推进，因此不需要额外的跨端同步。
///     <para />
///     〔都市〕是纯占位场地：没有任何回合结算，只计入场地数量（张角）与特定场地的判定（桥之巨人）。
/// </remarks>
public class CafeterrasBijNacht() : NobleCardModel(2, CardType.Attack, TargetType.AllEnemies)
{
    public const int StunChancePercent = 40;

    public const int CityTurns = 3;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        FgoFieldId.City.ToHoverTip(),
        HoverTipFactory.Static(StaticHoverTip.Stun),
        FgoHoverTipFactory.FromForeigner()
    ];

    protected override HashSet<CardTag> CanonicalTags => [FgoTags.Foreigner];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Damage(32),
        ModCardVars.Int("StunChance", StunChancePercent)
    ];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(8);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combat = Owner.Creature.CombatState;
        if (combat == null) return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var enemies = combat.HittableEnemies;
        var roll = Owner.RunState.Rng.Niche.NextFloat() * 100f;
        if (roll < (float)DynamicVars["StunChance"].BaseValue)
            foreach (var enemy in enemies)
                await CreatureCmd.Stun(enemy);

        await FgoField.Add(combat, FgoFieldId.City, CityTurns);
    }
}