using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 心之壁：1 费技能。将至少 1 张至多 2 张手牌变化为悲伤，你的手牌中每有 1 张悲伤，获得 4 点格挡。
/// 升级：至多 3 张，每张悲伤 5 点格挡。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class HeartWall() : FoolDIYCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Sadness>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new BlockVar(4, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;
        var max = DynamicVars.Cards.IntValue;

        var picked = await CardSelectCmd.FromHand(
            choiceContext,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1, max),
            null,
            this);

        foreach (var card in picked.ToList())
        {
            var sorrow = CombatState.CreateCard<Sadness>(player);
            await CardCmd.Transform(card, sorrow, CardPreviewStyle.None);
        }

        var sorrows = PileType.Hand.GetPile(player).Cards.Count(c => c is Sadness);
        if (sorrows > 0)
        {
            await CreatureCmd.GainBlock(player.Creature, DynamicVars.Block.BaseValue * sorrows, ValueProp.Move, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
        DynamicVars.Block.UpgradeValueBy(1);
    }
}
