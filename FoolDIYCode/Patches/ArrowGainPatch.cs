using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;

namespace FoolDIY.FoolDIYCode.Patches;

/// <summary>
/// 「获得箭矢」也算箭矢数量变化，但 PlayerCombatState.GainArrow 是同步方法、没有 choiceContext，
/// 所以这里只给振弦排队，等下一次出牌（或回合开始）时再真正抽牌。
/// </summary>
[HarmonyPatch(typeof(PlayerCombatState), nameof(PlayerCombatState.GainArrow))]
internal static class ArrowGainPatch
{
    [HarmonyPostfix]
    static void Postfix(PlayerCombatState __instance)
    {
        var player = __instance.Arrows.LastOrDefault()?.owner;
        if (player == null)
        {
            return;
        }

        player.Creature.GetPower<Powers.VibratingStringPower>()?.QueueDraw();
    }
}
