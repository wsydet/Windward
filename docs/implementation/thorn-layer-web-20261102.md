# 荆棘危险地形分类与显示修正（2026-11-02）

用户提交(11).json反馈FirstStep底部荆棘被误当背景、被主体遮住。本次授权按问题修正网页工具，不将该文件视为FirstStep整房采用授权。原Chrome草稿/主键/缓存/备份不操作，rooms.json不重导出，Unity内容/图/投放目录不修改。

来源核对：真正荆棘是ci贴图10种瓦片（326—335），不是深色bg2背景或froest8藤蔓。原13个房间的ci Tilemap为排序0、无自身TilemapCollider，被旧网页按普通decoration处理，低于主体排序2，导致叠放被遮挡。FirstStep原30格ci在原生图层1882222501；Collider/EntityContactTrap为独立原生危险区域，FirstStep有3个，不能因为视觉Tilemap没有Collider就判断为无碰撞装饰。

正确MCP实例Windward@14c64878d656e2e5、idle、B02Candidate未保存状态为空。只读打开13个相关内容Scene提取荆棘图层和原生碰撞/伤害身份、尺寸、触发属性、伤害参数，随后关闭未保存的读取Scene并恢复原场景。原始读回在.utmp/thorns-20261102/hazard-native.json及firststep-native.json；没有执行业务资产写入或Play。所有33个Unity内容Scene对照已采用A/B/C/D及规则迁移基线SHA保持不变，见[evidence](evidence/thorn-layer-web-20261102/scene-protection.json)。

网页新增hazards.json/hazards.mjs，运行时configureHazards/enrichHazards标记原生ci图层为hazard，显示顺序6位于主体/草皮前，sourceOrder=0保留来源。新增独立“危险地形”分组（显示/隐藏、单独编辑）与右侧“危险”素材页；ci从普通装饰/组合装饰中过滤。绘制危险素材只落入该房原登记荆棘层；无原生危险绑定的房间拒绝凭图创建假危险块。不会当作普通主体笔刷自动生成实墙碰撞。

materialize阶段按ci素材无损纠正旧新增项的误层/误排序，保留坐标、尺寸、ID、删除记录，不在加载时重写缓存。hazardBinding包含原生图层、冻结指纹、区域对象身份，明确preserveCollider/preserveDamage/reviewRequired。导出hazardSources/resolvedHazards；即使荆棘视觉全部删除，源伤害区域仍随hazardSources供写回检查。将来用户明确采用某关时，必须结合新荆棘位置/删除，核对原生Collider/EntityContactTrap的实际范围、图形和Renderer排序，不能只改视觉留下隐形伤害，亦不能把每格荆棘简单烘焙成普通实体；网页未模拟伤害，未宣称已自动给新增瓦片创建正确Unity机关。

(11).json来源与FirstStep冻结指纹匹配，只有FirstStep相较(9)有新布局改动。该稿把原30格ci全部标为deleted，未添加ci项；删除状态保留，不擅自恢复框外旧荆棘。用户FirstStep新布局为1×1，本轮不写入Unity、不调整出生/危险/连接、不重放前三/四关。

12项直接相关Node检查通过，覆盖13房分类/前景顺序、错层旧新增项坐标与patch不变、伤害身份导出、装饰过滤、删除不恢复及贴纸/装饰回归。旧缓存若曾把ci作为普通装饰放进无登记房间，仍允许查看并保留草稿，明确unbound/reviewRequired；不让新增绑定校验把旧稿判无效后回退空稿。新增危险素材的绘制入口仍要求本房原生绑定。

独立IAB在FirstStep原基线试画一格ci到主体上方，危险层独立开关、Undo/Redo通过，无browser error；导出31格危险图形及3个原生伤害区域，关联/顺序正确。自动下载(12).json是QA稿，不是用户定稿，副本.utmp/thorns-20261102/qa-export.json，不得自动采用。测试浏览器独立于用户Chrome。无Unity C#/asmdef修改，不需要编译；无Play/全量或长测试/主仓库提交推送。
