# 第四关 PrologueD 定稿写回与贴纸编辑（2026-11-02）

仅采用用户最新交付 `Windward-地形草稿-2026-11-02 (9).json` 的PrologueD（2026-11-02T12:20:59.530Z），roomId `wwr-prologue-51717eda4b6b2efa`。(8).json已被用户新交付替代，仅只读检查，未执行写回。前三关采用记录及当前Scene SHA匹配；本次其余32个内容Scene不变，正式贴纸目录也不变，见 [保护审计](evidence/prologue-d-web-writeback-20261102/scene-scope-audit.json)、[采用指纹](evidence/prologue-d-web-writeback-20261102/accepted-draft-state.json)。

保留用户1×1布局：原草稿框[104,-6,42,24]，为配C Right/1→D Left/1，仅对D世界放置(0,-7)，最终框[104,-13,42,24]。关内地块相对位置、Sprite和排序保留；705个可见地块保存重开核对，422主体全部为EmberTerrainTile规则资产，33种源外观变体、单位矩阵及D专属(0,-0.125)对齐。隐藏碰撞修正127缺失、37多余格，与422主体一致，装饰不参与实体。草皮和细节维持装饰归类。6段白框使用用户房形和接口实际裁切，旧工具墙/支撑仅停用，Container保持活跃，原51对象身份保留，新增6墙+1右侧门户，总58对象。未重建或丢弃原机关。

房间、Scene GUID及真实能力装配保持。默认出生与原检查点恢复位置(106.5,-3.09)，地面Y=-4；原检查点ID/触发参数保留。镜头Policy及相机触发范围同步为1×1、42×23.625固定视界。C→D实际x=104，双方开口Y[-4,3]、同宽7、相对边一致、单向；A→B与B→C原连接保持。D Right/0出口Y[3,10]，尚未接未定稿的森林房间。原 `__WindwardChapterExit_PrologueForest` 对齐右口中心(146,6.5)、触发区1×7；保持原路线引用、content和触发条件，不配置新正式路线、不执行章节切换或正式存档采用。

原贴纸 `prologue-sticker-13` 原生对象701193439保留，图形和触发器同对象整体移至(135,1.25)，草稿局部矩形[30,8.75,2,2]，位于右侧告示牌旁的原对应平台上方，离实体面0.25格。类型13、原PickupId、Box触发2×2、36帧待机/10帧效果及声音引用不变。原候选仍引用正式固定位置目录，已经与候选平移位置不符；本次仅为D创建 `PrologueD_ContentPickups.asset` 独立authoring目录，复制原身份/类型/来源字段并记录新位置，仍为levelId=prologue。正式Content.asset未修改；没有新增奖励ID/赋予能力/放宽正式目录校验。保存重开验证目录Validate、TryResolve、触发无实墙占用及动画引用一致。

写前备份7个受影响既有资产及实时组件、全部Scene指纹，位于 `.utmp/prologue-d-draft-20261102/before/`，原JSON、写入计划、apply/verify脚本亦在同级。已采用回执及SHA防重放；不要把C的一次性脚本改名重放。C脚本曾误停Container，D明确排除Container并单独采样上下保护边、洞内净空及洞下实体。内存查询曾有目录缺失/变量作用域失败，修正后执行；长execute返回null时通过历史确认实际成功，没有重复写。不存在Unity C#/asmdef修改，因此没有本轮脚本编译请求；资产经MCP刷新，Console无error，保留2条既有MCP WebSocket断开warning。

静态验证：[保存重开](evidence/prologue-d-web-writeback-20261102/reopened.json)，705可见矩形、422规则格、51原身份、贴纸目录/触发净空、镜头与出入口/图均无错误。原B02Candidate仍dirty=false、非Play/编译/更新。未F02、未统一试玩、未全量或长测试、未提交/推送Unity主仓库。真实拾取、通行和章节切换仍待用户逐房查看及最后统一运行验收。

网页新增独立“拾取物”图层和“贴纸”页签；条目选中并定位，支持拖动、吸附、方向键、对齐、Undo/Redo，移动导出仍绑定原生对象和PickupId。只移动已有拾取，不作为装饰复制、删除或新增奖励。根据正确Unity实例只读登记11个原点，使用原生Sprite静态帧；`pickups.json` 补充原生对象ID、冻结来源指纹和原始坐标，`enrichPickupEditing` 运行时增加编辑语义，不修改rooms.json及已有素材下标。未知/不匹配来源、删除或复制奖励会被拒绝。其他机关/危险保持锁定，未授权房间不写回Unity。

后续写回必须：enrichPlatformEditing→configureDecorations/classifyLayers→enrichPickupEditing(pickups.json)→configureTerrainRules→validate/materialize。导出新增resolvedPickups，仍须核对显式来源和唯一原生对象；不能直接相信JSON自报的任意绑定或只改Sprite丢失触发/奖励。当前D手动贴纸位置记录在本回执，不向原Chrome缓存注入改动。

13项直接相关Node检查通过；独立IAB实测D贴纸(30,9.875)→(32,7.875)，删除拒绝、Undo/Redo及刷新保留位置，导出dx=2/dy=-2和原对象701193439/拾取ID均正确，无browser error。自动导出的Downloads `(10).json` 是QA稿，不是用户定稿，不得采用；副本 `.utmp/prologue-d-draft-20261102/qa-export.json`。原Chrome/缓存主键/备份和8794端口保持。

用户本轮询问运行位置来源。已依据实际源码说明：当前Scene保存世界坐标，运行时按连接图加载/跨口，不根据图重新平移内容。`WindwardRoomGraph.authoredWorldOrigin`显式记录已创作坐标，graphPosition只管排版；`WindwardRoomChapterParticipant.Load`原样Additive加载，无整房变换。用户此次是提问，未授权把本轮扩大为运行时局部坐标摆放改造。
