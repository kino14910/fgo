using Fgo.Scripts.Character;
using Fgo.Scripts.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.CardTags;

namespace Fgo.Scripts.Cards;

public class EvilGodOfTheFlowers() : FgoCardModel(1, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        FgoHoverTipFactory.FromForeigner()
    ];

    protected override HashSet<CardTag> CanonicalTags => [FgoTags.Foreigner];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var allUnlocked = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint);

        var foreignerCards = allUnlocked
            .Where(c => c.HasModCardTag(FgoTags.Foreigner))
            .Where(c => c.GetType() != GetType())
            .Where(c => c.GetType() != typeof(MoonRabbitNap))
            .Where(c => c.Pool is not NobleCardPool)
            .ToList();

        if (foreignerCards.Count == 0)
            return;

        var takeAmount = Math.Min(3, foreignerCards.Count);
        var options = CardFactory.GetDistinctForCombat(
            Owner,
            foreignerCards,
            takeAmount,
            Owner.RunState.Rng.CombatCardGeneration).ToList();

        var selected = await CardSelectCmd.FromChooseACardScreen(
            choiceContext,
            options,
            Owner);

        if (selected != null)
        {
            selected.SetToFreeThisTurn();
            await CardPileCmd.AddGeneratedCardToCombat(selected, PileType.Hand, Owner);
        }
    }
}