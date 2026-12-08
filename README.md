# 愚者 DIY 卡牌包（Slay the Spire 2 Mod）

给《杀戮尖塔 2》的**愚者（The Fool）**追加 15 张 DIY 卡牌 + 5 个配套能力。

> **卡牌设计并非本仓库作者原创。**
> 全部卡牌的创意、数值与效果描述来自百度贴吧 **@疯鸟千行** 的 DIY 帖：
> **https://tieba.baidu.com/p/11266747805**
> 本仓库只负责把它们实现成可运行的 Mod（代码、本地化、卡图裁切、打包）。卡牌创意与数值归原作者所有，如需转载请一并注明出处。

Steam 创意工坊：https://steamcommunity.com/sharedfiles/filedetails/?id=3853033922

---

## 内容

| 卡 | 费/类型 | 稀有度 | 效果 |
| --- | --- | --- | --- |
| 烂梗 | 0 攻击 | 罕见 | 6 伤害；你的回合开始时，和你手牌中的随机一张悲伤交换（无论它在哪） |
| 逆流成河 | 1 能力 | 稀有 | 回合开始时，若手牌中悲伤比上回合开始时多，获得能量（升级 2 点） |
| 叽 啾 哇 | 1 技能 | 稀有 | 9 拉伸、9 瞄准、下回合抽 1（升级 12/12/抽 2） |
| 传颂 | 1 技能 | 罕见 | 消耗；拥有全部旋律时，从 3 张随机塔罗牌中选 1 张（升级费用 0） |
| 借箭 | 1 技能 | 普通 | 8 瞄准；本回合获得一支临时箭矢（升级 12） |
| 叽 前奏 | 0 技能 | 普通 | 消耗；抽 1；选一张攻击/技能牌改名为「啾啾叽叽」（升级抽 2） |
| 悲喜交加 | 1 技能 | 罕见 | 抽 3、加 3 悲伤；本回合进入弃牌堆的悲伤变为喜悦（升级保留） |
| 生于忧患 | 0 技能 | 普通 | 6 格挡、加 1 悲伤；下回合抽牌前预见 X（升级 9 格挡） |
| 哇 拉弓 | 1 攻击 | 罕见 | 2 伤害×3；目标扎穿时给一张「胡乱射击」 |
| 胡乱射击 | 0 攻击 | 衍生 | 消耗；射一支箭造成 6 伤害（升级 9） |
| 啾 叫器 | 1 技能 | 罕见 | 5 格挡；获得等于本牌消耗拉伸的瞄准（升级 8） |
| 心之壁 | 1 技能 | 罕见 | 选 1~2 张手牌变悲伤；每张悲伤 4 格挡（升级 1~3 张 / 5 格挡） |
| 魔球（单机版） | 1 攻击 | 稀有 | 虚无；造成当前累计伤害，回抽牌堆且本场伤害 +15；被消耗时全体 5 伤（升级 +20） |
| 占卜打击 | X 攻击 | 罕见 | 8 伤害 X 次；击杀则随机塔罗入手（升级 10） |
| 振弦 | 1 能力 | 稀有 | 箭矢数量变化时抽 1（升级抽 2） |

配套能力：`RottenJoke`、`RiverOfSorrow`、`SorrowToJoy`、`Foresee`（死鱼安乐）、`VibratingString`、`TemporaryArrow`。

旋律标签：叽 前奏 = 叽；被改名的牌 = 啾 + 叽；哇 拉弓 = 哇；叽 啾 哇 = 哇 + 啾 + 叽。

---

## 下载（不想自己编译）

到 [Releases](https://github.com/37-T/FoolDIY/releases) 下载 `FoolDIY-v1.0.0.zip`，解压后把 `FoolDIY.dll`、`FoolDIY.pck`、`FoolDIY.json` 放进：

```
...\steamapps\common\Slay the Spire 2\mods\FoolDIY\
```

然后游戏内「设置 → Mod 设置」勾选，并确保已安装 BaseLib。

## 安装

**方式一（推荐）**：Steam 创意工坊订阅 → 游戏内「设置 → Mod 设置」勾选。
**方式二**：把 `release/` 里的 `FoolDIY.dll`、`FoolDIY.pck`、`FoolDIY.json` 放进
`...\steamapps\common\Slay the Spire 2\mods\FoolDIY\`。

**必须安装 [BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)**（创意工坊搜索 BaseLib），否则无法加载。

---

## 从源码构建

需要：

* **MegaDot 4.5.1**（Mega Crit 版 Godot，<https://megadot.megacrit.com/>）
* **.NET SDK 9**
* BaseLib（创意工坊，或 GitHub Release）

```powershell
# 1. 改 Directory.Build.props 里的 GodotPath 指向你的 MegaDot 可执行文件
# 2. 编译（只改代码）
dotnet build
# 3. 发布（改了图/文本，会生成 pck 并复制进游戏 mods 目录）
dotnet publish
```

工程基于 [Alchyr/ModTemplate-StS2](https://github.com/Alchyr/ModTemplate-StS2) 模板，`Directory.Build.props` 里的 `GodotPath` 必须先改。

---

## 仓库结构

```
FoolDIYCode/            C# 源码
  Cards/                15 张卡
  Powers/               能力
  Patches/              Harmony 补丁（改名、临时箭、振弦获得箭）
FoolDIY/
  images/               卡图 / 能力图标
  localization/         中英文文本
release/                编译好的 dll / pck / json（可直接安装）
previews/               卡牌效果预览图
docs/                   开发笔记（卡池机制、稀有度颜色、踩过的坑）
```

---

## 兼容性

* 游戏版本 **0.114.0**（2026-11 更新）
* BaseLib **3.4.9**
* 游戏更新后可能需要重新适配（尤其是 `Sadness`/`Joy`/`TarotCards` 这类原版类型）

## 免责

非官方作品，与 Mega Crit 无关。部分卡图素材由原 DIY 帖截图裁切而来；《杀戮尖塔》系列版权归 Mega Crit 所有。使用本 Mod 可能影响存档，请自行备份。
