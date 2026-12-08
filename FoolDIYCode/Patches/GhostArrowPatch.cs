using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace FoolDIY.FoolDIYCode.Patches;

/// <summary>
/// 把「借箭」的临时箭矢画成半透明（虚化）。
/// 箭的 UI 每次 ArrowsChanged 时会重建，所以在重建完（UpdateArrows）之后统一刷一遍透明度。
/// </summary>
[HarmonyPatch(typeof(NFoolCombatUi), "UpdateArrows")]
internal static class GhostArrowPatch
{
    private static readonly FieldInfo? ContainerField =
        AccessTools.Field(typeof(NFoolCombatUi), "_arrowContainer");

    private static readonly FieldInfo? VisualField =
        AccessTools.Field(typeof(NFoolArrowUi), "_visual");

    [HarmonyPostfix]
    static void Postfix(NFoolCombatUi __instance)
    {
        if (ContainerField?.GetValue(__instance) is not Node container)
        {
            return;
        }

        foreach (var child in container.GetChildren())
        {
            if (child is not NFoolArrowUi arrowUi || !TemporaryArrows.Contains(arrowUi.ArrowSlot))
            {
                continue;
            }

            if (VisualField?.GetValue(arrowUi) is TextureRect visual)
            {
                visual.Modulate = new Color(1f, 1f, 1f, 0.45f);
            }
        }
    }
}
