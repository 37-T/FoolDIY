using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 借箭的「临时箭矢」：
///  - 施加时给一支箭，并记住具体是哪个 ArrowSlot（UI 里会画成半透明）
///  - 本回合结束把这个 slot 从玩家箭矢列表里摘掉，并手动触发 ArrowsChanged 让 UI 重建
///  - 这个能力本身不显示图标（血条下面不会有状态）
/// </summary>
public sealed class TemporaryArrowPower : FoolDIYPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    private ArrowSlot? _slot;

    public override Task AfterApplied(Creature target, CardModel? source)
    {
        var player = Owner.Player;
        var state = player?.PlayerCombatState;
        if (player == null || state == null)
        {
            return Task.CompletedTask;
        }

        ArrowCmd.GainArrowSlot(player);
        _slot = state.Arrows.LastOrDefault();

        if (_slot != null)
        {
            TemporaryArrows.Add(_slot);
        }

        MainFile.Logger.Info($"[借箭] 临时箭矢已就位，可用箭矢 {state.AvailableArrowCount}");
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> creatures)
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        RemoveTemporaryArrow();
        await PowerCmd.Remove(this);
    }

    private void RemoveTemporaryArrow()
    {
        var state = Owner.Player?.PlayerCombatState;
        if (state == null || _slot == null)
        {
            return;
        }

        var field = typeof(PlayerCombatState).GetField("_arrows", BindingFlags.Instance | BindingFlags.NonPublic);
        if (field?.GetValue(state) is not List<ArrowSlot> arrows)
        {
            return;
        }

        // 至少留一支基础箭矢，避免把玩家的箭全收走导致射击牌打不出伤害
        if (arrows.Count <= 1 || !arrows.Remove(_slot))
        {
            return;
        }

        TemporaryArrows.Remove(_slot);
        _slot = null;

        // 游戏自己的增删都会触发这个事件，我们直接改 List 就得手动补一下，否则 UI 不会刷新
        var evt = typeof(PlayerCombatState).GetField("ArrowsChanged", BindingFlags.Instance | BindingFlags.NonPublic);
        (evt?.GetValue(state) as Action)?.Invoke();

        MainFile.Logger.Info($"[借箭] 临时箭矢已收回，可用箭矢 {state.AvailableArrowCount}");
    }
}
