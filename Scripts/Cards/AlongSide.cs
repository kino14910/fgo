using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Cards;

public class AlongSide() : FgoCardModel(2, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    public override bool GainsBlock => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Computed("CalculatedBlock", 0, (card, _) =>
            card is { Owner.Creature: { } c }
                ? Math.Max(0, c.MaxHp - c.CurrentHp)
                : 0)
    ];

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }

    // AfterDeath(wasRemovalPrevented: true) 在复活治疗之前派发，此时角色仍是死亡状态（CurrentHp == 0），
    // CardPileCmd.Add 会因 creature.IsDead 直接返回 success = false，牌不会进手牌。
    // 因此先记下待回收标记，等治疗引发 AfterCurrentHpChanged 时再真正把牌放回手牌。
    private bool _pendingReturnToHand;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = DynamicVars.EvaluateValueOrDefault("CalculatedBlock", target: cardPlay.Target);
        await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Unpowered, cardPlay);
    }

    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (!wasRemovalPrevented || Pile?.Type != PileType.Exhaust || creature.Player != Owner)
            return Task.CompletedTask;

        _pendingReturnToHand = true;
        return Task.CompletedTask;
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (!_pendingReturnToHand || delta <= 0 || creature != Owner.Creature || !creature.IsAlive)
            return;

        if (Pile?.Type != PileType.Exhaust)
        {
            // 牌已被其它效果移动过，不再重复回收。
            _pendingReturnToHand = false;
            return;
        }

        _pendingReturnToHand = false;
        await CardPileCmd.Add(this, PileType.Hand);
    }
}