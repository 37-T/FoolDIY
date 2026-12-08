# 第 8 章 愚者（The Fool）卡牌 DIY：加牌与换牌

配套工程：`projects/FoolDIY/`（已编译、已发布到 `mods\FoolDIY\`，headless 日志确认加载成功、无缺图）。
当前版本共 **15 张卡 + 5 个能力**，全部走 `[Pool(typeof(FoolCardPool))]` 自动加进愚者卡池，**没有改动任何原版卡**。

---

## 1. 愚者卡池是怎么来的

反编译 `MegaCrit.Sts2.Core.Models.CardPools.FoolCardPool`：

```csharp
protected override CardModel[] GenerateAllCards()
{
    return new CardModel[91] { ModelDb.Card<AllIsWell>(), ... };   // 原版 91 张硬编码
}
```

Mod 的卡由游戏自己的 `ModHelper.ConcatModelsFromMods` 追加：

```csharp
return pool.Concat(value.modelsToAdd.Select(t => ModelDb.GetById<TModelType>(ModelDb.GetId(t))));
```

所以「加牌」= 标 `[Pool]` 就行；「换牌」= 在 `GenerateAllCards()` 之后过滤数组（本版没做，写法见第 6 节）。

---

## 2. 卡牌清单与稀有度（按卡面横幅颜色对齐）

游戏里卡面有两套颜色，别搞混：

| 部位 | 由什么决定 | 代码位置 |
| --- | --- | --- |
| **外框**（整张卡的边上那圈） | 卡池 `CardFrameMaterialPath` | `FoolCardPool` → `card_frame_yellow`（愚者=黄色） |
| **横幅**（标题条） | 稀有度 `BannerMaterialPath` | `CardModel.Rarity switch` → `card_banner_common/uncommon/rare/...` |

对应关系：**银灰 = 普通（Common）、青蓝 = 罕见（Uncommon）、金黄 = 稀有（Rare）**。

> 截图里「魔球」是**粉框 + 金横幅**——粉框是别的角色卡池（如 Necrobinder 的 `card_frame_pink`）造成的。放进 `FoolCardPool` 后外框自动变成愚者的黄色，横幅仍然是稀有金，这就是「框颜色不对要自适应」的处理方式。

| 卡 | 费/类型 | 稀有度 | 效果 | 升级 |
| --- | --- | --- | --- | --- |
| 烂梗 `RottenJoke` | 0 攻击 | 罕见 | 6 伤害；回合开始时和手牌中随机一张悲伤交换 | 获得「消耗」 |
| 逆流成河 `RiverOfSorrow` | 1 能力 | 稀有 | 回合开始时悲伤比上回合多 → 1 能量 | 2 能量 |
| 叽啾哇 `TweetWah` | 1 技能 | 稀有 | 9 拉伸、9 瞄准、下回合抽 1 | 12/12/抽 2 |
| 传颂 `Hymn` | 1 技能 | 罕见 | 消耗；有全部旋律 → 3 张随机塔罗选 1 | 费用 0 |
| 借箭 `BorrowArrow` | 1 技能 | 普通 | 8 瞄准 + 一支额外箭矢 | 12 瞄准 |
| 叽 前奏 `WahPrelude` | 0 技能 | 普通 | 消耗；抽 1；选一张攻击/技能牌改名「哇哇啾啾」 | 抽 2 |
| 悲喜交加 `Bitterness` | 1 技能 | 罕见 | 抽 3、加 3 悲伤；本回合进弃牌堆的悲伤变喜悦 | 获得「保留」 |
| 生于忧患 `Adversity` | 0 技能 | 普通 | 6 格挡、加 1 悲伤；下回合抽牌前预见＝手牌悲伤数 | 9 格挡 |
| 哇 拉弓 `WahDrawBow` | 1 攻击 | 罕见 | 2 伤害×3；目标扎穿则给「胡乱射击」 | 给「胡乱射击+」 |
| 胡乱射击 `WildShot` | 0 攻击 | 衍生 | 消耗；射一支箭 6 伤害 | 9 伤害 |
| 啾 叫器 `ChirpCaller` | 1 技能 | 罕见 | 5 格挡；获得等于本牌消耗拉伸的瞄准 | 8 格挡 |
| 心之壁 `HeartWall` | 1 技能 | 罕见 | 选 1~2 张手牌变悲伤；每张悲伤 4 格挡 | 1~3 张 / 5 格挡 |
| 魔球（单机版）`MagicOrb` | 1 攻击 | 稀有 | 虚无；不造成伤害，回抽牌堆且本场伤害 +15；被消耗时全体 5 伤 | 每次 +20 |
| 占卜打击 `FortuneStrike` | X 攻击 | 罕见 | 8 伤害 X 次；击杀则随机塔罗入手 | 10 伤害 |
| 振弦 `VibratingString` | 1 能力 | 稀有 | 箭矢数量变化时抽 1 | 抽 2 |

能力：`RottenJokePower`、`RiverOfSorrowPower`、`SorrowToJoyPower`、`ForeseePower`、`VibratingStringPower`。
补丁：`Patches/RenamePatch.cs`（改名显示）。

---

## 3. 实现里几个需要知道的细节

| 卡面用语 | 游戏内实现 |
| --- | --- |
| 拉伸 | `StretchPower`：出「获得格挡」的牌时加格挡，并在 `AfterCardPlayed` 里扣掉消耗量 |
| 瞄准 | `AimPower`（射击伤害加成，`ValueProp.FromArrow`） |
| 箭矢 / 扎穿 | `ArrowCmd.GainArrowSlot`、`ArrowCmd.ShootArrowAtTarget`、`ImpaledPower` |
| 悲伤 / 喜悦 | 原版 `Sadness` / `Joy`，用 `CombatState.CreateCard<T>(player)` 造 |
| 旋律 | `CardTag.Wah/Cho/Ki` + `MelodyCmd.PlayedWahThisTurn(...)` |
| 塔罗牌 | `TarotCards.All`（22 张）+ `CardSelectCmd.FromChooseACardScreen` |
| X 费 | `protected override bool HasEnergyCostX => true;` + `ResolveEnergyXValue()` |

**三处按现有 API 做的等价/近似**：

1. **预见**：游戏里没有 Scry/Foresee（`Foresee/Foretell/Scry` 全搜过）。用 `ForeseePower.BeforeHandDraw` 实现：下回合抽牌前统计手牌悲伤数 X，从抽牌堆顶 X 张里选任意张弃掉。
2. **烂梗的交换**：实现为「回合开始消耗手牌里随机一张悲伤，并生成一张新烂梗进手牌」，避免直接搬动卡牌牌堆引发的判定问题。
3. **魔球的「回到抽牌堆」**：重写 `GetResultLocationForCardPlay()`，把原本的「进弃牌堆」改成「进抽牌堆（随机位置）」——这是原版 `TheBall` 用的同款写法。伤害成长用 `DynamicVars.Damage.BaseValue += 15`（本场战斗有效）。

另：**心之壁**的「变化为悲伤」用 `CardCmd.Transform`；**啾 叫器**先读 `GetPowerAmount<StretchPower>()` 再获得格挡，所以拿到的是「这张牌将要消耗掉的拉伸量」。

---

## 3.5 卡面文本的三个「像原版」细节

**① 关键词标黄**：游戏用富文本标签 `[gold]...[/gold]`（`MegaCrit.Sts2.Core.RichTextTags.RichTextGold`）。所以描述要写成：

```json
"获得 {Block:diff()} 点[gold]格挡[/gold]。"
```

关键词列表里没包标签，就会像纯文本一样白着——这就是之前 DIY 卡和原版卡观感不同的原因。本 Mod 已给 格挡 / 消耗 / 虚无 / 悲伤 / 喜悦 / 拉伸 / 瞄准 / 箭矢 / 扎穿 / 塔罗牌 / 旋律 / 预见 / 能量 全部套了 `[gold]`。

**② 衍生牌预览**：卡里会生成别的牌时，加 `ExtraHoverTips`，鼠标悬停就会显示那张衍生牌：

```csharp
protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromCard<Sadness>(), HoverTipFactory.FromCard<Joy>()];
```

带升级版衍生牌就传 `IsUpgraded`，例如「哇 拉弓」：`HoverTipFactory.FromCard<WildShot>(IsUpgraded)`。

**③ 旋律标签（哇 / 啾 / 叽）**：愚者的旋律被动是靠 `CardTag.Wah / Cho / Ki` 触发的，光在名字里写「哇」没用，必须给卡加标签：

```csharp
protected override HashSet<CardTag> CanonicalTags => [CardTag.Ki, CardTag.Cho, CardTag.Wah];
```

本 Mod 的对应关系（按「哇=Wah、啾=Cho、叽=Ki」）：

| 卡 | 标签 |
| --- | --- |
| 叽 前奏 | `Ki` |
| 啾 叫器 | `Cho` |
| 哇 拉弓 | `Wah` |
| 叽 啾 哇 | `Ki` + `Cho` + `Wah`（三个旋律都能触发） |

游戏判定在 `MelodyCmd.PlayedThisTurn(player, tag)`：读 `History.CardPlaysStarted` 里本回合打出的卡，看 `Card.Tags.Contains(tag)`。所以标签一加，旋律就正常激活了。

---

## 3.6 两个容易踩的坑（这轮修掉的）

**关键词不要在描述里再写一遍。** 只要卡类里声明了 `CanonicalKeywords => [CardKeyword.Exhaust]`，卡面顶部就会自动出现「消耗」行；描述里再写 `[gold]消耗[/gold]。` 就会重复两遍（虚无同理）。所以「叽 前奏 / 传颂 / 胡乱射击」的文案去掉了开头那行，「魔球」去掉了 `[gold]虚无[/gold]。`。

**「本回合的箭」要自己收回去，而且 UI 要手动刷新。** 游戏只有 `PlayerCombatState.GainArrow()`，没有移除箭位的公开 API；`ArrowCmd.GainArrowSlot` 加的是常驻箭位。做法：

* 新能力 `TemporaryArrowPower`：`AfterApplied` 里加箭并记住**具体那一个 `ArrowSlot`**；`BeforeSideTurnEnd` 里反射操作 `PlayerCombatState._arrows` 把它删掉（至少保留 1 支基础箭，否则射击牌会静默无效）。
* 直接改 `List` 不会刷 UI（`ArrowsChanged` 是私有事件字段），必须反射取出该委托并 `Invoke()`，`NFoolCombatUi.UpdateArrows` 才会重建箭矢图标。
* 想要「虚化的临时箭」：`NFoolArrowUi` 的 `_visual`（TextureRect）调 alpha，补丁挂在 `NFoolCombatUi.UpdateArrows` 的 postfix 上（重建后统一刷）。
* 不想在血条下面看到状态图标：能力里 `protected override bool IsVisibleInternal => false;`。

**预见（Scry）的正确姿势**：参考观者 mod（`Watcher`，Boninall）的 `WatcherCombatHelper.Scry` —— 取抽牌堆顶 N 张，让玩家**弃任意数量（0~N）**。用 `CardSelectorPrefs` 的三参构造 `(prompt, minCount, maxCount)`，写成 `(DiscardSelectionPrompt, 0, count)`；之前写成 `(prompt, count)` 会强制弃满 N 张，那是错的。空选时要直接 return，别把空列表丢给 `CardCmd.Discard`。

---

## 4. 加一张自己的卡

```csharp
[Pool(typeof(FoolCardPool))]
public class MyFoolCard() : FoolDIYCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
```

1. 编译 → 报 `STS001`，把 key 抄进 `localization/zhs|eng/cards.json`；
2. 图：`images/card_portraits/big/<类名小写下划线>.png`（1000×760）+ `card_portraits/` 同名小图（250×190）；
3. `.\publish.cmd`。

**衍生牌**用 `[Pool(typeof(TokenCardPool))]` + `CardRarity.Token`（否则会进奖励池）；**能力**继承 `FoolDIYPower`（= `CustomPowerModel`，否则 ID 没前缀，报 `STS003`），图标在 `images/powers/`。

---

## 5. 反编译

```powershell
$il = "$env:USERPROFILE\.dotnet\tools\ilspycmd.exe"
$dll = 'D:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll'
& $il -t MegaCrit.Sts2.Core.Models.Cards.Bounce $dll
```

整套代码已反编译在 `D:\dsh\sts2 mod\decompiled\sts2\`（3899 个 .cs），BaseLib 在 `decompiled\BaseLib\`，直接全局搜索最快。

---

## 6. 想换掉某张原版卡

```csharp
[HarmonyPatch(typeof(FoolCardPool), "GenerateAllCards")]
internal static class ReplaceCardPatch
{
    [HarmonyPostfix]
    static void Postfix(ref CardModel[] __result)
        => __result = __result.Where(c => c is not MegaCrit.Sts2.Core.Models.Cards.HeavyShot).ToArray();
}
```

`GenerateAllCards` 是 `protected override`，只能传字符串；Mod 卡是在它之后由 `ConcatModelsFromMods` 拼上去的，所以「删原版 + 加自己」不冲突。

---

## 7. 调试

| 想干什么 | 怎么做 |
| --- | --- |
| 确认加载 | 日志搜 `Finished mod initialization for 'FoolDIY'` |
| 确认没缺图 | 日志搜 `Could not find` |
| 立刻测卡 | `~` 开控制台，`help card`，`card add FOOLDIY-MAGIC_ORB` |
| 联机 | `affects_gameplay` 必须 `true`（本 Mod 已是） |

游戏更新后类名可能变（`Sadness`、`Joy`、`TarotCards` 等），改牌前先反编译核对。
