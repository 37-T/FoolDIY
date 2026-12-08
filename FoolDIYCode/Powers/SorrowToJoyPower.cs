using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 悲喜交加：直到回合结束，进入弃牌堆的「悲伤」会变成「喜悦」。
/// 简化实现：在本回合内监听卡牌进弃牌堆；下个回合开始时移除自己。
/// </summary>
public sealed class SorrowToJoyPower : FoolDIYPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardChangedPiles(CardModel card, PileType newPile, AbstractModel source)
    {
        if (newPile != PileType.Discard || card is not Sadness)
        {
            return;
        }

        var player = Owner.Player;
        if (player == null)
        {
            return;
        }

        Flash();

        var joy = CombatState.CreateCard<Joy>(player);
        await CardPileCmd.AddGeneratedCardToCombat(joy, PileType.Discard, player);
        await CardPileCmd.RemoveFromCombat(card);
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
