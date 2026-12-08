using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 叽 前奏：0 费技能，消耗。抽 1 张牌，选择一张攻击牌或技能牌，在本场战斗中使其名称变为「哇哇啾啾」。
/// 升级：抽 2 张牌。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class WahPrelude() : FoolDIYCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Ki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, player);

        var picked = await CardSelectCmd.FromHand(
            choiceContext,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            c => c.Type is CardType.Attack or CardType.Skill,
            this);

        foreach (var card in picked)
        {
            RenamedCards.Rename(card);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
