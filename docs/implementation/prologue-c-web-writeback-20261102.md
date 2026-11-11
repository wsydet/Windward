# 第三关 PrologueC 网页定稿写回（2026-11-02）

只采用用户明确交付的 `Windward-地形草稿-2026-11-02 (7).json` 中 PrologueC（导出2026-11-02T11:38:38.543Z），roomId `wwr-prologue-4731e58e3d55a12c`。冻结来源868d17…1e62匹配；当前Scene匹配已登记规则迁移03fba4…272d。前两关采用指纹匹配，未重复写回。其他32个内容Scene本轮哈希保持不变，见 [Scene保护](evidence/prologue-c-web-writeback-20261102/scene-scope-audit.json)。不重导出rooms.json、不操作用户原Chrome草稿/缓存键/备份。

保留1×1框[62,-13,42,24]、Scene GUID a8882d3ba1124286a238549fbb4b508a、原70个对象身份及真实能力/检查点/奖励/机关引用。世界放置不变。267个可见地块保存重开位置与源Sprite匹配；148主体全部使用现有EmberTerrainTile，单位矩阵及C专属(0,-0.125)对齐。29个源变体对当前用户邻域显式保留Sprite，邻域变化后仍按规则选择，无普通地形冻结或旋转/镜像。规则目录增加C的unityAlignment、preserveMasksByTile，两份目录字节一致；A/B规则资产不变。

草皮/花草/细节按素材归为装饰；修正主体误放tile48、背景误放tile141，位置/图片不变。原草皮层排序3、细节层排序4等保持实际排序；不会烘焙为实墙。用户同位置7项装饰保留，用原Tilemap加6个SpriteRenderer承载，未静默丢失重叠图像。隐藏碰撞按148主体修正40缺失、11多余格，草皮和花草无实体。旧RetainedPhysics及用户已删除的工具OriginalWalkingHeight支撑停用；本关无原生oneWay Tilemap，不对第二关原生平台做任何修改。原空SecretVisual/SecretWall及全部机关参数保留。

默认出生及原检查点恢复位置(64.5,-4.09)，落脚地面Y=-5；保留原触发器大小、检查点ID。原危险区宽26.3327637、高1、伤害/事件参数不变，中心调整至(82.4168,-10.5)，位于新落脚面下方、底部白墙上方，保留两处坠落危险。不能机械按地形主位移下移到白墙下方使坠落不再致死。Camera/正式Policy仍1×1、42×23.625；机关/碰撞/恢复完成静态核对，实机体验后验。

第二关Right/0→第三关Left/1，世界x=62，双方实际Y[-4,3]、净宽7、相对边一致、单向B→C；graph.Validate通过。槽号不同但世界范围相同，无需移动房间。A→B原唯一两槽宽口和连接保持。第三关Right/1仅出口，同Y[-4,3]；C→D原连接完整暂存在 [应用回执](evidence/prologue-c-web-writeback-20261102/applied.json) pendingConnections，待第四关明确交付配对。白框按用户开启保留，补2块关闭旧口的白墙；原工具左下墙残留0.875缺口已扩展到声明槽底，保持原墙对象身份，不移动主体。

正确MCP实例/空闲状态/官方guard通过。保存重开267矩形、148规则主体、70原身份、出生支撑、危险参数及门户/镜头/候选图核对通过；[结果](evidence/prologue-c-web-writeback-20261102/reopened.json)、[实际开口](evidence/prologue-c-web-writeback-20261102/aperture-check.json)、[采用指纹](evidence/prologue-c-web-writeback-20261102/accepted-draft-state.json)。资源经MCP刷新完成，Console无error，2条MCP WebSocket断开历史warning保留，不清Console。内存查询曾有Vector3序列化错误；首次写入因装饰同格重叠停止且Scene未保存，29规则资源保留后核对续接；长execute返回null后查询历史确认实际结果，不盲目重放。无Unity C#/asmdef修改，不需要脚本编译；未Play/F02/全量或长测试，未采用正式路线/存档，未提交推送Unity项目。

备份及脚本 `.utmp/prologue-c-draft-20261102/`，包含原JSON、解析计划、6受影响资产原文件、当前现场、Scene哈希、实际apply/verify。首次前置备份禁止覆盖；已采用状态阻止重放。正式逐房handoff回执 `docs/implementation/room-production/wwr-prologue-4731e58e3d55a12c/20261102T1200244077978Z-handoff.json`，不等于人工或运行验收通过。

网页同步更新：规则材质真实邻域预览，主体全部走规则工具；下方仅装饰/完整物件，排除规则地形、白块及完整牌子碎片。两格石头/告示牌一次放置并通过propGroup整体移动/复制/删除/撤销。草皮花草在装饰图层编辑，旧稿归类采用无损视图，不在载入时覆盖用户草稿。主体移动/粘贴始终刷新邻域，不受当前装饰工具模式影响；旧固定主体在实际编辑时加入规则，不静默重画未编辑稿。14项直接相关Node检查通过；独立IAB实测两格石头一次2项、复制后另组2项，完整告示牌一次24项、点选整体24项、单次撤销回到原数量，browser error为空。测试稿不是用户交付，不导入Unity。

最终保护边实际核对曾发现左侧下沿采样失败：除0.875残留几何缺口外，写回循环误把无直接地块项的Container当作删除支撑停用了。已恢复原Container活跃状态，并保存重开，实际上下整圈、两侧洞内净空及洞下方实体采样全部通过；临时失败不视为玩法完成，错误原脚本保留并受防重放保护。当前原B02Candidate仍dirty=false。最终C指纹以accepted-draft-state最新值为准。
