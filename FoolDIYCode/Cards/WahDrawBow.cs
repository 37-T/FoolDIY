using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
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
/// 哇 拉弓：1 费攻击，造成 2 点伤害 3 次；如果敌人处于扎穿状态，将一张「胡乱射击」加入手牌。
/// 升级后给的是「胡乱射击+」。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class WahDrawBow() : FoolDIYCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Wah];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ImpaledPower>(), HoverTipFactory.FromCard<WildShot>(IsUpgraded)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var wasImpaled = ArrowCmd.CreatureIsImpaledByArrow(cardPlay.Target);

        for (var i = 0; i < 3; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }

        if (wasImpaled)
        {
            var shot = CombatState.CreateCard<WildShot>(Owner);
            if (IsUpgraded) CardCmd.Upgrade(shot, CardPreviewStyle.None);

            await CardPileCmd.AddGeneratedCardsToCombat([shot], PileType.Hand, Owner);
        }
    }
}
