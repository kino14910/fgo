using Fgo.Scripts.Powers;
using Fgo.Scripts.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards;

/// <summary>
///     魔弹装填：X 费装填弹药，之后每张攻击牌消耗 1 层充能并 +50% 伤害，倒计时归零时全弹引爆。
/// </summary>
public class MagicBulletCharging() : FgoCardModel(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<MagicBulletsPower>(),
        FgoHoverTipFactory.FromForeigner()
    ];

    protected override HashSet<CardTag> CanonicalTags => [FgoTags.Foreigner];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Int("BulletDamage", 5)
    ];

    protected override void OnUpgrade()
    {
        DynamicVars["BulletDamage"].UpgradeValueBy(2);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var energy = ResolveEnergyXValue();
        if (energy <= 0) return;

        var creature = Owner.Creature;
        var missing = MagicBulletsPower.MaxBullets - creature.GetPowerAmount<MagicBulletsPower>();
        var bullets = Math.Min(energy, missing);
        if (bullets <= 0) return;

        var power = await PowerCmd.Apply<MagicBulletsPower>(choiceContext, creature, bullets, creature, this);
        power?.Load(bullets, DynamicVars["BulletDamage"].BaseValue);
    }
}
