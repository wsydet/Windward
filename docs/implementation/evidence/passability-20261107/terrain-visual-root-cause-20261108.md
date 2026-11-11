> 最新状态：预览生命周期修复已编译并通过针对性回归；Unity现为Edit，无活动Play。网页用户确认已恢复显示。详见 [修复及验收进度](terrain-preview-fix-and-status-20261108.md)。下方为历史记录。

# 2026-11-08 地形显示缺失：原因定位与复现

本记录取代此前“缺少加载刷新，所以应增加项目加载钩子”的推断。尚未修改项目或框架C#。

## 结论

已稳定复现：在同一暂停试玩中，Top 规则地形原本正常；打开并关闭同源场景的隔离 PreviewScene；关闭瞬间仍显示正常；再推进约0.1秒后，298个地形视觉格的Sprite全部为空，碰撞和格子保持。重新刷新后恢复。

因此可确认一个实际故障入口为编辑器预览关闭引起的规则地形临时Sprite生命周期失效，而不是设计JSON没有采用，也不是普通关卡加载缺少刷新。尚不能依据此复现回溯证明用户最初截图前究竟由哪个预览工具或哪一次操作触发；历史无对应缓存生命周期日志。

## 对照与对象证据

1. 从磁盘 OpenPreviewScene 单独重开Top，298格显示正常。临时排除框架运行时sceneLoaded钩子后重开仍正常。
2. 地形专用原生异步加载副本，在有/无框架钩子两种条件下均为298格、0空Sprite。副本移除了业务组件，不等同正式完整章节加载；裁剪副本产生悬空序列化组件引用错误，因此这两项仅作辅助证据，不能取代正式场景对照。
3. 框架已存在 EmberTerrainRuntimeLifecycle.BeforeSceneLoad订阅与sceneLoaded刷新，目前程序集有此类型，事件订阅恰好一份；不能再以“没有加载恢复逻辑”为根因。
4. 独立单格规则Tile副本：无改动强制导入、修改version后重新导入并推进一段真实帧，均未复现缺失。临时资产均已删除。
5. 正式Top源场景隔离预览关闭的直接复现：刷新后空Sprite=0；OpenPreviewScene+ClosePreviewScene后立即空Sprite=0；推进真实帧后空Sprite=298。第二次对象跟踪再次观察到旧Map Sprite随后被销毁、新缓存Sprite仍有效，而且两者不是同一对象。参见 terrain-preview-close-lifetime-proof-20261108.json；mapStillReferencesOld=false不能解释为Map自动更新成功，原生API在对象失效后可能返回null。
6. EmberTerrainTile.OnDisable会清理旧临时Sprite，在Play时使用延迟Destroy；OnEnable会建立新缓存。现象与“旧显示引用销毁、新缓存生成、现存Tilemap没有重新取得新引用”的链条一致。确认了预览关闭、缓存替换、旧对象销毁和显示失效的观察关联；本轮未加函数级埋点，不声称已直接记录OnDisable的每次调用栈。

## 修复方向

应修正预览/规则地形缓存生命周期：预览关闭或共享缓存失效并重建后，让仍加载的Tilemap安全重新取得显示引用；也应避免试玩期间预览操作破坏共享缓存。不是重铺设计JSON，不是显示碰撞层，也不应重复增加已存在的sceneLoaded刷新。正式修复需有针对性回归：同源场景打开/关闭预览→继续至少一帧→原试玩仍正常，且格子、矩阵、碰撞和源图不变。

## 最终保护状态与限制

已在复现结束后恢复四个已加载房间显示，并再推进一次无按键短步核验。当前仍同一Play/Run，Top原位置(385.7854,93.6399841)，健康100，接地、速度零、暂停；四房地形空Sprite均0。未重复启动或恢复旧档；本轮为生命周期观察累计推进数次0.1秒无按键短步。10个原Scene及Room的SHA均与既有基线一致。

临时测试预览均关闭，临时规则Tile资产删除，事件订阅还原。Console保留地形裁剪测试副本的引用错误，不能把它说成正式场景错误，也不能宣称本轮Console0错误。该副本已删除，未保存任何正式场景更改。永久修复尚未实施。

证据入口：terrain-isolated-disk-reopen-20261108.json、terrain-preview-close-before-frame-20261108.json、terrain-preview-close-lifetime-proof-20261108.json、terrain-cause-investigation-restored-state-20261108.json。
