using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 占卜打击：X 费攻击，造成 8 点伤害 X 次。如果这张牌杀死了一个敌人，
/// 将一张随机的塔罗牌加入你的手牌。升级：每段 10 点。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class FortuneStrike() : FoolDIYCard(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Tarot)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var player = Owner;
        var target = cardPlay.Target;
        var hits = ResolveEnergyXValue();

        for (var i = 0; i < hits && !target.IsDead; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }

        if (!target.IsDead)
        {
            return;
        }

        var rng = player.RunState.Rng.CombatCardSelection;
        var pool = TarotCards.All.Where(c => c.IsAllowedInRun(player.RunState)).ToList();
        var tarot = rng.NextItem(pool);
        if (tarot != null)
        {
            await CardPileCmd.AddGeneratedCardToCombat(CombatState.CreateCard(tarot, player), PileType.Hand, player);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}
