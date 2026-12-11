using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 传颂：1 费技能，消耗。如果你拥有所有旋律（本回合打过 哇 / 啾 / 叽），
/// 从 3 张随机的塔罗牌中选择 1 张加入你的手牌。升级：费用变 0。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class Hymn() : FoolDIYCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Tarot)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;

        // 0.115 起 MelodyCmd 的接口换成了 Has*Melody
        var allMelodies = MelodyCmd.HasWahMelody(player)
                          && MelodyCmd.HasChoMelody(player)
                          && MelodyCmd.HasKiMelody(player);
        if (!allMelodies)
        {
            return;
        }

        // 关键：三选一界面要的是「本场战斗里可用的卡牌实例」，不能直接丢 ModelDb 里的原型
        var pool = TarotCards.All.Where(c => c.IsAllowedInRun(player.RunState));
        var choices = CardFactory
            .GetDistinctForCombat(player, pool, 3, player.RunState.Rng.CombatCardGeneration)
            .ToList();

        if (choices.Count == 0)
        {
            return;
        }

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, player, canSkip: true);
        if (chosen != null)
        {
            await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, player);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}