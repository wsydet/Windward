# 集中写回与网页发布提示词

工作目录 C:\Users\wuyu\My\Windward。请把当前已确认的 Windward 关卡本地候选集中写入 Unity，再同步并发布到现有妙搭关卡工作台。Unity 是关卡基准。

1. 先读 AGENTS.md、当前 windward-create-room 技能及其官方 guard、包内 unity-validation.md、docs/implementation/room-batch-adaptation-20261106.md、docs/implementation/room-web-writeback-handoff-20261102.md 和 docs/implementation/evidence/forest-interface-audit-20261107/handoff.md。以 evidence/adapted-world-atlas-20261107/sources.json 对照 32 关清单，逐关区分当前 Unity 已采用、已确认待写、历史待审。只采用最新明确确认的版本；拼图 PNG 仅供核对。
2. 森林前段须包含 07 r4、08／09 双井实拼候选和叠加的左井 r2。按三个目录 jumpmushroom-pillar-seam-r4-20261107、forest-08-09-paired-20261107、forest-08-09-left-sill-r2-20261107 中的映射与确认清单复原。核对房间整体位移与局部机关位移，防止叠加两次。两井均为四格，单向板占两格，另两格可回落。左井隐藏墙遮住贴纸并随原触发消隐。
3. 森林 A–E 接口 r2 已确认。先读 docs/implementation/evidence/forest-red-ports-r2-20261107/handoff.md 和 approval.json，核对指纹。以各房已确认基线为底，合并 forest-red-ports-r1-20261107 的逐格与连接差量，再按 r2 的 mapId 或 Tilemap 路径及 cell 地址应用 art-and-terrain-delta.json，最后将 r1 整房位移一次应用到房框、内容、触发、到达点、镜头和世界复活字段。A 为 11 ↔ 12，B／C 为 16 ↔ 18 两个侧口，D 为 16 ↔ 19。四口净高均为七格。E 保持 18 顶和 19 底封闭，移除旧竖向连接和对应的端口触发，沿 16 绕行。按确认版本写入并验证；J 预留口、L／M 四格侧口沿用先前决定，F–I 作美术复核。06／07 同步核对实际 Graph 连接。
   
   K 单独处理。21「螳螂同行」和 22「下落的螳螂」的完整 42 × 48 房框在 r2 世界坐标 X=[170.5,212.5)、Y=[159.5,173.5) 重叠 42 × 14 格。总图分别只取 34 格、25 格高的玩法区。将 16、21、22 与 FallingMantisApproach 的完整房框、实体口、触发区和镜头叠图。比较老项目 22 ↔ 16 直连与当前 Graph 经 FallingMantisApproach 的两种摆放，核对 21 ↔ 16 两口、21 左下坠落伤害、跨房落脚、复活和加载归属。给我可消除重叠的局部方案，由我决定最终摆放和过渡路线。此前保留正式场景和网页上受 K 影响的布局与拓扑。先列分组、依赖、备份和回滚路径，继续完成可独立验证的已确认内容；若共享场景或 Graph 无法安全拆开，列明需一并暂缓的组。
4. 通过正确的 Windward Unity MCP 实例保护未保存现场，按连接组预检、写入并重开核对。保留 roomId、稳定对象身份、Tile/Sprite 引用和逐格变换、玩法路线、碰撞、机关及其参数。实查平台方向与单向碰撞、荆棘层级与伤害、隐藏墙两态、蘑菇、贴纸、检查点复活、跨房落脚与回落。若改动 C# 或 asmdef，主动经 Unity MCP 请求本轮编译并确认域重载完成且 Console 无编译错误。只做针对性验证，出具逐关回执。
5. 从 Unity 实际保存结果按保留每格变换矩阵的现行流程同步网页采用副本，保护冻结的 rooms.json、网页草稿及备份。这次授权将经核对的网页同步改动发布到现有关卡工作台，使用原有网页仓库和 sprint/default 分支。核对线上版本、实际显示、图层、接口与机关引用。更新上述两份接续文档，列明采用、暂缓和发布结果。保留旧素材，不升级框架，不提交或推送 Unity 主仓库。
