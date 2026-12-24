# Port145（1.4.5.8 Backport Meow）适配说明

本文档描述本 fork 针对 **tModLoader 1.4.4.9（世界版本 279）** 与 **Port145 v0.2.12**
（Steam 创意工坊 ID `3843118298`，显示名“1.4.5.8 移植喵 / 1.4.5.8 Backport Meow”）
所做的专用化改造。改造只以 1.4.4.9 为目标版本，不兼顾其他版本。

## 1. 问题背景

Port145 把原版 1.4.5.8 的整包内容反向移植到 tModLoader 1.4.4.9（世界版本 279），
包括空岛（Skyblock）与 37 个秘密世界种子。但 tModLoader 1.4.4.9 的世界格式
（`.wld` 版本 279）没有原版 1.4.5 的种子字段：

| | 原版 1.4.5 / 1.4.6 | Port145（1.4.4.9 / 279） |
|---|---|---|
| 空岛标志 | `.wld` header 的 `SkyblockWorld`（需版本 ≥ 302） | `.twld` 的 `modData` 条目 `Port145/GSeedCoreSystem` → `data.skyblock` |
| 秘密种子 | `.wld` 的 `Seed` 字段种子码（需版本 ≥ 328） | 同上条目 → `data.seeds`（内部 key 列表） |

TEdit 此前只识别原版高版本字段；对 279 版世界，`SkyblockWorld` 永远不会被读取（恒为 false），
`.twld` 的 `modData` 仅作为不透明 NBT 原样保留，不解析也不暴露给界面。结果是在编辑器中
勾选空岛/秘密种子并保存后，Port145 实际读取的数据没有变化，表现为“勾选没反应”。

## 2. 存储机制（来自 Port145 DLL 反编译）

Port145 的 `GSeedCoreSystem`（`ModSystem`）在 `SaveWorldData` / `LoadWorldData` 中读写：

```csharp
// SaveWorldData / SaveWorldHeader
tag["seeds"]    = SecretSeeds.Recorded.Select(s => s.Key).ToList(); // 已启用的秘密种子 key
tag["skyblock"] = true;                                            // 空岛标志

// LoadWorldData（进入世界时执行）
SecretSeeds.Skyblock = tag.GetBool("skyblock");
foreach (key in tag.GetList<string>("seeds")) { SecretSeeds.Set(...); }
```

- 数据位于 `.twld` 根级 `modData` 列表（`List<Compound>`）中：
  `{ mod: "Port145", name: "GSeedCoreSystem", data: { skyblock: Byte(0/1), seeds: List<String> } }`。
- `skyblock` 是独立布尔，不属于 37 个秘密种子；`seeds` 存的是种子内部 key（如 `roundLandmasses`）。
- 这些状态在进入世界时由 `LoadWorldData` 动态读取并应用，因此编辑器改写后保存即可生效
  （地形类种子除外，见第 5 节）。

## 3. 实现内容

### 3.1 数据层（`TEdit.Terraria`）

| 文件 | 说明 |
|---|---|
| `TModLoader/Port145SeedData.cs`（新增） | 模型：`Skyblock`、`Seeds`、`RawEntry`（保留原始 modData 条目） |
| `TModLoader/TwldData.cs` | 新增 `Port145Seeds` 字段 |
| `TModLoader/TwldFile.cs` | `ParsePort145Seeds`（从 `modData` 读取）、`WritePort145Seeds`（原地更新条目，保持列表顺序与其他条目不变）、`ApplyPort145SeedsFromWorld`（保存前从 World 回写） |
| `World.Properties.cs` | 新增 `Port145Skyblock`、`Port145Seeds` 两个 `[Reactive]` 属性 |
| `World.cs` | `LoadWorld` 读取后镜像到 World 属性；`Save` 与 `SaveAsync` 保存 `.twld` 前回写 |
| `Objects/Port145SeedProperty.cs`（新增） | 种子定义模型（key + 显示名） |
| `Data/port145Seeds.json`（新增） | 37 个秘密种子 key → 中文名映射 |
| `TerrariaDataStore.cs` | 启动时加载 `port145Seeds.json` |
| `WorldConfiguration.cs` | 暴露 `Port145Seeds` |

### 3.2 界面层（`TEdit`）

| 文件 | 说明 |
|---|---|
| `ViewModel/Port145SeedToggle.cs`（新增） | 单个秘密种子开关，`IsSelected` 直接维护 `World.Port145Seeds` |
| `ViewModel/WorldViewModel.cs` | 新增 `Port145SeedToggles` 集合；加载世界时由 `RebuildPort145SeedToggles()` 填充 |
| `View/Sidebar/WorldPropertiesView.xaml` | 世界属性面板种子区下方新增“Port145 种子”区：空岛开关、37 个秘密种子多选（WrapPanel）、地形类种子提示 |

### 3.3 无损性保证

- 只修改 `modData` 中 `GSeedCoreSystem` 这一个条目的 `data` 子标签，其余 55 个条目、`0header`、
  `tiles`、`chests`、`npcs`、`tileEntities` 等全部原样保留。
- 未修改任何种子时 `Port145Seeds` 保持原值，不产生额外写入。
- `.twld` 写入仍走原有临时文件 + 替换流程；`.wld` 的 strip/reapply 流程不受影响。

## 4. 验证

测试存档：`残酷世界传说.wld/.twld`（8400×2400，版本 279，48 个 mod）。

- 读取：`Port145Skyblock` 正确读出 `.twld` 中 `GSeedCoreSystem.data.skyblock` 的实际值；
  37 个种子映射加载成功。
- 种子 round-trip：修改为 `skyblock=true`、`seeds=[roundLandmasses, vampirism]` → 保存到副本 →
  重载 → 值完全一致。
- 交叉验证：用 nbtlib 独立解析保存后的 `.twld`，确认 `modData` 仍为 56 条、
  `GSeedCoreSystem.data.skyblock = 1`、`data.seeds = ["roundLandmasses", "vampirism"]`。
- 数据完整性：80 万+ mod 方块、107 万+ mod 墙、90 个 mod 箱子、54 个 mod 方块实体数量全部一致；
  vanilla 方块逐格对比 0 差异；原始存档 MD5 未变。

## 5. 不可兼容边界

- **地形类秘密种子**（`roundLandmasses`、`errorWorld`、`noSurface`、`extraLiquid` 等）在世界生成期
  通过 `ModifyWorldGenTasks` 插入 `Port145 Secret Seeds` 步骤改造地形。TEdit 只能修改标志位，
  不会重建已生成地形；修改后仅运行时规则类效果（`vampirism`、`worldIsInfected`、`moreLightning` 等）
  会在进入世界时生效。
- **其他版本 / 其他 1.4.5 移植模组**不在适配范围内；世界版本不是 279 或 `usedMods` 不含 Port145 时，
  种子区不提供有效数据（显示为空/关闭）。
- **mod 方块贴图**：Port145 的新增贴图运行时从本机原版 1.4.5 读取，TEdit 不打包；编辑器内显示
  依赖启发式，不影响数据读写。

## 6. 构建

```powershell
dotnet build src\TEdit.Terraria\TEdit.Terraria.csproj -c Release
dotnet build src\TEdit\TEdit.csproj -c Release
```

完整打包使用 `build.ps1 -Version "<版本>" -Channel <通道>`（需要 vpk 工具）。
