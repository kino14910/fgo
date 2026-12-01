using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Combat.Healing;

namespace Fgo.Scripts.Powers;

public class RoadOfFallingFlowersPower : FgoPowerModel, IHealHookListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public decimal ModifyHealMultiplicative(HealContext context, decimal amount)
    {
        return context.Creature == Owner ? 1m + Amount / 100m : 1m;
    }
}