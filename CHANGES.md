# 变更记录

## 1.2.2-1458（本仓库首个版本）

针对 Terraria 1.4.5.8 / TShock 6.2.1.0 重新适配。

### 编译期适配
- `Sets.*` → `ItemID.Sets.*`；`Sets.ShimmerTransformToNPC` → `NPCID.Sets.ShimmerTransformToNPC`。
- `RequiredItemEntry` → `Recipe.RequiredItemEntry`。
- 删除 `//IL_` 行号注释、`Console.ReadKey()`、`<>O` 委托缓存（改用 `GeneralHooks.ReloadEvent += ReloadConfig`）。
- `((TerrariaPlugin)this).Dispose(disposing)` → `base.Dispose(disposing)`；`RuntimeHelpers.CreateSpan` 拆分字符改用普通数组。
- 移除 `ChatTxtMgr` / 旧静态 `DbExt` 等外部依赖。

### 行为调整
- 删除整个 `WorldItem.GetShimmered` 覆写（224 行）：1.4.5.8 原版会读 `ItemID.Sets.ShimmerTransformToItem`，
  并自带平台 / 月相兜底；仅保留 `Item.CanShimmer` 的 MonoMod Hook 做进度门槛。
- 构造函数不再修改配方表（此时 `Recipe.numRecipes == 0`），改在 `ServerApi.Hooks.GamePostInitialize` 首次触发时应用。
- Reset 改为「快照还原」：修复原实现 `recipeGroups.Clear() + numRecipes = 0 + SetupRecipes()` 抛
  `KeyNotFoundException`、导致 `IsCrafted` 系列表停留在半截状态（重置后所有物品不可微光）的问题。
- Reset 不再调用 `Recipe.UpdateRecipeList()`：该方法依赖客户端 `Main.LocalPlayer` / `Main.availableRecipe` /
  `Main.craftingUI`，服务端调用会 `*** stack smashing detected ***` 崩服。

### 验证
- 服务端实测：应用 → 999 可微光（`Sets[999]=182`）；`/sirc reset` → 999 恢复不可微光（`Sets=-1`）且泥土仍可微光、
  `craftedCount=3090` 完整恢复；再次 `/sirc load` → 重新生效；全程无异常、无崩溃。
