# 蘑菇网页接入与落地候选（2026-11-05）

用户授权：补接当前关蘑菇的显示、选择、整体移动、撤销、导出，写回保留原对象身份和行为；检查其他遗漏，更新临时文档。只先给落地预览，不写正式布局、不改Right/2。

## 接入

mechanisms.json保留原三消失平台，新增JumpMushroom原GameObject 5293099725790238228、组件2758147557789400431和原_sourceId。来源Scene与行为SHA/世界位置显式绑定；原生20×25 Sprite/PPU10、完整透明区与触发范围分别登记。PNG从真实mashroom.png原切片提取，无重画/缩放/改色；独立素材包354字节、1文件，上传同应用bucket，旧素材包不覆盖。

网页机关项不再写死消失平台，蘑菇用真实Sprite绘制并显示方向/触发范围，可选择、整体移动、撤销。禁止复制/删除保持。移动仅修改既有id的dx/dy，导出resolvedMechanisms与显式unityMechanismMoves；临时Blob图片地址不写入原生绑定。可见绘制保留Sprite透明边，点选使用真实1.4×0.5触发范围。

## 候选

原Unity对象位置(36,30.25,0)，可见底部悬空0.25格且偏在柱顶左侧。候选为(37,30,0)：右移1、下移0.25。原小柱顶面world y=30、x范围[36,38]，新可见底部与触发器底部均为30，可见横向范围[36.3,37.7]在支撑范围内。仅移动该对象，图片/PPU/参数/碰撞尺寸、地形和Right/2不变；完整候选JSON为mushroom-ground-candidate.json。正式Scene、UnityProgress和网页采用基准仍保持原位置，待用户确认。

## 已核对

Node定向核对显示范围、选择层、整体移动、Undo、导出世界轴、禁止复制/删除、布局其余内容保持与排除临时图片URL通过。独立本机8843浏览器实际选中机关，用1格右移及0.25格下移，真实导出Downloads中的(1).json，再连续撤销两步回到14.30/15.25；Console error0。导出解读与预览候选一致，见browser-export-check.json及local-edit-candidate.png/local-undo.png。

通过Unity MCP执行工具脚本的saveToScene=false分支，直接用真实浏览器导出的移动清单，在PreviewScene移动原GameObject到(37,30,0)，身份及5个非Transform组件逐项序列化保持（Mushroom、Presentation、Animator、BoxCollider2D、SpriteRenderer），回执writeback-preview.json。未保存原Scene，无Play；33关Scene SHA逐份保持。FrameworkScene干净，Console error0。没有修改Unity C#/asmdef或新增Assets资源，未触发项目代码编译。

本机旧8831页因同URL模块缓存拿到旧mechanisms.mjs，出现缺少mechanismLabel导出；没有清缓存，而是使用新loopback端口8843隔离核对。此问题不当作线上加载故障的证据。候选差异图来自保存Scene真实像素投影，仅蘑菇的位置变化。

## 其余遗漏

只读打开当前33个内容Scene，统计activeInHierarchy且组件enabled的实际Game组件，并扫描所有活动Game类型交叉核对，排除表现组件重复。活动蘑菇19个（本轮登记1，余18）、蒲公英19（未登记）、原生消失平台17（仅既有3登记，余14）、螳螂/云载具11（未登记）。秘密墙32、检查点40、解锁触发区1单列为交互/恢复对象，不能当普通装饰移动。危险区、拾取物、单向平台已有独立目录，不混入该缺失计数。完整逐房清单见mechanism-audit.md、native-audit.json、all-active-game-types.json。未自动补接/搬动其余对象，未把未登记对象从Unity删除。

## 发布接续

服务端沿用现有FileService.createSignedUrl同bucket签名，追加1个素材包；旧包、旧草稿/缓存和Unity基准保持。最终类型检查、precommit与Vite构建通过。独立网页提交5a50cd148e4af5131029826b6fefddb77465891f已推送origin sprint/default；发布7704521792154553611已finished、commit_id一致、error_logs为空。发布处理中返回的commit_id暂为上一版，完成后已变为本轮提交。线上加载/显示核对结果见下方续记。不提交推送Unity主仓库。

## Prefab身份补强

审计确认同Prefab的多个实例共享targetObjectId，不能仅靠该源编号区分。本轮给蘑菇补全GameObject/组件的GlobalObjectId（含Scene GUID和targetPrefabId），网页editorId采用完整实例身份。原三组消失平台保持旧ID，未迁移。原生写回脚本按完整GlobalObjectId定位，并校验StableId、来源Scene/行为指纹和来源世界位置；伪造另一Prefab实例身份的负向用例已拒绝，未打开写入场景。最新Node序列化及Unity预览写回重新通过；之前本机浏览器真实导出/撤销覆盖交互，最新实例身份字段由Node导出与Unity匹配核对。最终候选JSON已更新到完整editorId；Downloads(1).json为本轮交互测试的中间导出，不作为最终候选采用。

## 线上发布后复核

发布完成后重载同一独立核对页，等待素材加载完成。第7关“机关”页已列出弹射蘑菇↑，原坐标14.30/15.25；选中后只有机关层进入编辑，真实原Sprite可见。点击右移1格、吸附改0.25再下移，得到15.30/15.50，与候选一致；保存online-candidate.png。随后连续撤销两次回到14.30/15.25，Console error0。未点击保存云端草稿，未导入改写用户草稿，未写回正式Scene或右侧出口。最新线上显示与选择/移动/撤销已核对；真实下载导出在本机浏览器完成，最新完整实例身份由Node序列化及Unity预览匹配验证。
