using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace FoolDIY.FoolDIYCode.Patches;

/// <summary>
/// 让被「叽 前奏」点名的卡在卡面上显示成「哇哇啾啾」。
/// CardModel.Title 是 virtual 属性，直接 prefix 掉返回值最省事。
/// </summary>
[HarmonyPatch(typeof(CardModel), "get_Title")]
internal static class RenamePatch
{
    [HarmonyPrefix]
    static bool Prefix(CardModel __instance, ref string __result)
    {
        if (!RenamedCards.IsRenamed(__instance))
        {
            return true;
        }

        __result = RenamedCards.NewName;
        return false;
    }
}
