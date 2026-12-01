using System.Reflection;
using Fgo.Scripts.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Fgo.Scripts.Cards;

/// <summary>
///     右键切换形态的卡：CardCmd.Transform 只换实例，这里把原卡的实例状态搬到替换卡。
/// </summary>
public abstract class FgoRightClickTransformCardModel(
    int energyCost,
    CardType type,
    CardRarity rarity,
    TargetType targetType,
    bool shouldShowInCardLibrary = true)
    : FgoCardModel(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
{
    public override void AfterThisWasTransformedFrom(CardModel original)
    {
        FgoCardActions.ApplyUpgradeLevels(this, original.CurrentUpgradeLevel);

        if (original.Enchantment is { } enchantment)
        {
            var clone = (EnchantmentModel)enchantment.ClonePreservingMutability();
            EnchantInternal(clone, clone.Amount);
            Enchantment?.ModifyCard();
        }
        
        // 整体克隆保留基础费用（含升级）、X 费捕获值与每条修正的到期时机。
        MockSetEnergyCost(original.EnergyCost.Clone(this));
        InvokeEnergyCostChanged();
        CopyTemporaryStarCosts(original);

        ExhaustOnNextPlay = original.ExhaustOnNextPlay;
        BaseReplayCount = original.BaseReplayCount;
        ExtraReplayThisTurn = original.ExtraReplayThisTurn;
        LastStarsSpent = original.LastStarsSpent;
        if (original.IsSlyThisTurn) GiveSingleTurnSly();
        if (original.ShouldRetainThisTurn) GiveSingleTurnRetain();

        var sourceKeywords = original.GetKeywordsWithSources(KeywordSources.Local).ToHashSet();
        var targetKeywords = GetKeywordsWithSources(KeywordSources.Local).ToHashSet();
        foreach (var keyword in sourceKeywords.Except(targetKeywords)) AddKeyword(keyword);
        foreach (var keyword in targetKeywords.Except(sourceKeywords).Except(CanonicalKeywords)) RemoveKeyword(keyword);
    }

    private void CopyTemporaryStarCosts(CardModel original)
    {
        var field = typeof(CardModel).GetField("_temporaryStarCosts", BindingFlags.Instance | BindingFlags.NonPublic);
        if (field?.GetValue(original) is not IEnumerable<TemporaryCardCost> costs) return;

        foreach (var cost in costs)
        {
            if (cost.ClearsWhenTurnEnds) SetStarCostThisTurn(cost.Cost);
            else if (cost.ClearsWhenCardIsPlayed) SetStarCostUntilPlayed(cost.Cost);
            else SetStarCostThisCombat(cost.Cost);
        }
    }
}
