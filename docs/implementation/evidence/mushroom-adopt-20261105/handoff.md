# JumpMushroom 蘑菇落地正式采用（2026-11-05）

用户已明确采用上一轮候选，授权写入Unity并同步网页；原对象身份、行为参数与Right/2出口保持。

## Unity保存重开

经Unity MCP核对Windward实例、技能guard为空、FrameworkScene已保存且干净、编辑器idle。执行既有原生机关写回工具的保存分支，只消费上一轮经过验证的一个移动：原世界位置(36,30.25,0)→(37,30,0)，右移1、下移0.25。使用原GameObject的完整GlobalObjectId定位并登记Prefab Transform覆写，未复制或替换机关。

保存关闭后通过独立PreviewScene重开核对：GameObject与蘑菇组件完整GlobalObjectId保持，5个非Transform组件（Mushroom、Presentation、Animator、BoxCollider2D、SpriteRenderer）的序列化参数保持；209个组件身份与路径集合一致。17张Tilemap逐格Tile、Sprite、变换、世界顶点、颜色与排序全部一致；另一独立Sprite保持。只有蘑菇根Transform位置发生预期变化，Unity保存同时规范化主体Tilemap的内部Sprite缓存索引及Tile flags，不能误称场景磁盘文本只改两行。实际格子、显示和碰撞未改。详见before-native.json、after-native.json、reopened-mushroom.json、save.json、preservation.json。

3076份受保护文件指纹中，只有本关Scene变化，其余3075份保持（含其他正式Scene、房间配置、GUID/meta、冻结rooms.json）。Right/2相关原生组件与其他端口参数保持，Top/4未配对问题继续保留，未自动连接邻关。

Unity内UnityProgress.json与JumpMushroomResourceMapping.json已更新并经MCP同步导入；FrameworkScene恢复原干净现场，Console error0。无Assets C#/asmdef修改、无代码生成、无Play/路线测试或全量长测试，不需要项目代码重编译；执行工具为MCP内存脚本。未提交或推送Unity主仓库。

## 网页采用基准

旧快照unity-7da55282c4447b20b555→新快照 **unity-31d265cd9c80060d48cf**，仍为7个已采用房间，其余六关对象数据保持。JumpMushroom原patch、地形、碰撞意图、端口及待办不变；更新当前SceneSHA和resolvedMechanisms。机关目录来源位置更新到(37,30,0)，网页触发矩形左上角(15.3,15.5)，显示图与PPU/透明区保持。没有将这次已消费位移留在patch中，unityMechanismMoves为空，避免重复叠加。

ResourceMapping附加原生机关身份与当前位置，旧placements/nativeMaps保留。旧候选与Downloads中间导出仍作为历史证据保留，不删除或覆写；它们基于旧位置，后续不能在新基准上再次导入/重放旧位移，应先核对来源并重基。

定向Node使用网页真实模块验证新位置、待写回位移0、原patch/端口/待办与其余六关保持，见web-check.json。Vite构建第一次在沙箱重命名输出时EPERM，正常用户权限重跑成功；precommit通过。仅2份网页数据文件提交到独立妙搭仓库，提交 **3a7e3a7** 已推送origin sprint/default，发布 **7704524190376447275** 已finished，commit_id为3a7e3a7b9690cee6fe5db25d3fe9135587bf9e93、error_logs为空。

发布后新建独立核对页，等待素材加载完成，Unity基准状态下第7关“机关”列表直接显示15.30/15.50，真实图像已落在原柱顶。选择后可见机关选区，未移动或保存云端草稿。线上真实导出到Downloads/Windward-地形草稿-2026-11-05 (2).json，核对resolvedMechanisms世界位置(37,30,0)、完整原实例身份保持，unityMechanismMoves为空、patch无机关位移，确认已消费位移不会在后续写回重复应用。浏览器error0，见online-adopted.png和online-export-check.json。

## 接续边界

本次只采用已确认的一个蘑菇位置；上一轮机关遗漏清单未全量接入，不删除未登记的原生对象。Right/2由用户后续单独处理。旧素材、云端草稿和缓存保留，不重新导出冻结rooms.json。后续写回必须从本次新来源位置和SceneSHA开始，不能重复使用旧候选moves.json。
