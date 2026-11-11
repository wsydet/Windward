# 六关新版瓦片正式写入与网页同步接续（2026-11-05）

用户现已授权把确认过的六关美术候选正式写入Unity，并保存Unity采用JSON、同步网站及图层。本次范围为PrologueA/B/C/D、FirstStep、BrokenRoad；此前“不改正式关卡”的阶段边界由本次明确授权推进，未扩展到其他房间、正式路线/存档配置或旧资源删除。

## 已完成

六份原Scene路径和GUID、roomId保持，原玩法对象身份均保留。主体使用新29形原生规则与稳定种子，既有土石过渡/内部填充和用户微调按同图库指定保留。B牌子+0.8格，FirstStep草纹6片归位及地面草叶覆盖，BrokenRoad两处接缝均已写入。

Sorting Layers按既有WW角色配置：背景、主体、普通装饰、世界物件、Actors、玩家前遮挡。D混合背景内20片告示牌迁入同Grid独立物件Tilemap，有逐格from/to映射；每关增加空的PlayerForegroundOcclusion层，未把普通装饰自动改成玩家前遮挡。玩家Prefab既有WW_Actors保持。原生平台/危险/机关只调整Renderer视觉层，无物理、行为或身份变动。

保存重开1804格独立碰撞逐格Tile/Sprite/UV/矩阵/几何/颜色保持；509段原非视觉组件和Transform/Prefab序列化核对（剔除新增子层及明确Renderer排序字段）通过。原序列化身份无丢失。3163个保护文件中仅本次六Scene及网页unity-baseline.json变化，其他场景、Room/Graph/Config、旧图集、Scene meta和冻结rooms.json保持。

FirstStep11块木构保留手动Tile及原-0.5格Tile.transform，避免换成标准化规则后抬高；相邻一格黑填充显式固定forest2_0，保持原图。新增前的错误归一化资产保留为未使用历史定义，不删除旧素材。现有自动算法仍不能独立推断所有材质过渡，不能把本轮保留外观等同于纯自动生成。

Unity内JSON：Assets/Game/Development/Windward/AdoptedArt20261105/UnityProgress.json（网页采用快照副本）及ResourceMapping.json（逐格映射）。实际Scene仍为唯一运行基准，JSON用于交接，不新增第二套运行数据源。Unity均已识别为TextAsset。

网页采用快照为 unity-ba7ce0cce3a92d10c858。修改unity-progress.mjs安装实际Unity图层，canonical-art.mjs按登记绑定真实图层；首次读取保留原frozen来源指纹，旧云端草稿不被清理或覆盖。app初始化先登记拾取Sprite再登记图库，导出脚本遵循相同顺序，已修正本机核对中出现的索引漂移。

六关网页地形/装饰投影与保存Unity一致；BrokenRoad的8个塌落平台Sprite沿用既有网页机关代理框显示，身份、位置及行为未变，不能声称网页模拟机关。typecheck、precommit、Nest、Vite通过；本机浏览器新基准、普通装饰/遮挡分层加载，Console error0。Unity本轮无C#/asmdef修改，无需新编译；MCP资源刷新/保存重开已做，FrameworkScene干净，未Play/全量或长测试。

## 发布完成（当前状态）

独立网页仓库提交fdef8149c68d210a650d2f0e665805ce91996dea已推送origin sprint/default；妙搭发布7704427239298829616已finished，commit_id匹配、error_logs空。原网址 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 已更新，采用快照unity-ba7ce0cce3a92d10c858。

线上独立新页实际读取PrologueB、FirstStep、BrokenRoad并核对新版图层、牌子和草纹/草叶、断路接缝；图像缺失0、浏览器error0。截图见online-*-full.png及online-layers.png，详情online-verification.json。只读新基准及切换显示，没有打开或保存旧云端草稿、没有操作原Chrome缓存。8个网页文件已提交，工作区干净；Unity主仓库未提交推送。

此前“缺token/client_secret”是受限沙箱无法读取Windows凭据存储导致的误报。正常用户上下文auth status --verify确认现有授权有效并自动刷新，后续apps发布命令在正常用户上下文完成，无需用户重新扫码，也没有重配/升级CLI或调整权限。继续此项目时先复用现有授权；再次遇到同类误报先核对安全上下文，不清除或重建用户凭据。

后续编辑从新基准继续；旧链接云端草稿若显示旧版本提示，保留该稿，不自动采用或重放旧patch。旧rooms.json仍冻结。本轮只完成静态美术迁移与保存/引用/图层/网页核对，运行体验验收尚未执行；不删除旧素材。

## 证据与回退

逐关计划/应用/保存提取/图层映射见本目录对应JSON；preservation-verification.json、cross-platform-display.json、web-verification.json提供核对。原正式六Scene及meta位于.utmp/adopt-terrain-20261105/before，原unity-baseline在该临时目录unity-baseline-before.json。不要直接重跑apply.cs.txt（源SHA已变）；后续依据保存后的Scene续接。未删除旧资源，其他未迁移房间仍引用旧图，当前不能删旧美术。
