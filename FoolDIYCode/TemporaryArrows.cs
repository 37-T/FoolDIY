using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.FoolArrows;

namespace FoolDIY.FoolDIYCode;

/// <summary>
/// 记录「借箭」发出来的临时箭矢，UI 补丁靠它把这根箭画成半透明。
/// </summary>
public static class TemporaryArrows
{
    private static readonly HashSet<ArrowSlot> Slots = [];

    public static void Add(ArrowSlot slot) => Slots.Add(slot);

    public static void Remove(ArrowSlot slot) => Slots.Remove(slot);

    public static bool Contains(ArrowSlot? slot) => slot != null && Slots.Contains(slot);
}
