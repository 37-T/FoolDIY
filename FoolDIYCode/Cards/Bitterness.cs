using MegaCrit.Sts2.Core.Models;
using FoolDIY.FoolDIYCode.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 悲喜交加：1 费技能，抽 3 张牌，将 3 张悲伤加入你的手牌。
/// 直到回合结束，进入弃牌堆的悲伤会变化为喜悦。升级：获得「保留」。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class Bitterness() : FoolDIYCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Sadness>(), HoverTipFactory.FromCard<Joy>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, player);

        var sorrows = new List<CardModel>();
        for (var i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            sorrows.Add(CombatState.CreateCard<Sadness>(player));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(sorrows, PileType.Hand, player);

        await PowerCmd.Apply<SorrowToJoyPower>(choiceContext, player.Creature, 1, player.Creature, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
