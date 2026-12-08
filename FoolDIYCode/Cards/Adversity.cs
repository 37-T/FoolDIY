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
/// 生于忧患：0 费技能，获得 6 点格挡，将 1 张悲伤加入你的手牌。
/// 下回合开始抽牌前，预见相当于你手牌中悲伤的数量。升级：9 点格挡。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class Adversity() : FoolDIYCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Sadness>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;

        await CreatureCmd.GainBlock(player.Creature, DynamicVars.Block, cardPlay);

        var sorrow = CombatState.CreateCard<Sadness>(player);
        await CardPileCmd.AddGeneratedCardsToCombat([sorrow], PileType.Hand, player);

        await PowerCmd.Apply<ForeseePower>(choiceContext, player.Creature, 1, player.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
