using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 振弦：箭矢数量变化时抽牌。
/// 触发点：射出（-1）、拔回/回收（+1）、以及新获得箭矢（+1，通过 GainArrow 补丁排队，
/// 在下一次 AfterCardPlayed / 回合开始时结算，因为那个调用点是同步的没有 choiceContext）。
/// </summary>
public sealed class VibratingStringPower : FoolDIYPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    private int _pendingDraws;

    public void QueueDraw() => _pendingDraws += (int)Amount;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_pendingDraws <= 0 || Owner.Player == null)
        {
            return;
        }

        var count = _pendingDraws;
        _pendingDraws = 0;
        Flash();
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

    public override async Task AfterArrowShot(Player owner, ArrowSlot? arrow, PlayerChoiceContext context, CardModel? source)
    {
        // 没箭可射时 Hook 也会调用，箭头为 null，此时数量没变化，不该抽牌
        if (owner != Owner.Player || arrow == null)
        {
            return;
        }

        Flash();
        await CardPileCmd.Draw(context, Amount, owner, false);
    }

    public override async Task AfterArrowDislodged(ImpaledPower power, ArrowSlot arrow, PlayerChoiceContext context, CardModel? source)
    {
        if (Owner.Player == null || power.Owner.Player != Owner.Player)
        {
            return;
        }

        Flash();
        await CardPileCmd.Draw(context, Amount, Owner.Player, false);
    }
}