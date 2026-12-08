using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 逆流成河：回合开始时，如果手牌里的「悲伤」比上个回合开始时多，获得能量。
/// </summary>
public sealed class RiverOfSorrowPower : FoolDIYPower
{
    private int _lastSadnessCount = -1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        var now = PileType.Hand.GetPile(player).Cards.Count(c => c is Sadness);

        if (_lastSadnessCount >= 0 && now > _lastSadnessCount)
        {
            Flash();
            await PlayerCmd.GainEnergy(Amount, player);
        }

        _lastSadnessCount = now;
    }
}
