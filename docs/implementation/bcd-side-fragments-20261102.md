# B/C/D两侧旧裁切碎片清理

用户反馈两侧有奇怪对象。已查明44个RetainedVisual独立Sprite在明确交付(4)/(7)/(9).json中均标deleted=true，但旧写回仅处理Tilemap与保护边，遗漏独立Sprite。旧裁切关联RetainedPhysics及OriginalWalkingHeight辅助对象也有遗留，其中B仍有8个启用碰撞。不是规则瓦片新增内容，不是用户当前布局。

按源Renderer稳定ID逐个对照sourceItems/changes/deleted及materialized items缺席后删除44视觉残片；一并清除27旧裁切碰撞（含已停用项）、5旧门口工具踏板，合计76对象：B24/C35/D17。它们仅含生成Transform/SpriteRenderer/BoxCollider/Effector/Protection标记，无业务机关/外部引用。B原生4个oneWay spawn保留，不属于OriginalWalkingHeight工具踏板。删除计划含每对象来源和原因，备份.utmp/bcd-side-fragments-20261102/before。

已保存重开，三房残片/旧辅助对象计数0，默认出生Safe，B4原生单向平台Effector及usedByEffector保持。语义比较确认其余所有对象组件与Tilemap格位/资源/矩阵/颜色不变；原检查点/奖励/能力/端口不改。更新Scene accepted-current SHA与3张连接图预览，旧SHA/失败及原JSON保留。无Play/Unity C#/asmdef修改，MCP刷新后读取Console。C旧裁切物理此前已停用，本次不将清理当作C长断崖通行修复或运行通过。

后续写回必须同时对照Tilemap、独立Sprite裁切对象、关联独立物理的删除状态及最终materialize结果；不能只核对计划内地块命中，而遗漏计划外仍在显示/参与碰撞的对象。whiteFrame不再自动生成Unity白墙。浏览器/缓存/冻结rooms.json不动。
