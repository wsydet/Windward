# FirstStep右上角内部黑块与网页铺设选项（2026-11-03）

用户反馈最右上格应为纯黑块，但自动邻域选择了外露拐角。现规则只根据八邻域，无法表达同一邻域下用户要求的纯内部填充；新增显式terrainFill=interior意图，仍为同连接组原生规则瓦片并保持实体碰撞。

范围：网页新增“内部黑块”缩略图与“自动边角/内部黑块”选项，笔刷与框填同层替换、联动碰撞、可撤销；自动模式原规则和原稿保持。导出含显式意图与对应Unity规则资产路径。FirstStep仅右上网页(41,0)一格转为内部黑块，保持所有其他Sprite/占用/碰撞/机关及新底行死亡区。不因外观反馈更改通用所有拐角映射，不重绘其他已采用房间。

使用ember-level-add-terrain、windward-create-room和Unity MCP；官方guard已通过，复用Upsert/Configure保存项目自有EmberTerrainTile，不改框架和C#/asmdef。写后保存重开、刷新Console，更新本机Unity副本和回执。备份.utmp/interior-rule-20261103。原10项地形/填充直接相关Node测试已通过；专项内部填充验证随后追加。

已保存重开：256邻域规则全部使用原纯黑Sprite，实际归一化Sprite的纹理/UV与源图一致，目标格实体碰撞存在。Scene语义差异只允许目标格Tile资源替换，其他格/矩阵/对象/组件不变，刚补底行死亡保持。Unity副本和accepted-current SHA已更新。2项专项内部填充测试、10项原相关测试通过。没有C#/asmdef修改，无框架变更或全量关卡重绘。

最终MCP资源刷新idle、Console错误/警告0；独立网页确认内部黑块按钮切换成功、底部透明死亡区显示、browser error0，截图evidence/firststep-14-writeback-20261103/interior-web.png。制作回执room-production/wwr-forest-0af5b60b7abb823f/20261102T1827204167351Z-handoff.json。注意Ember返回的是归一化派生Sprite，首次对象引用比较false不能作为图源失败，保存重开以源texture/UV一致性复核已通过。
