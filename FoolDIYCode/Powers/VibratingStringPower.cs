using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 振弦：箭矢数量变化时抽牌。
///
/// 触发点：射出（-1）、拔回/回收（+1）、新获得箭矢（+1）。
/// 关键：这些事件都发生在「一张牌正在结算」的中途，如果在钩子里直接 Draw，
/// 会把该牌的结算流程打断（表现就是卡牌停在屏幕中间不动、或者击杀敌人时箭矢丢失），
/// 所以这里只「排队」，统一在 AfterCardPlayed / 回合开始时再真正抽牌。
/// </summary>
public sealed class VibratingStringPower : FoolDIYPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    private int _pendingDraws;

    public void QueueDraw()
    {
        _pendingDraws += (int)Amount;
        MainFile.Logger.Info($"[振弦] 排队抽牌，累计 {_pendingDraws} 张");
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_pendingDraws <= 0 || Owner.Player == null)
        {
            return;
        }

        var count = _pendingDraws;
        _pendingDraws = 0;
        Flash();
        MainFile.Logger.Info($"[振弦] 结算抽牌 {count} 张");
        await CardPileCmd.Draw(choiceContext, count, Owner.Player, false);
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || _pendingDraws <= 0)
        {
            return;
        }

        var count = _pendingDraws;
        _pendingDraws = 0;
        await CardPileCmd.Draw(choiceContext, count, player, false);
    }

    /// <summary>玩家回合结束时兜底：把还没结算的抽牌补上。</summary>
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> creatures)
    {
        if (side != CombatSide.Player || _pendingDraws <= 0 || Owner.Player == null)
        {
            return;
        }

        var count = _pendingDraws;
        _pendingDraws = 0;
        await CardPileCmd.Draw(choiceContext, count, Owner.Player, false);
    }

    public override Task AfterArrowShot(Player owner, ArrowSlot? arrow, PlayerChoiceContext context, CardModel? source)
    {
        // 没箭可射时 Hook 也会调用（arrow == null），此时数量没变化
        if (owner != Owner.Player || arrow == null)
        {
            return Task.CompletedTask;
        }

        QueueDraw();
        return Task.CompletedTask;
    }

    public override Task AfterArrowDislodged(ImpaledPower power, ArrowSlot arrow, PlayerChoiceContext context, CardModel? source)
    {
        // 注意：power 挂在敌人身上，power.Owner.Player 是 null；要判断的是这支箭属于谁
        if (Owner.Player == null || arrow == null || arrow.owner != Owner.Player)
        {
            return Task.CompletedTask;
        }

        QueueDraw();
        return Task.CompletedTask;
    }
}