# Changelog

本文件记录本 fork（`ccent-coollection/Terraria-Map-Editor`）相对上游 TEdit 的改动。
上游版本基线：TEdit 5.1.0（源码快照 `820987e`）。

## [5.1.0-port145.1] - 2026-12-24

面向 **tModLoader 1.4.4.9（世界版本 279）+ Port145（1.4.5.8 Backport Meow）** 的专用化适配。

### 新增

- **Port145 种子桥接**：读写 `.twld` 中 `modData` 段的 `Port145/GSeedCoreSystem` 条目
  （`data.skyblock` 布尔、`data.seeds` 秘密种子 key 列表），修复在编辑器中勾选空岛/秘密种子
  后保存无效的问题。
- **Port145 种子映射表**：`src/TEdit.Terraria/Data/port145Seeds.json`，覆盖 Port145 v0.2.12
  的 37 个秘密种子（key → 中文名）。
- **世界属性面板 Port145 种子区**：空岛开关 + 37 个秘密种子多选，附地形类种子生效边界提示。
- 文档：`docs/port145-adaptation.md`（适配范围、机制、不可兼容边界、验证标准）。

### 改动文件

新增：

- `src/TEdit.Terraria/TModLoader/Port145SeedData.cs`
- `src/TEdit.Terraria/Objects/Port145SeedProperty.cs`
- `src/TEdit.Terraria/Data/port145Seeds.json`
- `src/TEdit/ViewModel/Port145SeedToggle.cs`

修改：

- `src/TEdit.Terraria/TModLoader/TwldData.cs`（新增 `Port145Seeds` 字段）
- `src/TEdit.Terraria/TModLoader/TwldFile.cs`（`ParsePort145Seeds` / `WritePort145Seeds` / `ApplyPort145SeedsFromWorld`）
- `src/TEdit.Terraria/World.cs`（`LoadWorld` 镜像读取；`Save` / `SaveAsync` 保存前回写）
- `src/TEdit.Terraria/World.Properties.cs`（`Port145Skyblock` / `Port145Seeds` 属性）
- `src/TEdit.Terraria/TerrariaDataStore.cs`（加载 `port145Seeds.json`）
- `src/TEdit.Terraria/WorldConfiguration.cs`（暴露 `Port145Seeds`）
- `src/TEdit/ViewModel/WorldViewModel.cs`（`Port145SeedToggles` 集合与刷新）
- `src/TEdit/View/Sidebar/WorldPropertiesView.xaml`（Port145 种子区 UI）

### 验证

- 测试世界：`残酷世界传说`（8400×2400，版本 279，48 个 mod）——226 种 mod 方块、33 种 mod 墙、
  809,687 个 mod 方块、1,070,009 个 mod 墙、90 个 mod 箱子、54 个 mod 方块实体、1 个 mod NPC。
- 种子 round-trip：设置 `skyblock=true` + `seeds=[roundLandmasses, vampirism]` → 保存 → 重载，
  值完全一致；用 nbtlib 独立解析保存后的 `.twld` 交叉确认 `GSeedCoreSystem` 内容正确。
- 其他 mod 数据零丢失；vanilla 方块逐格对比 0 差异；原始存档未被修改。

### 已知边界

- 地形类秘密种子（`roundLandmasses`/`errorWorld` 等）在世界生成期通过插入 GenPass 改造地形，
  TEdit 只能改标志位，不会重建已生成地形；运行时规则类种子（吸血鬼、感染、雷击等）进世界时
  由 Port145 的 `LoadWorldData` 读取并生效。

## 上游改动（fork 既有，来自快照 `820987e`）

- `63e7f8b` ci: pass explicit build version so forks without tags can package
- `4d505ea` ci: publish tag builds as releases
- `2116f11` feat: make autosave interval configurable
- `9e9fbfd` fix: close the autosave settings block
- `820987e` perf: build the NBT explorer tree lazily
