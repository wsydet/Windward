# BrokenRoad 四处美术接缝修正（2026-11-04）

用户以四处红框退回上一轮视觉结果；上一轮几何/碰撞对齐不构成美术完成。本轮以已保存的 Unity 副本继续，只处理 BrokenRoad 四处接缝，不重新采用用户 JSON 中其他房间。

## 四处处理

1. 左上竖壁：还原原关第二种森林岩壁材质，使用原359/360/357等交错边纹。上轮将它们统一成39da0e60材质，导致竖边成为纯黑，此处已恢复2f13c1aa材质及原边纹。
2. 顶部出口：沿用原355/354岩边和254/362/361收口图样，恢复连续的侧壁和底部轮廓。中央4格开口、当前主体占格均保持。
3. 左侧入口背景：补回12格原生绿色背景，末行使用原310/311/314叶片边缘图样，避免直接截成矩形。背景不添加碰撞。
4. 左下台阶：使用原350/356/351苔藓图样包住高低台接缝，取消裸黑块和灰直角外观，保留用户当前台阶占格。

主体仍是302格，关联碰撞302格，世界框[21,-2,42,24]；所有主体/碰撞格、平台、机关和贴纸的位置与修正前一致。共21处主体外观标记和12格背景恢复。房间专属规则变体通过原EmberTerrainTile/EmberLevelAssetService创建，保留原组连接和邻域刷新；仅本关catalog绑定增加unityAlignment=[0,0]及preserveMasksByTile，以匹配本关已对齐的整数Grid。共享基础规则资产不改，不修改框架或C#源码。

## 验证与边界

备份在 .utmp/brokenroad-art-20261104，包括Scene、Room、双端catalog和已采用网页副本。正确Unity实例Windward@14c64878d656e2e5、官方guard允许，干净FrameworkScene、未Play。长工具调用返回不明时未重复写入，按规范等候并读取结果；本次applied.json落盘后再打开Scene核对。

经MCP保存重开：全部302个主体格的来源纹理/UV、实际位置和对应碰撞检查均无差异；47个受保护Collider、Effector、机关、贴纸、检查点、Portal和镜头组件的参数/位置与修正前一致。其余32个候选Scene哈希不变，FirstStep配对及顶部待配对状态保持。更新本关图卡预览，无Play、无全量/长测试、无Unity主仓库提交推送。仅资源变化，经MCP刷新并读Console，旧MCP连接错误不当作本次美术错误；不声称空Console。

实图对照 unity-four-regions.png 来自 Unity 图卡修正前第7版与修正后第8版；上排修正前，下排修正后，四列与用户红框顺序一致。four-regions.png为网页数据渲染的辅助对照，不能代替Unity实图。

当前采用状态与六关网页Unity副本一并更新，网页副本snapshotId=unity-11b147a47cdf09d4b4d9；原浏览器数据、云端草稿和备份不清理。妙搭发布7703992963537964021已finished，实际提交816ec02cdce3429019ee4e12c6b6bcce027b3008（作者wuyu）。线上页面正常加载；通过网页导出回读确认snapshotId匹配，21处美术标记全部保留。38项全新网页副本检查及原16项编辑回归通过，提交钩子通过。公开截图online-full.png，回读证据online-roundtrip.json。

证据目录：docs/implementation/evidence/brokenroad-art-20261104。
