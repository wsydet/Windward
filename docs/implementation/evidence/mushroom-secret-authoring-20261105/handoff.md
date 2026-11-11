# JumpMushroom 隐藏墙与第二蘑菇候选（2026-11-05）

## 用户范围

以用户上传的 `Windward-地形草稿-2026-11-05 (5).json` 为基础，隐藏墙覆盖左上房间，右侧高台新增蘑菇，补齐网页编辑能力。先看预览，确认后才写入Unity。原正式关卡、右侧出口元数据、连接图不在本轮候选中额外修改。

## 当前候选

- roomId：wwr-forest-ddcf6fc698203d14；Unity采用基准仍unity-31d265cd9c80060d48cf。
- 隐藏墙保持原完整GlobalObjectId、行为参数与关联；视觉覆盖由5×6扩为13×7，网页左上(1,1.75)，世界矩形(22,37.25,13,7)。原生10×10切片逐格九宫扩展，91格，无PNG拉伸或新增实体碰撞。黑色内部、边角取自原隐藏墙。当前图为静态候选，实际触发后的消隐效果尚未验收。
- 右台蘑菇采用本关原向上蘑菇模板；网页触发区(36.3,12.5,1.4,0.5)，根世界位置(58,33,0)，台面高度33。新增稳定ID为web-mushroom-7ef4e181-1f85-469a-bec7-d069b2c4c554，正式采用时分配新的Unity对象身份。原蘑菇(37,30,0)保持。
- 原1542项changes与1716项added完整保留；只追加1个蘑菇及secretWallEdits。其余31份用户草稿房间逐项保持，见preservation.json。没有把用户抬高的右台恢复到旧基准，也没有自行调整Right/2口。
- [完整候选](candidate-full.png)、[上下对照](comparison.png)、[细部对照](details.png)、[可导入候选JSON](candidate-draft.json)、[显式机关写回计划](authoring-plan.json)。user-resolved.json和candidate-resolved.json为真实网页模块输出，预览只组合原始/规范图集PNG，最近邻整数像素显示。

## 网页能力

机关页新增：选择原生蘑菇模板后点击台面放置；可选择、整体移动、删除新候选、撤销、重做、导入导出。原机关不允许删除/直接复制。新增蘑菇只接受已登记模板和独立ID，不允许草稿伪造源绑定或替换行为参数。

隐藏墙页编辑选中原墙的左、上、宽、高；沿用原生九宫切片，宽高3～100整数格，偏移相对来源按0.1格像素对齐。原墙整体位移仍与覆盖区同步。当前只支持已有原图的隐藏墙；空视觉墙明确拒绝凭空补图。后续若需要非矩形覆盖，应另增逐格遮罩编辑，不能声称本轮已有自由轮廓笔刷。

导出新增unityMechanismCreates、unitySecretWallEdits；原unityMechanismMoves继续保留。Resolved中新蘑菇标记provisional，模板完整来源字段仅用于原生参数追踪，不能将模板GlobalObjectId当新对象身份。新实例必须消费独立创建计划。旧move-only工具遇到创建/覆盖命令会明确拒绝，防止静默漏写。

## 核对结果和边界

- 真实目录定向校验tools/check-mechanism-authoring.mjs通过：原墙角片保持、91格扩展、原蘑菇保持、独立身份、世界换算、整体移动、JSON往返及6种非法输入拒绝。
- 完整网页模块在用户草稿基础上验证、materialize及导出通过；浏览器实际点击新增、选择、整体移动、撤销/重做及覆盖编辑通过。真实下载browser-export.json有1个创建、1个覆盖、0个旧机关位移。浏览器测试的新增蘑菇临时落点用于检验按钮，不是最终候选位置；候选以candidate-draft.json为准。
- typecheck、precommit、Vite生产构建通过；页面无浏览器error。browser-ui.png保留实际操作页面。
- Unity MCP只读取idle、无Play及官方guard（null）；FrameworkScene干净。没有打开/保存目标Scene，没有修改Unity C#/asmdef或资源，无需声称进行了本轮Unity代码编译。原目标Scene SHA仍4d3c970ebf5012fe35489ce219a886352a5d840e4e1c61056e342492543f7f53。
- **尚未执行本轮新建蘑菇、隐藏墙覆盖的Unity预览事务、保存重开或运行触发验证。**确认后先按正式API在独立候选验证，再保存正式Scene；隐藏墙保留原Tilemap/Composite触发器、消隐组件、原身份和关联，不能加实体碰撞。新蘑菇保留模板Prefab与覆写，使用公开Configure分配独立来源ID，再验证关联和参数。保存后再更新来源目录、SceneSHA、Unity采用JSON和网页基准，消费已采用命令，不能重复创建。
- 上轮记录的两条旧贴纸Awake初始化异常仍未修复，不将此静态候选或网页校验当作正式试玩全通过。
- 不删除旧素材/草稿/缓存，不重导冻结rooms.json，不提交推送Unity主仓库。

## 发布

独立网页提交36864b1已推送origin/sprint/default；发布7704546297445846307已finished，commit_id与36864b1一致、error_logs为空，线上UI已核对：蘑菇模板/新增入口与隐藏墙覆盖编辑器可见，当前Unity基准正确，浏览器error0，未保存云端草稿。候选布局没有发布成Unity基准，也没有保存到用户云草稿。
