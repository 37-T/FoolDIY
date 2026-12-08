using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using FoolDIY.FoolDIYCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FoolDIY.FoolDIYCode.Cards;

/// <summary>
/// 借箭：1 费技能，获得 8 点瞄准，本回合获得一支额外箭矢（升级：12 点瞄准）。
/// </summary>
[Pool(typeof(FoolCardPool))]
public class BorrowArrow() : FoolDIYCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<AimPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<AimPower>(8)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<AimPower>(
            choiceContext, Owner.Creature, DynamicVars["AimPower"].BaseValue, Owner.Creature, this);

        await PowerCmd.Apply<TemporaryArrowPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["AimPower"].UpgradeValueBy(4);
}
