using System.Collections.Generic;
using MegaCrit.Sts2.Core.Models;

namespace FoolDIY.FoolDIYCode;

/// <summary>
/// 「叽 前奏」用它记住本场战斗里被改名的卡。
/// 卡牌对象是按战斗创建的，所以战斗结束实例自然废弃，不需要手动清理。
/// </summary>
public static class RenamedCards
{
    public const string NewName = "啾啾叽叽";

    private static readonly HashSet<CardModel> Renamed = [];

    public static void Rename(CardModel card) => Renamed.Add(card);

    public static bool IsRenamed(CardModel card) => Renamed.Contains(card);
}
