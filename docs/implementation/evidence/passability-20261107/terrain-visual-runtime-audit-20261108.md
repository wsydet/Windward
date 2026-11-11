> 最新状态：预览生命周期修复已编译并通过针对性回归；Unity现为Edit，无活动Play。网页用户确认已恢复显示。详见 [修复及验收进度](terrain-preview-fix-and-status-20261108.md)。下方为历史记录。

> 最新调查已复现预览关闭→后续帧显示丢失。此前“应补加载刷新”推断撤回，框架已有该处理。以 [原因复现记录](terrain-visual-root-cause-20261108.md) 为准。

# 2026-11-08 设计地形与运行画面差异排查

用户截图显示 Top 草沿保留而山体填充不可见。本轮仅只读检查，没有刷新 Tilemap、改场景、改代码、重启或恢复存档，Unity 仍 Play/暂停。

## 已确认

- Top r2 设计与集中写回记录包含 298 格 Terrain 视觉、286 格独立碰撞；Top-after.json 当时导出的 298 个视觉格均有 Sprite，Top-saved-render.png 显示完整深色山体。
- 当前 Unity MCP 实查 Top 视觉 Tilemap（9201271789905852344）仍有 298 格，Renderer 启用、颜色白色不透明，但 GetSprite 全部 298 格为空。碰撞 Tilemap 仍有 286 格；碰撞层隐藏渲染属独立碰撞设计，不能通过显示碰撞层冒充修复。
- 当前加载的 NearTop 视觉 352 格中 343 格空 Sprite；VeryClose 1788 格中 1764 格空；FollowCloudToOtherSide 127 格均非空。此为加载四房定向检查，不代表全32房普查。
- 示例规则 Tile Manual-6228d98ca5080e2cb07abea9.asset 的源 fallback 与规则 Sprite 均存在，fallback 为 shared.forest2_0.p5000_5000；不是该源贴图引用丢失。
- Top 场景序列化视觉 Sprite 数组可见 fileID:0 条目。EmberTerrainTile 在 RenderSprite 中创建 HideAndDontSave 的临时显示 Sprite；GetTileData 才将生成对象交给 Tilemap。源图存在且生成缓存有有效对象，但当前 Tilemap 的显示 Sprite 为空。

## 原因判断与边界

直接故障已定位为规则地形的 Tilemap 显示数据为空：格子与独立碰撞保留，视觉未显示。序列化临时 Sprite 不能持久保存，加上重载后的显示数据重建/刷新环节，构成当前最有证据的故障链；精确触发时机（保存重开、加载或后续生命周期）尚未通过针对性复现锁定，不能宣称已确认具体生命周期缺陷。

因此，不能把截图直接解释成设计 JSON 没有应用，也不能把静态写回导出图当作运行显示正确的证据。此前可通行验证只证明能力/事件/碰撞路径，漏掉了设计视觉与加载后运行画面的验收。这是本次验证覆盖不足，应补齐。

修复前应针对 Top 做受控 Tilemap 显示数据重建对照，并核验格子坐标、矩阵、引用及碰撞不变；随后验证保存重开、实际动态加载及暂停/继续。修复应在正式项目授权边界内进行，不直接修改 PackageCache；本次尚未修复，亦未升级框架。

证据：terrain-visual-runtime-audit-20261108.json、../batch-writeback-20261107/Top-after.json、../batch-writeback-20261107/Top-world-saved.json、../batch-writeback-20261107/Top-saved-render.png、../top-east-edge-r2-20261107/handoff.md。

## 2026-11-08 受控刷新结果与永久修复方案

已在同一暂停会话中对当前四房的规则 Tilemap 执行一次 RefreshAllTiles，结果：Top 空 Sprite 298→0；VeryClose 1764→0；NearTop 343→0；FollowCloudToOtherSide 0→0。刷新前后逐格 Tile 引用、坐标、变换矩阵及 colliderType 对照一致。角色仍为 Top (385.7854,93.6399841)，速度零、接地、健康100；没有推进时间、重启或恢复存档。Console 0 错误。当前画面已恢复，截图 Top-terrain-after-controlled-refresh.png。此为当前实例临时恢复，不是永久代码修复。

### 项目内永久改点（尚未写入源码）

在 WindwardRoomChapterParticipant.Load 完成场景加载和内容身份核验之后、item.Ready=true 之前，遍历该 scene 的 Tilemap；仅含 EmberTerrainTile 的 Tilemap 执行一次 RefreshAllTiles。可提取为明确命名的项目辅助方法。使用现有 Components<T>(scene) 保证范围限定本次新加载内容，覆盖含非激活子节点的地图。不在 Update 中每帧刷新，不显示独立碰撞层，不重铺设计JSON，不修改 PackageCache，不改源Sprite/格子矩阵/布局。

建议实现核心：

```csharp
private static void RefreshRuleTerrainVisuals(Scene scene)
{
    foreach (var map in Components<UnityEngine.Tilemaps.Tilemap>(scene))
    {
        foreach (var cell in map.cellBounds.allPositionsWithin)
        {
            if (map.GetTile(cell) is not Ember.LevelAuthoring.EmberTerrainTile) continue;
            map.RefreshAllTiles();
            break;
        }
    }
}
```

在内容加载函数中调用 `RefreshRuleTerrainVisuals(scene);`，放在身份校验成功后、发布内容 ready 前。此方案解决当前已证实的加载显示数据缺失，框架临时Sprite缓存的更底层改进另立问题，不能在消费项目直接改包缓存。

### 永久修复的验收门槛

1. 保存/重开 Top，进入实际动态内容加载，未手动刷新前全部298视觉格有Sprite，画面与已确认r2一致。
2. NearTop与VeryClose同样核对空Sprite为0；回归当前未异常的FollowCloudToOtherSide。
3. 往返卸载/重载，暂停/继续，验证刷新仍有效且布局、格子变换、碰撞、原Legacy与正式路线均不变。
4. C# 修改后通过 Unity MCP 主动请求编译，确认本轮域重载与程序集已加载，再读Console、进行运行验证。

为遵守此前保留暂停会话、不重复启动/恢复旧档的约束，本轮没有写入需编译的C#；永久加载修复与保存重开回归尚未执行，不能标记已完成。当前可继续查看临时恢复后的画面。
