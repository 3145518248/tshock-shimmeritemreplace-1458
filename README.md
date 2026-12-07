# ShimmerItemReplace（适配 Terraria 1.4.5.8 / TShock 6.2.1）

原插件：**ShimmerItemReplace v1.2.2** by yu（羽学）。
本仓库是把原 DLL 反编译后，针对 **Terraria 1.4.5.8 + TShock 6.2.1.0** 重新适配、编译、实测通过后的源码与产物。

## 直接下载

- 成品：`dist/ShimmerItemReplace.dll`（和 `ShimmerItemReplace.pdb`）
- 放进服务器的 `ServerPlugins` 目录，重启服务器即可。
- 依赖的 MonoMod 系列 dll（`MonoMod.RuntimeDetour.dll` 等）TShock 6.2.1 自带，无需另放。

启动日志出现下面这行即加载成功：

```
[Server API] Info Plugin ShimmerItemReplace v1.2.2 (by yu、羽学) initiated.
```

## 命令（/sirc）

| 命令 | 权限 | 说明 |
| --- | --- | --- |
| `/sirc load [-d]` | `sirc.admin` | 应用配置：微光转换表 + 配方改写。`-d` 打印详细映射 |
| `/sirc reset` | `sirc.admin` | 恢复原版状态（转换表、配方、IsCrafted 系列表） |
| `/sirc reload` | `sirc.admin` | 重读配置后应用 |
| `/sirc help` | `sirc.admin` | 帮助 |

命令名与权限可在配置里改（`CommandNames` / `CommandPermission`）。
配置文件：`tshock/ShimmerItemReplace.json`，首次启动自动生成。开启 `AddToReload` 后 `/reload` 也会重载本插件。

## 功能

- `Replace`：自定义「物品 → 微光分解产物」（写 `ItemID.Sets.ShimmerTransformToItem`），`clear` 可清空某个物品的微光转换。
- `Recipe`：改写配方（产出物 / 材料 / 工作台 / 需求数量 / 是否猩红·腐化 / 是否可分解），可给配方和微光加「进度门槛」（击败某个 Boss 后才生效）。
- `/sirc reset` 会把这些改动全部还原回原版，可反复 load / reset。

## 1.4.5.8 适配要点

- `Sets.*` → `ItemID.Sets.*`；`Sets.ShimmerTransformToNPC` → `NPCID.Sets.ShimmerTransformToNPC`；
  `RequiredItemEntry` → `Recipe.RequiredItemEntry`（`Recipe.RequiredItemEntry[] requiredItemQuickLookup`）。
- **不再整体覆写 `WorldItem.GetShimmered`**：1.4.5.8 原版该方法走 `ShimmerTransforms.GetTransformToItem(type)`，
  其首选就是 `ItemID.Sets.ShimmerTransformToItem`（本插件改的表），原版还自带平台 / 月相兜底，重写反而容易漏逻辑。
  现在只保留 `Item.CanShimmer` 的 MonoMod Hook 做进度门槛。
- 去掉对 `ChatTxtMgr`、旧静态 `DbExt` 等外部依赖，改用 TShock 6.2.1 自带 API。
- 配方表在世界加载完成后才可用（插件构造阶段 `Recipe.numRecipes == 0`），因此构造函数不再碰配方，
  改为挂 `ServerApi.Hooks.GamePostInitialize` 补一次应用。
- **Reset 改为快照还原**：1.4.5.8 里 `RecipeGroup.recipeGroups.Clear()` + `Recipe.numRecipes = 0` + `Recipe.SetupRecipes()`
  会抛 `KeyNotFoundException`（`Recipe.CreateRequiredItemQuickLookups`），并把 `ItemID.Sets.IsCrafted` 留在半截状态，
  导致重置后所有物品都不能微光。现在第一次应用前克隆 `IsCrafted / IsCraftedCrimson / IsCraftedCorruption` 与配方，
  Reset 时直接还原。
- **不调用 `Recipe.UpdateRecipeList()`**：该方法依赖 `Main.LocalPlayer`、`Main.availableRecipe`、`Main.craftingUI`，
  是客户端 GUI 专用逻辑，在服务端调用会越界写导致 `*** stack smashing detected ***` 直接崩服。

## 实测（TShock 6.2.1 / Terraria 1.4.5.8 服务端）

用探针 `tools/SirProbe` 记录（样例为物品 999 木剑，原版 `Sets[999] = -1` 不可微光）：

| 阶段 | dirt CanShimmer | wood999 CanShimmer | Sets[999] | craftedCount |
| --- | --- | --- | --- | --- |
| 无插件（对照） | True | False | -1 | — |
| 应用后 | True | True | 182 | 3090 |
| `/sirc reset` 后 | True | False | -1 | 3090 |
| 再次 `/sirc load` | True | True | 182 | 3090 |

同时 `/sirc load -d` 输出上百条微光映射并提示「加载完成 / 当前配方数:3602」，全程无异常、无崩溃。

## 从源码构建

需要 .NET SDK 9，以及一份 TShock 6.2.1（1.4.5.8）服务端：

```bash
# 参数1：TShock 服务端目录（会从其中的 ServerPlugins 找 MonoMod.RuntimeDetour.dll）
# 参数2：存放 TShockAPI.dll / TerrariaServer.dll / OTAPI.dll / Newtonsoft.Json.dll 的目录
./build.sh /path/to/tshock-server /path/to/ref-libs
```

构建完会自动把 `ShimmerItemReplace.dll/pdb` 拷到 `<服务端>/ServerPlugins`（可用 `-p:DeployPlugin=false` 关闭）。

## 仓库结构

```
build.sh                                 构建脚本
src/ShimmerItemReplacePlugin/            插件源码与工程
tools/SirProbe/                          验证用探针（首次应用 / reset / 再次应用三个采样点）
dist/ShimmerItemReplace.dll(.pdb)        适配后的成品
```

## 许可

本仓库代码来自原插件反编译与适配，遵循原作版权与 Terraria / TShock 的相关条款，仅供学习与服务器自用。
