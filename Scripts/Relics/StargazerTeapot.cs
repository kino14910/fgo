using Fgo.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Cards.DynamicVars;

namespace Fgo.Scripts.Relics;

public class StargazerTeapot : FgoRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Power<GutsPower>(7)
    ];

    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        if (target?.Player != Owner) return;
        Flash();
        await PowerCmd.Apply<GutsPower>(new ThrowingPlayerChoiceContext(), Owner.Creature,
            DynamicVars[nameof(GutsPower)].BaseValue, Owner.Creature, null);
    }
}
