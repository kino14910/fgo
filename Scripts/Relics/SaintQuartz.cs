using Fgo.Scripts.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Interactions.RightClick;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Fgo.Scripts.Relics;

/// <summary>
///     圣晶石: FGO 角色的初始遗物。每层 +1 计数，≥3 时右键消耗 3 计数，
///     从尚未拥有的宝具中随机 3 张三选一，选中的卡加入 NobleDeck。
///     被点金石精炼后升级为呼符（SummonTicket）；计数存于按玩家的 FgoRunState，替换实例后保留。
/// </summary>
[RegisterCharacterStarterRelic(typeof(FgoCharacter))]
public class SaintQuartz : FgoRelic, IModRightClickableRelic
{
    public const int CostPerChoice = 3;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShowCounter => true;
    public override int DisplayAmount => QuartzCounter;

    public bool CanHandleRightClickLocal(ModRightClickContext context)
    {
        if (Owner == null) return false;
        if (!FgoQuartzSummon.CanOpenSelection()) return false;
        if (FgoConfigSync.IsNetworkedRun() && !LocalContext.IsMe(Owner)) return false;
        return true;
    }

    public bool CanExecuteRightClick(ModRightClickExecutionContext context)
    {
        return Owner != null && QuartzCounter >= CostPerChoice;
    }

    /// <summary>
    ///     右键托管动作在各端重放，CardSelectCmd 自带本地弹界面 / 远端等待的选择同步；
    ///     GameActionPlayerChoiceContext 会挂起当前动作让出队列，不会堵住其它玩家。
    ///     计数是可变状态，门控放在 CanExecuteRightClick；此处与 Settle 再各兜底一次。
    /// </summary>
    public async Task OnRightClick(ModRightClickExecutionContext context)
    {
        if (Owner == null || QuartzCounter < CostPerChoice)
        {
            Flash();
            return;
        }

        if (context.PlayerChoiceContext is not { } choiceContext) return;

        var player = context.Player;
        var options = FgoQuartzSummon.BuildOptions(player, this, 3);
        if (options.Count == 0)
        {
            Flash();
            return;
        }

        var selected = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, player, true);
        if (selected == null)
        {
            Flash();
            return;
        }

        if (!await FgoQuartzSummon.Settle(player, selected))
        {
            Flash();
            return;
        }

        Flash();
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (FgoQuartzSync.ShouldSkipRoomEntry()) return Task.CompletedTask;
        IncrementQuartzOnRoomEntry(CostPerChoice);
        return Task.CompletedTask;
    }
}