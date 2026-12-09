using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 烂梗：0 费攻击，造成 6 点伤害。
/// 你的回合开始时，和手牌中的随机一张悲伤交换（无论它在哪）。
/// 这个效果挂在卡牌自己身上（不是 buff），所以只要它在战斗中的任意牌堆
/// （抽牌堆 / 弃牌堆 / 消耗牌堆 / 手牌）就会触发。
/// 升级：获得「消耗」。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class RottenJoke() : FoolDIYCard(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Sadness>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || CombatState == null)
        {
            return;
        }

        var state = player.PlayerCombatState;
        if (state == null)
        {
            return;
        }

        // 不要只信 Pile：卡在消耗牌堆/临时移出战斗时它可能是 null 或过期的，直接在所有牌堆里找自己
        var sourcePile = state.AllPiles.FirstOrDefault(p => p.Cards.Contains(this));
        var sourceType = sourcePile?.Type;
        MainFile.Logger.Info($"[烂梗] 回合开始，所在牌堆 = {(sourceType?.ToString() ?? Pile?.Type.ToString() ?? "null")}");

        if (sourceType == null || sourceType == PileType.Hand)
        {
            return;
        }

        var hand = PileType.Hand.GetPile(player);
        var sorrows = hand.Cards.Where(c => c is Sadness).ToList();
        if (sorrows.Count == 0)
        {
            MainFile.Logger.Info("[烂梗] 手牌里没有悲伤，跳过");
            return;
        }

        var sorrow = player.RunState.Rng.CombatCardSelection.NextItem(sorrows);
        if (sorrow == null)
        {
            return;
        }

        try
        {
            MainFile.Logger.Info($"[烂梗] {sourceType} -> 手牌，悲伤 -> {sourceType}");

            // 先把手牌里的悲伤换出去腾位置：手牌满时若先加自己，烂梗会直接进弃牌堆、交换就失败了
            await CardPileCmd.Add(sorrow, sourceType.Value, CardPilePosition.Random);
            await CardPileCmd.Add(this, PileType.Hand);

            if (Pile?.Type != PileType.Hand)
            {
                MainFile.Logger.Warn($"[烂梗] 换进手牌失败（当前在 {Pile?.Type.ToString() ?? "null"}），退回悲伤");
                await CardPileCmd.Add(this, sourceType.Value, CardPilePosition.Random);
                await CardPileCmd.Add(sorrow, PileType.Hand);
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[烂梗] 交换失败: {e.GetType().Name}: {e.Message}");
        }
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Exhaust);
}