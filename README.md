# BossModReborn 合并版（国服本地化 + 斗兽奇弈 + 博兹雅）

上游项目：[FFXIV-CombatReborn/BossmodReborn](https://github.com/FFXIV-CombatReborn/BossmodReborn) —— 本版本在其 **7.5.8.35** 源码基线之上构建，再合并国服本地化、斗兽奇弈支持与博兹雅增强。上游的一切功劳归 The Combat Reborn Team 及其贡献者。

以 **7.5.8.35 国服本地化版**（[NiGuangOwO/DalamudPlugins](https://github.com/NiGuangOwO/DalamudPlugins/tree/main/plugins/BossModReborn)）为本地化与独有功能基线，合入 **7.5.6.17 斗兽版**独有的「斗兽奇弈（Crucible of the Unbroken / Beastmaster）」副本支持，以及 **7.5.6.21 博兹雅版**（[duyaxxx/BossmodRebornCN](https://github.com/duyaxxx/BossmodRebornCN)，分支 `codex/bzy-ce-fate-updates`）对南方博兹雅战线 / 扎杜诺尔高原的机制绘制与 AI 避让增强，产出一个可直接被卫月（Dalamud）加载的插件。

完整汉化方案见 [`汉化方案.md`](汉化方案.md)。

## 产物

| 文件 | 说明 |
| --- | --- |
| `BossModReborn.dll` | 主插件（约 109 MB，内嵌字体、着色器、寻路障碍图与 `BossMod.Localization.*.json` 本地化资源） |
| `BossModReborn.json` | 插件清单（`InternalName` = `BossModReborn`，`AssemblyVersion` = `7.5.8.35`） |
| `BossModReborn.pdb` | 调试符号（可选，便于异常栈定位） |
| `RebornMaterial.dll` | UI 材质依赖（RebornMaterial 7.5.8.28，与上游 7.5.8.35 一致） |
| `RebornPresets.json` | 附加预设（上游 7.5.8.19 起移除 `DefaultRotationPresets.json`） |

安装：卫月 → 设置 → 插件 → 第三方插件，填入仓库链接 `https://raw.githubusercontent.com/noidontwantowork/DalamudPlugins/main/pluginmaster.json` ，即可在插件列表看到「BossMod Reborn」。

打包好的插件 zip 随 Release 附件发布：`https://github.com/noidontwantowork/BossModRebornCN-SP/releases`

## 合并内容

### 1. 斗兽奇弈模块（7.5.6.17 斗兽版移植 → 7.5.8.15 起采用上游原生实现）

- `BossMod\Modules\Dawntrail\Foray\Crucible\`：38 个文件，XBMB01–XBMB45 共 45 个副本模块及全部机制组件（CrucibleArena / CrucibleSpells / CrucibleOIDResolver / CrucibleEnums / High・Low 分层机制 / Lauda・Sphinx・Eye・Dragon・Gargoyle・Golem・Morbol・Owl・Taurus・Medusa・Manticore・Minotaur・Gatler・Siren・Durga・Atomos・Mindflayer・Bomb・Zu・Ymir・Catoblepas・Lahamu・Chimera・Jelly 等）。早期由 7.5.6.17 斗兽版移植的 `Modules\Global\CrucibleOfTheUnbroken\` 已于 7.5.8.15 删除，改用上游同名实现（见第 10 节）。
- `BossMod\Modules\Dawntrail\Foray\CriticalEngagement\ReplayValidatedCastAOEs.cs`：斗兽战斗专用的加速/回放去重 AOE 基类（`ReplayValidatedCastAOEs` / `ReplayValidatedOppositeAOEs`），Crucible 组件全部继承自它。

### 2. 为支撑上述模块补齐的运行时 API

7.5.6.17 斗兽版在 `AIHints` 与 `ArenaBounds` 上做了扩展，7.5.8.1 主线没有。已按最小改动移植：

- `BossMod\BossModule\AIHints.cs`：`PreserveTarget`、`ClearTargetID`、`DesiredFacing` / `DesiredFacingExpire`、`ForcedMarchImminent`、`LockedFacing(DateTime)`，并把 `ForcedTarget` 改为受 `PreserveTarget` 守卫的属性。
- `BossMod\BossModule\ArenaBounds.cs`：`ArenaBoundsCustom(..., WPos? CenterOverride = null)`，用于把自定义多边形竞技场的中心钉在指定坐标（斗兽棋盘类场地）。
- 对应消费点：`Framework\ActionManagerEx.cs`（锁定朝向/期望朝向/动作临近判断）、`AI\AIBehaviour.cs`（强制行进时停止移动、保留目标）、`Autorotation\MiscAI\AutoTarget.cs`（保留目标）、`Framework\Plugin.cs`（按 `ClearTargetID` 清除目标）。

未移植 7.5.6.17 的 `MechanicTargetSelection` / `TargetSelectionOnce`：它们只被斗兽版改写过的 `Plugin.cs` 使用，Crucible 模块本身不引用，属死代码。

### 3. 国服中文化

以 7.5.8.1 国服二进制为基准，把 1 262 条中文界面/配置/策略字面量回灌进源码（`LocalizeTool` 基于 Roslyn 语法树替换，只动字符串字面量，不碰标识符）。共 158 个文件、约 1 450 处。

刻意**不翻译/已回滚**的部分：

- `BossMod.SourceGen\`（编译期生成器，其字符串参与模块注册键匹配）。
- `Config\ConfigConverter.cs`、`Autorotation\PlanPresetConverter.cs`（历史配置迁移用 JSON 键名，必须保持英文）。
- `Config\ConfigUI.cs` / `RebornUI\Settings\SettingsWindow.Commands.cs` 的帮助文本里的命令名 `on` / `off`（解析器只认 `ON` / `OFF`）。
- `GenerateNodeName` 里的 `"Config"` 后缀（用于剥掉类型名后缀，必须匹配英文类型名）。
- 斗兽模块自带的 17 条英文 CastHints（与国服版对同类提示的处理一致）。

#### 3.1 与国服二进制逐条对齐（副本名 / Boss 名 / 术语）

首轮本地化是「英 → 中」批量映射，会把国服**仍保留英文**的专有名词、枚举描述、策略选项名翻成自造中文，同一英文在不同位置的译法也会不一致。已按 `Type::Method` 级的 LDSTR 对齐（`_work\compare-strings*.py` + CN 二进制字符串表 `_work\str2-cn.txt`）逐条回滚或改写：

- 副本名 / Boss 名：全部来自 Lumina Excel（`ModuleViewer.BuildModuleInfo` → `ContentFinderCondition` / `BNpcName` / `Fate` / `DynamicEvent`），源码层不再有任何硬编码名称表；`LuminaSheet<T>()` 改为 `Language.ChineseSimplified` 后直接读国服译名。
- 策略与术语：`Targeting` 系列 `[Option]` 描述、`TargetingRenderer` 四个单选项、`OffensiveStrategyRenderer` 的「自动 / 禁用 / 强制」、各职业 `Define(SharedTrack.Targeting).As<T>("Targeting", ...)` 的 track 名（曾被误译成「目标选择」）、`[Option("Disabled")]`。
- 命令帮助表（`ConfigUI.cs` / `SettingsWindow.Commands.cs`）：与国服逐条同文。
- 模块界面（`ModuleViewer` / `SupportedFights`）：模块开关提示、筛选提示、成熟度标签、空状态文案。
- 其它：回放 `All` / `Current plan was not modified`、深宫 `Obstacle map missing` / `Wrong resolution`、`MaterialUI` 状态、目录错误提示。

对齐结果（`_work\str-diff*.tsv`，按 `Type::Method` 全量比对 6 913 个共有方法的 LDSTR）：

| 类别 | 首轮 | 最终 |
| --- | --- | --- |
| `ZHoverEN`（国服是英文、我们翻了） | 142 | **0** |
| `ZHdiffZH`（两边都中文但译法不同） | 55 | **6** |
| `ENleftZH`（国服是中文、我们漏翻） | 10 | **0** |

剩余 6 条全部是有意保留或 difflib 错配：`ConfigUI::.cctor` 的 3 条是合并版新增的「近战 / 远程最大距离」帮助文本（国服对应位置是别的条目，属错配）；`UIPresetDatabaseEditor` 的预设说明里国服二进制带字面反斜杠转义（实际 UI 会多显示 `\`），保留裸引号；`AboutTab::Draw` 一条为错配。

另修一处国服版自身遗漏的分组名：`ModuleViewer.ClassifyGroup` 的 `GroupType.CastrumLacusLitore` 分支在国服二进制里仍是英文 `"Castrum Lacus Litore"`，本版改为游戏内官方译名「帝国湖岸堡攻城战」。

### 4. 国服版相对上游 7.5.8.1 的独有功能（按国服二进制逐项复刻）

国服版与上游同源但并非同一快照，以下功能只存在于国服版（及 7.5.6.17 斗兽版），上游 7.5.8.1 缺失，已全部补齐：

| 功能 | 位置 | 说明 |
| --- | --- | --- |
| 近战/远程分开的最大距离 | `AI\AIConfig.cs`、`AI\AIBehaviour.cs`、`AI\AIManagementWindow.cs`、`AI\AIManager.cs` | 上游只有单个 `MaxDistanceToTarget = 2.6`；国服拆成 `MaxDistanceToTargetMelee = 1`（坦克/近战）与 `MaxDistanceToTargetRanged = 15`（远程/治疗），并新增 `GetMaxDistanceToTarget(Role)`；命令 `/bmr ai maxdistancetargetmelee X`、`maxdistancetargetranged X` |
| AEAssist 联动 | `Framework\AEAssist.cs`、`BossModule\AIHintsBuilder.cs`、`Framework\Plugin.cs` | 读取 AEAssist 的期望身位（`AEAssist.GetDesiredPositional`）写入 `RSRDesiredPositional`（RSR 优先），并在危险 AoE/Pyretic 前调用 `AEAssist.TriggerSpecialStateWithDuration(NoCasting, ...)` 停止读条 |
| AoE 对外广播 IPC | `Framework\AOEIPC.cs`、`BossModule\MiniArena.cs`、`BossModule\BossModule.cs`、`BossComponent.cs`、`Components\GenericAOEs.cs`、`Components\StackSpread.cs`、`Framework\IPCProvider.cs` | `MiniArena` 绘制时记录所有图形（`DrawnZones`，按组件 `SetBatch` 分批），`AOE.Active` IPC 汇总场地图形 + 分摊/分散 + 狙杀 + 共享坦克buster + 击退，输出 JSON（`AOEIPCDto`/`AOEIPCShapeType`）给外部插件 |
| 深宫：队伍中自动使用万化药 | `Modules\Global\DeepDungeon\Config.cs`、`AutoClear.cs` | 新增 `AutomaticPomanderInParty` 选项；同时通过 `PalacePal.Ipc` 拉取本层陷阱坐标刷新提示 |
| 异闻零式拉拉的平面炸弹反向解法 | `Modules\Endwalker\Criterion\C03AAI\C032Lala\C032LalaConfig.cs`、`PlanarTactics.cs` | 新增 `PlanarTacticsReverse` 配置项，切换安全区取角的旋转方向 |
| 回放记忆 | `Replay\ReplayMemory.cs`、`Replay\ReplayManagementConfig.cs` | 新增 `RememberReplays` / `RememberReplayTimes` / `ReplayHistory` 配置项（国服版中为半成品：仅存在配置节点，无运行时消费点，此处如实保留） |
| Lumina 中文语言层 | `Framework\Service.cs` | `LuminaSheet<T>()` 由 `Language.English` 改为 `Language.ChineseSimplified`，否则国服客户端取不到副本名/技能名 |
| 最低成熟度默认值 | `BossModule\BossModuleConfig.cs` | `MinMaturity` 默认值由 `Contributed` 改为 `WIP`，与国服版一致（否则大量开发中模块不会自动加载） |

### 5. 斗兽版里「斗兽之外」的内容（博兹雅等区域的增强）

斗兽版自身 `manifest.json` 的 `Changelog` 写明：`完善博兹雅南方战线 CE 与遭遇战的机制绘制和 AI 避让，新增 2 个 CE 与 2 个遭遇战模块（感谢 duyaxxx）`。这部分与斗兽无关，但确实只存在于斗兽版，已逐项移植：

**新增 4 个模块**（`Modules\Shadowbringers\Foray\`）

| 文件 | 类型 | GroupType / GroupID / NameID | 内容 |
| --- | --- | --- | --- |
| `CriticalEngagement\CE43OnSerpentsWings.cs` | CE | `CriticalEngagement` / 778 / 17 | 以 `OID.ElectricFence` 为主目标的机制绘制与 AI 避让 |
| `CriticalEngagement\CE61LeanMeanMagitekMachines.cs` | CE | `CriticalEngagement` / 778 / 27 | 以 `OID.MagitekInfantry` 为主目标 |
| `Skirmish\ImAMechanicalMan.cs` | 遭遇战 | `ForayFATE` / 735 / 1620 | 南方战线遭遇战 |
| `Skirmish\OfSteelAndFlame.cs` | 遭遇战 | `ForayFATE` / 735 / 1626 | 含子模块 `OfSteelAndFlameSartauvoir`（`OID.Sartauvoir`） |

移植前已核验这 4 个 `(GroupType, GroupID, NameID)` 在 7.5.8.1 中均未被占用，且模块只依赖主线 API（`Components.BaitAwayCast` / `GenericAOEs` / `SimpleAOEs` / `SimpleKnockbacks` / `GenericRotatingAOE` / `StackWithCastTargets` / `StatusDrivenForcedMarch` / `ProximityAOEs`）。

**10 个 CE 的机制与 AI 增强**（用斗兽版实现覆盖主线的简化版）

`CE11ShadowOfDeathHand` / `CE13KillItWithFire` / `CE21FinalFurlong` / `CE22TheHuntForRedChoctober` / `CE23FiresOfWar` / `CE32RiseOfTheRobots` / `CE42FromBeyondTheGrave` / `CE53HereComesTheCavalry` / `CE54NeverCryWolf` / `CE64FeelingTheBurn`。

以 `CE42FromBeyondTheGrave` 为例，斗兽版比主线多出：`ElectricFence` 的保留外边界甜甜圈与致命地板绘制、完整的 `GallowsMarch` 行进 AI（6 m/s、5° 步进搜索 72 次、`SDInvertedCircle`/`SDCapsule` 禁区、`DesiredFacing`/`ForcedMarchImminent` 驱动）、带分散评分的 `Aethertide`、`PurifyingLight` 的事件清理，以及冲刺技能的临时屏蔽与恢复。

**4 个黎明之途 FATE 增强**

`Modules\Dawntrail\Foray\FATE\` 下的 `InconstantGardener`、`Thunderregnum`、`GaleForceEncounter`、`AllureOfTheOccult`。

**开放世界 FATE 动态场地**（`BossModule\SimpleBossModule.cs`）

`OpenWorldFate` 改为按 `ClientState.ActiveFate` 实时追踪 FATE 中心与半径，`Arena` 跟随 FATE 移动；并根据障碍图 `PixelSize` 自动选择 `ArenaBoundsCircle` 分辨率（>60 m 取 2、>30 m 取 1、否则 0.5），避免大地图 FATE 的场地判定失真。

**明确不移植的斗兽版差异**

| 差异 | 理由 |
| --- | --- |
| 15 个黎明之途 CE 的斗兽版实现（CE201FamiliarTactics 等新命名） | 与主线是同一批 CE 的两种实现，`NameID` 49–63 与 OID 一一对应；主线为 `Verified`/上游作者版本，斗兽版为 `Contributed` 自测版，保留主线 |
| 4 个黎明之途 FATE（CrescentFan / CrescentGremlin / NH110 / NH111） | 其 `NameID` 是复制模板未改（与主线已有 FATE 冲突，NH111 与主线 `ShorelineShowdown` 同 OID 同 NameID） |
| `ForkedTowerMagic` 的 FTMN4Index / FTMN2SwordDancer | 斗兽版是带「继续测试」注释的自测版，主线为 `Verified` 正式版且体量更大 |
| `Pathfinding\NavigationDecision.cs` 的 `IncrementalBuilder` + `MinSafeGoalFraction` | 属寻路引擎改动，需同步修改 `AIBehaviour` / `NormalMovement` 的调用方式，风险高于收益，暂不并入 |
| `Util\ShapeDistance\KnockbackInAABBSquare.cs` 新增类、`ManualActionQueueTweak` 的 `Clear()`/`IsRSREnabled()` | 全库无调用点，纯死代码 |
| `Debug\DebugCollision.cs` 的按楼层导出碰撞 | 调试工具，不影响游戏内行为 |

### 6. 与 7.5.6.21 博兹雅版的同步

来源：[duyaxxx/BossmodRebornCN](https://github.com/duyaxxx/BossmodRebornCN) 的分支 `codex/bzy-ce-fate-updates`（提交 `005e2847`，「Improve Bozja CE and FATE drawing and AI avoidance」，19 个文件）。该分支的模块清单与 7.5.8.1/7.5.8.2 完全一致（`Shadowbringers.Foray` 下 61 vs 60，唯一差异是内部测试类 `CE61LeanMeanMagitekMachinesInProgress`），因此**没有新增模块**，全部是已有模块的机制绘制与 AI 避让增强，已用该版实现覆盖：

`Modules\Shadowbringers\Foray\CriticalEngagement\` 下 `CE11ShadowOfDeathHand`、`CE12BayingOfHounds`、`CE13KillItWithFire`、`CE21FinalFurlong`、`CE22TheHuntForRedChoctober`、`CE23FiresOfWar`、`CE24PatriotGames`、`CE32RiseOfTheRobots`、`CE34TrampledUnderHoof`、`CE42FromBeyondTheGrave`、`CE43OnSerpentsWings`、`CE51ThereWouldBeBlood`、`CE53HereComesTheCavalry`、`CE54NeverCryWolf`、`CE61LeanMeanMagitekMachines`、`CE62LooksToDieFor`、`CE64FeelingTheBurn`，以及 `...\Foray\Skirmish\` 下 `ImAMechanicalMan`、`OfSteelAndFlame`。

其中相对 7.5.6.17 斗兽版再增强的部分：

| 模块 | 增强内容 |
| --- | --- |
| `CE12BayingOfHounds` | `TailBlow` 用 `Arena.Bounds.ClipCone(...)` 把扇形裁剪到场地边界后以 `Arena.AddComplexPolygon(clipped, Colors.Danger, 2f)` 描边，贴着场地边缘的小块残留区域也能看清 |
| `CE24PatriotGames` | `LightningRod` 新增 `CanSoak(actor)`（坦克且 HP ≥ 90% 才可踩塔），非可踩时用 `hints.AddForbiddenZone(new SDCircle(tower.Position, 8f))` 禁止 AI 靠近 |
| `CE51ThereWouldBeBlood` | 新增 `ElectricFence` 组件（`OID.ElectricFence = 0x1EB176`）绘制带电地板甜甜圈；场地半径由 25 m 扩为 `ArenaRadius = 30f`（`SafeRadius = 25f` 仍用于开怪判定） |
| `CE62LooksToDieFor` | 同款 `ElectricFence`（`OID.ElectricFence = 0x1EB180`，`SafeRadius = 20f` / `ArenaRadius = 30f`），场地由 20 m 扩为 30 m |

为支撑上述绘制，`BossModule\ArenaBounds.cs` 新增了形状裁剪 API（与 7.5.6.21 同名同语义，实现基于本版已有的 `Shape` / `PolygonClipper`）：

```csharp
public readonly PolygonClipper Clipper = new();
public RelSimplifiedComplexPolygon Clip(ReadOnlySpan<WDir> poly);
public RelSimplifiedComplexPolygon Clip(RelSimplifiedComplexPolygon poly);
public WDir[] CircleVertices(WDir centerOffset, float radius);
public WDir[] ConeVertices(WDir centerOffset, float innerRadius, float outerRadius, Angle centerDirection, Angle halfAngle);
public RelSimplifiedComplexPolygon ClipCircle(WDir centerOffset, float radius);
public RelSimplifiedComplexPolygon ClipCone(WDir centerOffset, float innerRadius, float outerRadius, Angle centerDirection, Angle halfAngle);
```

**「支持的战斗」里的分组名**（`Config\ModuleViewer.cs`）按对照关系统一为：

| 7.5.6.21 博兹雅版 | 本版 |
| --- | --- |
| 女王古殿 / 零式女王古殿 | 女王古殿 / 零式女王古殿（走 `ContentFinderCondition` 中文层，无需硬编码） |
| Castrum Lacus Litore | 帝国湖岸堡攻城战 |
| The Dalriada | 旗舰达尔里阿达号 |
| 南方博兹雅战线 FATE / 扎杜诺尔高原 FATE | 南方博兹雅战线危命任务 / 扎杜诺尔高原危命任务 |
| 南方博兹雅战线 CE / 扎杜诺尔高原 CE | 南方博兹雅战线紧急遭遇战 / 扎杜诺尔高原紧急遭遇战 |
| 南方博兹雅战线 Duel / 扎杜诺尔高原 Duel | 南方博兹雅战线单挑 / 扎杜诺尔高原单挑 |

内容类型 `Quantum` 由英文改为「深想战」（`Customize(BossModuleInfo.Category.Quantum, …, "深想战")`）。

### 7. 与上游 7.5.8.2 的同步

上游 7.5.8.2 只包含一个修复（[PR #1395](https://github.com/FFXIV-CombatReborn/BossmodReborn/pull/1395)「Fix for null hooking」）：`BossMod\Util\Hook.cs` 的 `HookAddress(nint address, T detour, bool autoEnable)` 构造函数在解析出的地址为 `0` 时直接抛 `InvalidOperationException`，而不是继续 `HookFromAddress(0, ...)` 造成难以定位的静默失效。本版已同步（异常文本 `Cannot hook {typeof(T).Name}: resolved address is null. CS may need updating.`），签名扫描失败时会以明确异常暴露。

### 8. 升级到上游 7.5.8.6

以上游 `FFXIV-CombatReborn/BossmodReborn` 标签 `7.5.8.6` 为新基线，做三方合并（基线 7.5.8.1、新上游 7.5.8.6、本合并树），共处理：

- 上游新增 **31** 个文件（`Autorotation/MiscAI/PassiveAggressive.cs`、`Autorotation/Standard/StateTimeline.cs`、`Autorotation/Standard/kage/` 的 12 个 `Kage*` 策略、`Autorotation/Utility/ClassWHMUtilityEx.cs`、`Data/CrucibleID.cs`、`Framework/ContentsFinderIndicator.cs`、`C012LoneSwordmaster` 4 个文件、7 个 QuestBattle）；
- 上游修改 **119** 个文件、删除 **1** 个（`Data/PullDistance.cs`，全库无引用）；
- 冲突 **9** 个，逐一按「取上游新逻辑 + 回填本合并树增强」处理：
  - `Autorotation/MiscAI/AutoTarget.cs` —— 取上游（`MinPriorityDistance` 改方法、`Closest` 计算），保留 `if (Hints.PreserveTarget) return;`；
  - `Autorotation/Standard/xan/Casters/RDM.cs` —— 取上游（`Unlocked(AID.Verflare/Verholy)` 守卫），仅保留 3 条国服确有中文的 `[PropertyDisplay]`；
  - `Autorotation/Utility/ClassSCHUtilityEx.cs` —— 取上游（本树差异仅为 BOM）；
  - `BossModule/BossModuleConfig.cs` —— 保留中文文案，合入上游新增 `ShowDutyFinderIndicator`；
  - `Framework/Plugin.cs` —— 取上游（新增 `ContentsFinderIndicator` 生命周期），回填 `AEAssistModule` 字段/初始化/释放与 `ClearTargetID` 清目标逻辑；
  - `RebornUI/Settings/SettingsLayout.cs` —— 保留中文分组，合入上游 `ShowDutyFinderIndicator` 字段；
  - `Replay/Analysis/ClassDefinitions.cs` —— 保留中文，合入上游 `Mean` 类与「生效延迟」统计；
  - `Replay/Visualization/EventList.cs` —— 保留中文，合入上游 Shift 相对时间轴；
  - `Util/Hook.cs` —— 取上游（7.5.8.6 已自带空地址保护）。

本地化回灌：三方合并后上游英文覆盖了 **780 条**国服中文文案，按国服 7.5.8.6 二进制的 LDSTR 序列逐条回灌（首轮 767 处、次轮 118 处、三轮 19 处），收敛到：

| 类别 | 合并前 | 合并后 | 说明 |
| --- | --- | --- | --- |
| `ENleftZH`（国服中文、本版英文） | 780 | **4** | 余 4 条为 `PassiveAggressive` 的 track 显示名（上游 7.5.8.6 的 `Define().As<T>()` 已无 displayName 参数）与 2 条 QuestBattle 目标名 |
| `ZHdiffZH`（双方中文、译法不同） | 11 | **9** | 3 条为本版刻意去掉空格的博兹雅分组名、3 条为本版新增功能的帮助文案、2 条尾随空格、1 条 diff 错配 |
| `ZHoverEN`（国服英文、本版中文） | 2 | 345 | 本版比国服多中文化的纯显示文本（策略 track 名、调试/回放表头），不影响功能 |

`ContentsFinderIndicator` 的中文配置项文案（「在任务搜索器中标记已支持的副本」）随上游新功能一并落地。

### 9. 升级到上游 7.5.8.13

以上游 `FFXIV-CombatReborn/BossmodReborn` 标签 `7.5.8.13` 为新基线（7.5.8.6 → 7.5.8.13），再次做三方合并（基线 7.5.8.6、新上游 7.5.8.13、本合并树）：

- 上游新增 **150** 个文件、修改 **867** 个、删除 **4** 个；
- 删除的 4 个：`Modules/Dawntrail/Unreal/Un2Shinryu/` 的 3 个文件（上游移除该幻巧战模块）、`Modules/Global/CrucibleOfTheUnbroken/02SecondBoard/LooserfroxInkyjots.cs`（上游把拼写更正为 `LoosefroxInkyjots.cs`，新文件已随上游带入）；
- 冲突 **132** 个，按类型分别处理：
  - **71 个**三方合并无冲突，直接采用合并结果（上游新逻辑与本树增强落在不同位置）；
  - **32 个**斗兽棋盘子模块（`Modules/Global/CrucibleOfTheUnbroken/`）：取上游 7.5.8.13 版本（本次上游对棋子有 2 521 行改进，并已自行补上 `GroupID = 1088…1092`），再逐文件补回 `Expansion = BossModuleInfo.Expansion.Dawntrail`。上游此时从 41 个棋子增至 **43** 个（新增 `KingAhrimanPiece`，并把 `LooserfroxInkyjots` 更正拼写）；
  - **22 个**非博兹雅冲突文件：取上游新版，再回填本树的功能改动（`Service.LuminaSheet` 走 `ChineseSimplified`、`ReplayManagementConfig` 的 `RememberReplays` / `RememberReplayTimes` / `ReplayHistory`、`SettingsLayout` 的近战/远程最大距离两项、`AIConfig` 拆分后的字段引用等）；
  - **6 个**博兹雅 CE 冲突（`CE21` / `CE23` / `CE51` / `CE53` / `CE54` / `CE62`）：逐行合并 —— 保留本树的 `SafeRadius` / `SafeHalfSize` / `ArenaRadius` 常量与 AI 增强，同时接受上游的 `Raid.Player() is Actor player` 空引用保护；`CE23` 的 `CantTouchThis` 上游已重写（含完整 `AddAIHints`），整体取上游。

本地化回灌（对照国服 7.5.8.13 二进制 LDSTR 序列）：

| 类别 | 合并后 | 回灌后 | 说明 |
| --- | --- | --- | --- |
| `ENleftZH`（国服中文、本版英文） | 1 185 | **320 → 已补 90 条安全项** | 首轮 741 条映射替换 1 356 处；次轮仅收录「国服侧该英文出现 ≤2 次」的 90 条（125 处），其余 214 条为国服自身在多数位置保留英文的术语（如 `Raidwide` 在国服出现 1 152 次英文），不强行回灌 |
| `ZHdiffZH`（双方中文、译法不同） | 8 | **8** | 均为本版刻意保留项（博兹雅分组名去空格、新增功能帮助文案等） |
| `ZHoverEN`（国服英文、本版中文） | 332 | 2 254 | 本版比国服多中文化的战斗提示文本（如「躲开范围攻击！」「踩塔！」「首领消失」）。国服 7.5.8.13 在大量 `*States` 的 hint 上仍保留英文，本版维持既有中文提示，属纯显示差异，不影响功能与分组 |

新增依赖：`RebornMaterial` 7.5.8.7、`TerraFX.Interop.Windows` 10.0.28000（与上游 7.5.8.13 的 `csproj` 一致），随附 `RebornMaterial.dll` 387 072 B 与国服版同源。

### 10. 升级到上游 7.5.8.15

以上游 `FFXIV-CombatReborn/BossmodReborn` 标签 `7.5.8.15` 与国服本地化版 7.5.8.15 为新基线（7.5.8.13 → 7.5.8.15），三方合并（基线 7.5.8.13、新上游 7.5.8.15、本合并树）：

- 冲突文件按类型分别处理：博兹雅 CE / FATE、斗兽奇弈、框架层（`AIConfig` / `AIManager` / `AIBehaviour` / `AIManagementWindow` / `AIHintsBuilder`）等逐项对齐上游新结构，再把本树的独有功能与中文化回灌进去。
- **斗兽奇弈（Crucible of the Unbroken）改为直接采用上游原生实现**：上游 7.5.8.15 已自带 `Modules/Dawntrail/Foray/Crucible/`（38 个文件、45 个 `XBMB01–45` 模块，`Category = CrucibleOfTheUnbroken`、`GroupType = CrucibleOfTheUnbroken`、`GroupID = 1088…1092`，机制拆分更细、`XBMBattles.cs` 52 271 B，中文提示 11 885 字，数据源为「斗兽技能机制资料.xlsx」）。因此删除旧的 `Modules/Global/CrucibleOfTheUnbroken/`（43 个文件：45 个 XBMB 早期版 + 41 个棋盘子模块）。
  - 理由：两套模块使用相同的 `(GroupType, GroupID, NameID)` 键，共存会触发 33 对 `BMSG005` 重复注册警告，且运行时按注册顺序只保留第一套（行为不确定）。上游的 `NameID` 已校正为官方 `BNpcName` 行号（旧移植为早期占位值），并且不再保留独立棋子类，`BoneBishop` 等棋子的机制已并入对应的 `XBMB` 模块。
  - 删除后构建 **0 警告 0 错误**，此前 33 条 `BMSG005` 全部消失。
- 国服本地化回灌（按上游 7.5.8.15 新增文案逐条补齐）：`Config/ConfigUI.cs`（`自动移动命令：`）、`AI/AIManager.cs`（`/bmrai` 帮助表 36 条中文）、`AI/AIControls.cs`（`自动移动`、`AI 自动循环预设`）、`AI/AIConfig.cs`（远近战拆分字段的中文 `PropertyDisplay`）、`AI/AIManagementWindow.cs`（全中文界面）、`RebornUI/Settings/SettingsLayout.cs`（`提示预览`、「仅身位」横幅）、`RebornUI/Settings/SettingsWindow.Commands.cs`（命令卡标题 `自动移动`）、`BossModule/BossModuleConfig.cs`（`雷达窗口透明背景`、`提示文字加粗`、`文字描边`）、`Modules/Endwalker/Ultimate/DSW2/DSW2Config.cs`（3 条策略项）。

以下为本版保留的国服/斗兽/博兹雅独有内容（逐项核验仍在）：

| 特性 | 位置 | 状态 |
| --- | --- | --- |
| 近战/远程到目标最大距离拆分 | `AI/AIConfig.cs` 的 `MaxDistanceToTargetMelee` / `MaxDistanceToTargetRanged` / `GetMaxDistanceToTarget(Role)` | 保留（上游只有单一 `MaxDistanceToTarget`） |
| `/bmrai maxdistancetargetmelee`・`ranged` 命令 | `AI/AIManager.cs` | 保留（`MAXDISTANCETARGET` 双写两者） |
| 一次性选敌保持 | `AI/AIBehaviour.cs` 的 `hints.PreserveTarget` | 保留 |
| 强制行军预判接进 AI 移动 | `hints.ForcedMarchImminent` | 保留 |
| AEAssist 联动 | `BossModule/AIHintsBuilder.cs` 的 `_ae` | 保留 |
| AOE 广播 IPC | `BossModule/BossModule.cs` 的 `CaptureExternalZones` / `DrawArenaMechanics` | 保留 |
| 场地裁剪绘制 | `BossModule/ArenaBounds.cs` 的 `ClipCone` 等 | 保留 |
| 博兹雅 2 CE + 2 遭遇战 | `CE43OnSerpentsWings` / `CE61LeanMeanMagitekMachines` / `ImAMechanicalMan` / `OfSteelAndFlame` | 保留 |
| 博兹雅 CE 机制增强 | `CE11` / `CE13` / `CE21` / `CE22` / `CE23` / `CE32` / `CE42` / `CE53` / `CE54` / `CE64` | 保留 |
| 危命任务动态场地 | `BossModule/SimpleBossModule.cs` 的 `OpenWorldFate` | 保留 |
| 深想战 / 帝国湖岸堡攻城战 / 旗舰达尔里阿达号 等译名 | `Config/ModuleViewer.cs` | 保留 |

### 11. 升级到上游 7.5.8.21（国服 7.5.8.19 本地化）

以上游 `FFXIV-CombatReborn/BossmodReborn` 标签 `7.5.8.21` 与国服本地化版 7.5.8.19 为新基线（7.5.8.15 → 7.5.8.21），三方合并（基线 7.5.8.15、新上游 7.5.8.21、本合并树）：

- 上游 7.5.8.15 → 7.5.8.19 完成目录大重构：`BossMod/AI`、`BossModule`、`RebornUI`、`Framework` 等整合为 `Automation/`、`Encounters/`、`Rendering/`、`Plugin/`、`UI/` 等新目录；并按 `git diff -M` 的重命名映射迁移本合并树的全部历史功能。
- 上游 7.5.8.21 引入 `Loc` 本地化系统：`BossMod/Localization/Loc.cs`、`Localization/*.json`、`BossMod.SourceGen/LocalizationKeys.cs`、`Localization/Export.cs`。源码中的 `Loc.T/F/N` 参数与 `ConfigDisplay`/`PropertyDisplay` 等文本保持英文 key，中文翻译统一放在 `Localization/zh-Hans.json`。本轮合并版 `en.json` 与 `zh-Hans.json` 均为 1599 个 key，键集完全一致、无缺失。
- 保留全部历史合并内容与中文：AEAssist 联动、AOE.Active 广播 IPC、PalacePal 陷阱刷新 + 自动万化药、回放记忆、斗兽奇弈（上游原生 `Modules/Dawntrail/Foray/Crucible/`）、博兹雅新增 2 CE + 2 遭遇战与 10 个 CE 增强、4 个黎明之途 FATE 增强、危命任务动态场地、`PreserveTarget`/`ClearTargetID`/`DesiredFacing`/`ForcedMarchImminent`/`LockedFacing`、`MinMaturity = WIP` 等；近战/远程最大距离拆分改为上游 7.5.8.21 的 `DistanceThresholds` / `TargetDistanceRange`（保留旧配置 `MinDistance`、`MaxDistanceToTarget` 迁移）。
- 针对本轮用户指出的漏翻逐项补齐（优先国服 7.5.8.19 译法）：
  - 导航栏 `Colors` → **颜色**、`Replays` → **回放**；
  - 「支持的战斗」：`Global` → **通用**、`Uncategorized` → **未分类**（`ModuleViewer.EnsureInitialized` 中自定义）；
  - `Replay Management` → **回放管理**、`Replay settings` → **回放设置**、`Supported fights` → **支持的战斗**；
  - **整个 Replays 界面**：`ReplayDetailsWindow`、`ReplayTimelineWindow`、`ReplayRadarWindow`、`EventFeed`、`ColumnPlayerActions`、`ColumnPlayerDetails`、`ColumnPlayerGauge`、`ColumnEnemiesDetails`、`IPCList`、`OpList`、`ReplayLibrary`、`ReplayManagementWindow`、`ReplayManager`、`ReplayUploader`、`AnalysisManager`、`ReplayRecorder` 中硬编码英文已汉化并复查（`_work/replay_ui_extract.py` 仅剩品牌名、协议标识与已含中文的条目）。
- 版本号同步为 **7.5.8.21**（csproj `Version`/`AssemblyVersion`、`manifest.json`、DalamudPlugins 仓库 `pluginmaster.json` 中的 BossModReborn 条目）；BossModRebornCN-SP 仓库不再保留 `pluginmaster.json`。
- Release 构建 0 警告 0 错误。完整汉化流程见 [`汉化方案.md`](汉化方案.md)。

### 12. 升级到上游 7.5.8.35（国服 7.5.8.35 本地化）

以上游 `FFXIV-CombatReborn/BossmodReborn` 标签 `7.5.8.35` 与国服本地化版 7.5.8.35 为新基线（7.5.8.21 → 7.5.8.35），三方合并（基线 7.5.8.21、新上游 7.5.8.35、本合并树）：

- 上游本轮改动 197 个文件 / 31 个提交：配置系统重构（新增 `[ConfigKey("...")]` 属性与 `/bmr cfg` 命令及 `Config/ConfigCommand.cs`、`ConfigNodeState.cs`、`ConfigRoot.cs`、`ConfigFiles.cs`）、`Ch01CloudOfDarknessWTFDIG` 策略、`Ex7Doomtrain` / `T07Doomtrain` / `Q1FinalVerse` / `Ex7Leviathan` / `M10NDaringDevils` 机制更新、`RebornMaterial` 升级至 7.5.8.28。
- 冲突解决原则：配置类冲突保留上游新增的 `[ConfigKey("...")]`、`[AllowTransparency]` 与新增属性，同时保留本合并版已汉化的 `ConfigDisplay` / `PropertyDisplay` 文本；`Ex7DoomtrainStates` / `T07DoomtrainStates` / `Q1FinalVerseStates` / `ConfigRoot` 取上游新逻辑后再按国服 7.5.8.35 译文补汉化；`SimpleBossModule` 保留本合并版危命任务动态场地覆盖；`CE62LooksToDieFor` 保留 `ElectricFence` 组件并合入上游新的 `Thundercall`；`Plugin.cs` 同时保留 `_ae.Dispose()` 与 `Service.Config.Flush()`；自建 `C032LalaConfig` 补 `[ConfigKey("encounter.c032lala")]`。
- 本地化来源：优先国服 7.5.8.35 DLL 内嵌 `zh-Hans.json`（`_work\cn-75835\zh-Hans.embedded.json`）；新增的硬编码界面/提示/机制文案按国服 7.5.8.35 反编译源码中的中文或历史译法补齐（配置命令提示、Ex7/T07/Q1 状态、WTFDIG 备注与位置提示、Ex7Leviathan、M10NDaringDevils 等）。`Loc.T/F/N` 与 `[ConfigDisplay]` / `[PropertyDisplay]` 等文本走 `Localization/zh-Hans.json`。
- 本轮 `en.json` 与 `zh-Hans.json` 均为 1626 个 key，键集完全一致、missing 0 / extra 0，占位符校验 0 处不符；用户指定的 `Colors`（颜色）、`Replays`（回放）、`Global`（通用）、`Uncategorized`（未分类）以及整个 Replays 界面的汉化保持有效。
- 版本号同步为 **7.5.8.35**（csproj `Version` / `AssemblyVersion`、`manifest.json`）；Release 构建 0 警告 0 错误（`_work\build-75835-3.log`）。

## 版本号说明

插件版本为 **7.5.8.35**（跟随上游源码基线；本地化对齐国服 7.5.8.35），`BossModReborn.json` 的 `AssemblyVersion` 与 DLL 的 `AssemblyVersion` / `FileVersion` 为 `7.5.8.35`，`ProductVersion` 为 `7.5.8.35+12c1739e`（上游提交哈希）。

卫月的 `PluginManifest.AssemblyVersion` 是 `System.Version` 类型，最多 4 段，因此不能使用 `7.5.8.1.1` 这类五段版本号（清单反序列化阶段会抛异常导致插件无法加载；MSBuild 的 `<Version>` 同样只接受 4 段，写成 5 段会让 NuGet 还原静默失败）。

## 斗兽模块在「支持的战斗」里的归类

初版合并时 XBMB01–45 的 `ModuleInfo` 写的是 `Category = Foray`、`GroupType = None`，因此全部落进「未分组」。现已改为与棋盘子模块一致的归类：

- `Category = BossModuleInfo.Category.CrucibleOfTheUnbroken` → 栏目名「驯兽师」（`ModuleViewer.EnsureInitialized` 中 `Customize(Category.CrucibleOfTheUnbroken, contentType.GetRow(40u), "驯兽师")`）。
- `GroupType = BossModuleInfo.GroupType.CrucibleOfTheUnbroken` → `GroupKey`/`ClassifyGroup` 走 `ContentFinderCondition` 分支，组名取 CFC 行名并去掉 ` Of the Unbroken` 后缀。
- `GroupID` 按 `XBMBattles.cs` 中每组上方的注释（`// 第 N 组（斗兽奇弈 [高段] 第X盘）`）分配：第一盘 1088、第二盘 1089、第三盘 1090、斗兽奇弈高段第一盘 1091、高段第二盘 1092 —— 与 `Modules\Global\CrucibleOfTheUnbroken\01FirstBoard`…`05SecondMasterBoard` 使用的 CFC 行完全一致。

结果：45 个斗兽模块按盘分成 5 组，全部显示在「驯兽师」栏目下。

### 与棋盘子模块合并成同一批分组（7.5.8.13 及更早的历史说明）

棋盘子模块（`Modules\Global\CrucibleOfTheUnbroken\` 下 41 个模块）原本不写 `Expansion`，由 SourceGen 按命名空间第二层推断成 `Expansion.Global`（值 6）。而 `ModuleViewer` 的分组键是 `(expansion, category, groupId)`，于是同样 5 个 CFC 行被拆成两批共 10 个分组；又因为 `EnsureInitialized` 只对 `RealmReborn…Dawntrail` 调用过 `Customize(Expansion…)`，`Expansions[6].icon == 0`，这批分组的行首扩展图标显示为「？」。

修复：给全部 41 个棋盘子模块显式补 `Expansion = BossModuleInfo.Expansion.Dawntrail`（与 XBMB 一致），分组键合流为 `(Dawntrail, CrucibleOfTheUnbroken, 1088…1092)`。

验证（读 SourceGen 生成的 `GeneratedRegistries.BossModules.g.cs`，统计 `GroupType == 18` 的 Info 构造）：

| Expansion | Category | GroupID | 模块数 |
| --- | --- | --- | --- |
| 5 (Dawntrail) | 22 (CrucibleOfTheUnbroken) | 1088 | 12 |
| 5 | 22 | 1089 | 13 |
| 5 | 22 | 1090 | 16 |
| 5 | 22 | 1091 | 20 |
| 5 | 22 | 1092 | 25 |

即 **5 个分组键**（此前为 10 个），合计 86 个模块（45 个 XBMB + 41 个棋子）。运行时按 `PrimaryActorOID` 先注册者胜，被 XBMB 遮蔽的棋子不会出现在列表里，每组显示 XBMB 模块 + 该盘未被覆盖的棋子模块。分组图标取 `Expansions[Dawntrail].icon`（61880）与 `Categories[CrucibleOfTheUnbroken].icon`（`ContentType` 行 40），不再出现「？」。

## 已知行为

- 从 7.5.8.15 起斗兽奇弈由上游原生实现（`Modules/Dawntrail/Foray/Crucible/`）独占，不再有早期移植的棋盘子模块共存，**编译期 0 条 `BMSG005`**。
- `RebornMaterial.dll` 与上游 7.5.8.35 的 `csproj` 引用一致（RebornMaterial 7.5.8.28）。

## 复现构建

```powershell
$env:HTTP_PROXY='http://127.0.0.1:10853'; $env:HTTPS_PROXY='http://127.0.0.1:10853'
dotnet build "BossModReborn\BossMod\BossModReborn.csproj" -c Release -p:Platform=x64 `
  -p:DalamudLibPath="$env:APPDATA\XIVLauncherCN\addon\Hooks\dev\"
```

- SDK：.NET 10（`net10.0-windows10.0.26100.0`），Dalamud API Level 15。
- `DalamudLibPath` 必须指向国服运行时目录 `%APPDATA%\XIVLauncherCN\addon\Hooks\dev\`。
- 输出目录 `BossModReborn\BossMod\bin\x64\Release\`，即上表 5 个文件。
