using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 魔球（单机版）：1 费攻击，虚无。
/// 打出时造成「当前累计伤害」，然后回到抽牌堆、本场伤害 +15（升级 +20）。
/// 这张牌被消耗时，对所有敌人造成 5 点伤害。
/// 累计值放字段里：卡牌换牌堆时 DynamicVars 会被重置，所以每次换堆都重新写回去。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class MagicOrb() : FoolDIYCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    private const string IncreaseKey = "Increase";

    private decimal _bonusDamage;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(0, ValueProp.Move),
        new DynamicVar("Burst", 5),
        new DynamicVar(IncreaseKey, 15)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        // 先造成当前累计伤害（第一次是 0）
        if (_bonusDamage > 0)
        {
            await DamageCmd.Attack(_bonusDamage)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }

        var increase = DynamicVars[IncreaseKey].BaseValue;
        _bonusDamage += increase;
        ApplyBonusDamage();

        MainFile.Logger.Info($"[魔球] 本次造成 {_bonusDamage - increase}，之后每次 +{increase}，累计 {_bonusDamage}");
    }

    /// <summary>打完回抽牌堆（随机位置），而不是弃牌堆。</summary>
    protected override CardLocation GetResultLocationForCardPlay()
    {
        var location = base.GetResultLocationForCardPlay();
        if (location.pileType == PileType.Discard)
        {
            location.pileType = PileType.Draw;
            location.position = CardPilePosition.Random;
        }
        return location;
    }

    /// <summary>卡牌换牌堆后 DynamicVars 可能被重置，这里把累计伤害写回去。</summary>
    public override Task AfterCardChangedPiles(CardModel card, PileType newPile, AbstractModel source)
    {
        if (card == this)
        {
            ApplyBonusDamage();
        }

        return Task.CompletedTask;
    }

    private void ApplyBonusDamage()
    {
        DynamicVars.Damage.BaseValue = _bonusDamage;
    }

    /// <summary>被消耗时，对所有敌人造成 5 点伤害。</summary>
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card != this || CombatState == null)
        {
            return;
        }

        await CreatureCmd.Damage(
            choiceContext,
            CombatState.HittableEnemies,
            DynamicVars["Burst"].BaseValue,
            ValueProp.Move,
            Owner.Creature);
    }

    protected override void OnUpgrade() => DynamicVars[IncreaseKey].UpgradeValueBy(5);
}