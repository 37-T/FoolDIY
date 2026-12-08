using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 啾 叫器：1 费技能，获得 5 点格挡；获得相当于这张牌所消耗拉伸的瞄准。
/// 升级：8 点格挡。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class ChirpCaller() : FoolDIYCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Cho];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StretchPower>(),
        HoverTipFactory.FromPower<AimPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;

        // 拉伸会在「这张牌获得格挡」时被消耗掉，消耗量 = 出牌前身上的拉伸层数
        var stretch = player.Creature.GetPowerAmount<StretchPower>();

        await CreatureCmd.GainBlock(player.Creature, DynamicVars.Block, cardPlay);

        if (stretch > 0)
        {
            await PowerCmd.Apply<AimPower>(choiceContext, player.Creature, stretch, player.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
