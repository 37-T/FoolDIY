using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;

namespace FoolDIY.FoolDIYCode.Powers;

/// <summary>
/// 预见：下回合开始抽牌前，查看抽牌堆顶 X 张，弃掉其中任意张。
/// X = 施放时你手牌中「悲伤」的数量（在抽牌前重新统计）。
/// </summary>
public sealed class ForeseePower : FoolDIYPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player)
        {
            return;
        }

        var count = PileType.Hand.GetPile(player).Cards.Count(c => c is Sadness);
        MainFile.Logger.Info($"[预见] 手牌悲伤 {count} 张");

        await PowerCmd.Remove(this);

        if (count <= 0)
        {
            return;
        }

        var drawPile = PileType.Draw.GetPile(player);
        List<CardModel> top = drawPile.Cards.Take(count).ToList();
        if (top.Count == 0)
        {
            return;
        }

        Flash();

        var picked = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            drawPile,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, count),
            top.Contains)).ToList();

        if (picked.Count == 0)
        {
            MainFile.Logger.Info("[预见] 玩家没有弃牌");
            return;
        }

        await CardCmd.Discard(choiceContext, picked);
    }
}
