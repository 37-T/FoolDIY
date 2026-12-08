using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace FoolDIY.FoolDIYCode.Patches;

/// <summary>
/// 被「叽 前奏」改名的卡：名字变成「啾啾叽叽」，旋律标签固定为 啾(Cho) + 叽(Ki)。
/// 原卡自带的 哇/啾/叽 会被先剥掉，保证它恰好点亮这两条旋律。
/// 注意：只影响「被改名的那张牌」；「叽 前奏」本身仍然只有 叽(Ki)。
/// </summary>
[HarmonyPatch(typeof(CardModel), "get_Tags")]
internal static class RenameTagsPatch
{
    [HarmonyPostfix]
    static IEnumerable<CardTag> Postfix(IEnumerable<CardTag> __result, CardModel __instance)
    {
        if (!RenamedCards.IsRenamed(__instance))
        {
            return __result;
        }

        var tags = __result.Where(t => t != CardTag.Wah && t != CardTag.Cho && t != CardTag.Ki);
        return tags.Concat([CardTag.Cho, CardTag.Ki]);
    }
}