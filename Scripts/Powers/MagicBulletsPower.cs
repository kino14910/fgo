using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Combat.Ui.ExtraCornerAmountLabels;

namespace Fgo.Scripts.Powers;

/// <remarks>
///     打出攻击牌时消耗 1 层倒计时并让该牌伤害提高 <c>DamageBonusPercent</c>%；倒计时归零时按
///     「层数 × BulletDamage」对所有敌人造成一次伤害后移除自身。
/// </remarks>
public class MagicBulletsPower : FgoPowerModel, IPowerExtraIconAmountLabelSpecsProvider
{
    /// <summary>对应 FGO「魔弾」最多叠加 20 层。</summary>
    public const int MaxBullets = 20;

    /// <summary>+50% 只作用于消耗倒计时的那一张牌，不能扩散到后续打出的攻击牌。</summary>
    private CardModel? _boostedCard;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Int("BulletDamage", 5),
        ModCardVars.Int("DamageBonusPercent", 50),
        ModCardVars.Int("Countdown", 0),
        ModCardVars.Int("BurstDamage", 0)
    ];

    private decimal DamageBonusPercent => DynamicVars["DamageBonusPercent"].BaseValue;

    /// <summary>还要打出几张攻击牌才会引爆。</summary>
    public int Countdown
    {
        get => DynamicVars["Countdown"].IntValue;
        private set
        {
            DynamicVars["Countdown"].BaseValue = value;
            InvokeDisplayAmountChanged();
        }
    }

    public IReadOnlyList<ExtraIconAmountLabelSpec> GetPowerExtraIconAmountLabelSpecs()
    {
        return
        [
            ExtraIconAmountLabelSpec.Plain(ExtraIconAmountLabelCorner.TopLeft, Countdown.ToString()),
            ExtraIconAmountLabelSpec.Plain(ExtraIconAmountLabelCorner.BottomRight, Amount.ToString())
        ];
    }

    /// <summary>装填 <paramref name="bullets" /> 层魔弹，并把倒计时延长同样层数，两者共用 <see cref="MaxBullets" /> 上限。</summary>
    /// <param name="bulletDamage">施加时卡牌的倍率，使升级后的数值对已有能力同样生效。</param>
    public void Load(int bullets, decimal bulletDamage)
    {
        DynamicVars["BulletDamage"].BaseValue = bulletDamage;
        Countdown = Math.Min(MaxBullets, Countdown + bullets);
        SyncBurstDamage();
    }

    private void SyncBurstDamage()
    {
        DynamicVars["BurstDamage"].BaseValue = Amount * DynamicVars["BulletDamage"].BaseValue;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        SyncBurstDamage();
        return base.AfterApplied(applier, cardSource);
    }

    /// <summary>扣倒计时并记下这张牌，供 <see cref="ModifyDamageMultiplicative" /> 判定增伤范围。</summary>
    /// <remarks>必须在 OnPlay 之前扣层：卡牌在 OnPlay 里才把伤害数值交给 AttackCommand，之后再改就来不及。</remarks>
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Player?.Creature != Owner) return base.BeforeCardPlayed(cardPlay);
        if (cardPlay.Card.Type != CardType.Attack) return base.BeforeCardPlayed(cardPlay);
        if (Countdown <= 0) return base.BeforeCardPlayed(cardPlay);

        _boostedCard = cardPlay.Card;
        Countdown -= 1;
        return base.BeforeCardPlayed(cardPlay);
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (Owner != dealer) return 1m;
        if (!props.IsPoweredAttack()) return 1m;
        if (_boostedCard == null || !ReferenceEquals(cardSource, _boostedCard)) return 1m;

        return 1m + DamageBonusPercent / 100m;
    }

    /// <summary>被强化的那张攻击牌结算完再引爆，避免爆炸插在攻击动画中间。</summary>
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var isBoosted = _boostedCard != null && ReferenceEquals(cardPlay.Card, _boostedCard);
        if (!isBoosted) return;

        _boostedCard = null;
        if (Countdown > 0) return;
        if (Owner.CombatState is not { } combatState) return;

        SyncBurstDamage();
        Flash();
        await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies,
            DynamicVars["BurstDamage"].BaseValue, ValueProp.Unpowered | ValueProp.Move, Owner);
        await PowerCmd.Remove(this);
    }
}
