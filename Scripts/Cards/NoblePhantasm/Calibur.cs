using Fgo.Scripts.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards.NoblePhantasm;

public class Calibur() : NobleCardModel(1, CardType.Attack, TargetType.AllEnemies)
{
    public const decimal BaseDamage = 16m;
    public const decimal BaseHeal = 3m;
    public const decimal UpgradeStep = 3m;
    public const decimal EnhancedDamage = 20m;
    public const decimal EnhancedHeal = 6m;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        FgoHoverTipFactory.FromNp()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Damage("CaliburDamage", BaseDamage),
        ModCardVars.Heal("CaliburHeal", BaseHeal)
    ];

    public override void AfterCreated()
    {
        base.AfterCreated();
        ApplyArchaicToothBonus(this);
    }

    /// <summary>
    ///     强化写进 BaseValue 而非 ComputedDynamicVar：PreviewValue 与 EnchantedValue 才能同步，卡面不会常驻绿色 diff，
    ///     OC 升级的 UpgradeValueBy 也才能在强化值上继续累加。按当前升级等级比较绝对值，重复调用幂等。
    /// </summary>
    public static void ApplyArchaicToothBonus(CardModel card, bool force = false)
    {
        if (!card.IsMutable) return;

        var hasRelic = force || card.Owner?.GetRelic<ArchaicTooth>() != null;
        var level = card.CurrentUpgradeLevel;
        var unbuffedDamage = BaseDamage + UpgradeStep * level;
        var unbuffedHeal = BaseHeal + UpgradeStep * level;
        var buffedDamage = EnhancedDamage + UpgradeStep * level;
        var buffedHeal = EnhancedHeal + UpgradeStep * level;
        var damage = card.DynamicVars["CaliburDamage"];
        var heal = card.DynamicVars["CaliburHeal"];

        if (hasRelic)
        {
            if (damage.BaseValue == unbuffedDamage) damage.BaseValue = buffedDamage;
            if (heal.BaseValue == unbuffedHeal) heal.BaseValue = buffedHeal;
        }
        else
        {
            if (damage.BaseValue == buffedDamage) damage.BaseValue = unbuffedDamage;
            if (heal.BaseValue == buffedHeal) heal.BaseValue = unbuffedHeal;
        }
    }

    public static void RefreshPlayerCards(Player player)
    {
        foreach (var card in player.Deck.Cards.OfType<Calibur>())
            ApplyArchaicToothBonus(card);

        var noblePile = CardPile.Get(FgoEnums.NobleDeck, player);
        if (noblePile == null) return;
        foreach (var card in noblePile.Cards.OfType<Calibur>())
            ApplyArchaicToothBonus(card);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CaliburDamage"].UpgradeValueBy(UpgradeStep);
        DynamicVars["CaliburHeal"].UpgradeValueBy(UpgradeStep);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 结算前按当前遗物状态再校准一次：联机快照/读档时序造成的临时旧值也不会让各端伤害分叉。
        ApplyArchaicToothBonus(this);
        await DamageCmd.Attack(DynamicVars["CaliburDamage"].BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars["CaliburHeal"].BaseValue);
    }
}