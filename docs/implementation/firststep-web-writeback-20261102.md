# FirstStep 用户(13).json写回

状态：已按用户(13).json写回并保存重开，静态检查通过；运行体验与统一验收仍待进行。

仅采用FirstStep，roomId wwr-forest-0af5b60b7abb823f，Scene GUID c517315d981f4e68a26ffb4025f7c553。来源为用户(13).json，指纹匹配冻结源；前四关采用回执当前SHA已核对。受影响Scene、Room、Forest候选图、Review配置及规则目录已备份到.utmp/firststep-draft-20261102/before。

框改为[-21,-9,42,24]，固定顶15，不平移草稿内容。344实体主体格中335规则地形、9原生木质完整块；12花朵误置主体层移入装饰且保留像素位置。碰撞原稿缺71、多72格，按本次主体修复。规则格保持单位矩阵，实际原Tilemap世界Y偏移0.5，专属样式Anchor(.5,1)补偿，不改Grid。

21荆棘格按精确矩形并集4段同步触发伤害，原3危险对象/身份和伤害参数保留，另克隆1段使用独立stableId；原危险位置不留下隐形伤害。荆棘绘制排序6。2原生单向平台保留tile/cell、spawn及Effector，仅移动每格矩阵和原关联对象。

默认出生保留右侧原路线x16.25，按新地面恢复；两个检查点分别对接所在支撑，不合并身份。Right/1为双向，世界x21、Y[0,7]。实查BrokenRoad现有Left/2为同宽双向口，世界x21、Y[0,7]、门洞无阻挡且有支撑，与本关Right/1精确配对；因此保留原连接。未采用或修改BrokenRoad布局。候选实际能力装配、原机关/秘密墙、奖励、章节路线引用保持。

不Play，不做统一功能验收，不提交推送Unity主仓库。


保存重开核对863个可见矩形、335规则地形格、9手工木质实体格、344实体格通过；21危险格在房框1008个格中心的实际Collider覆盖与草稿一致。原63对象身份及平台Effector、Box/原机关参数保持，新增5保护边、13重叠装饰可见对象、1原生伤害克隆段，总82对象。伤害均10000、间隔0.5、team2，原三个stableId保持，新段独立ID；只同步几何和Shape引用，没有把荆棘改成实墙。

首次自动落脚选择误取顶棚，已在交付前纠正并加房内净空检查；保留首批回执applied-first-pass.json，不可重放初次apply。最终默认出生(16.25,0.91)，两个原检查点分别恢复到(16.25,0.91)、(-16.5,-3.09)，Right/1到达点(18.5,0.91)。几何差错及纠正记录在applied.json，最终reopened.json errors=[]。

MCP资源强制刷新完成，当前idle、未Play，B02Candidate干净。Console无项目error，保留4条MCP WebSocket历史warning。本轮没有Unity C#/asmdef改动，不新增编译要求。33个内容Scene指纹范围检查只有FirstStep改变，前四关与BrokenRoad都不变。原Chrome、缓存、备份、8794及冻结rooms.json未动。Unity规则目录与本机网页目录对齐元数据同步；本轮未新增网页交互或发布，线上第15版保持。

证据：[最终保存重开](evidence/firststep-web-writeback-20261102/reopened.json)、[已采用指纹](evidence/firststep-web-writeback-20261102/accepted-draft-state.json)、[场景范围保护](evidence/firststep-web-writeback-20261102/scene-scope-audit.json)。Review入口为Assets/Game/Development/Windward/LevelAuthoring/IntegerGridV6_20261102/ReviewTrials/Forest/FirstStep/Level.asset，仍使用原真实F装配，不赋予新能力或采用正式路线。静态通过不等于玩家触碰伤害、完整主路或死亡恢复体验已通过。
