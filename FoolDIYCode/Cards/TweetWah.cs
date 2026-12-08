using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 叽啾哇：1 费技能，获得 9 点拉伸、9 点瞄准，下回合抽 1 张牌。
/// 升级：12 拉伸 / 12 瞄准 / 下回合抽 2。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class TweetWah() : FoolDIYCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Ki, CardTag.Cho, CardTag.Wah];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StretchPower>(),
        HoverTipFactory.FromPower<AimPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StretchPower>(9),
        new PowerVar<AimPower>(9),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StretchPower>(
            choiceContext, Owner.Creature, DynamicVars["StretchPower"].BaseValue, Owner.Creature, this);

        await PowerCmd.Apply<AimPower>(
            choiceContext, Owner.Creature, DynamicVars["AimPower"].BaseValue, Owner.Creature, this);

        await PowerCmd.Apply<DrawCardsNextTurnPower>(
            choiceContext, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StretchPower"].UpgradeValueBy(3);
        DynamicVars["AimPower"].UpgradeValueBy(3);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
