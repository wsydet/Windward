# 新版图集与图层接入回执（已完成）

本次授权是接入图库和渲染规则，不包含重铺、保存或修改正式房间。Unity场景与网页冻结rooms.json保持；旧PNG、meta、SourceTile及规则不删除。素材整理之后仍需逐房迁移，不能将“新版选图面板上线”理解为旧素材已无引用。

来源：已确认的canonical-atlas-preview-v1-20261104。35张实际美术图集、932份原像素图形、958条逻辑引用；另保留一个未覆盖形状诊断图，不作为正常美术。15套29形规则＝8主体＋5背景＋2主体覆盖，22个手动分类。像素相同而排列不同的原图不再重复存放到新图集。

Unity目录为Assets/GameResource/Windward/ArtAtlases，统一登记表为Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json。图集切片用稳定逻辑名称、Sprite ID及实际localFileID加载，不能按单PNG取第一张Sprite。已有新版候选Tile／Material保留GUID；原生尺寸、PPU10和每片Pivot保留，不生成新碰撞轮廓。

新入口：Windward → 关卡 → 新版图集与图层图库。默认关闭绘制。主体规则需要显式选择目标主体Tilemap、独立碰撞Tilemap和碰撞Tile；背景与覆盖规则只连接各自材质，保持无碰撞。手动特殊片及变体与自动规则共用Sprite，普通物件保持原生宽高；主体其他图形需显式走主体碰撞流程，不能当成普通装饰。

世界Sorting Layer从后到前为WW_Backdrop、WW_Background、WW_Terrain、WW_TerrainDecor、WW_WorldObjects、WW_Actors、WW_ForegroundOcclusion、WW_WorldHints。原Default保留ID0。普通装饰默认WW_TerrainDecor；只有声明允许的藤蔓／叶片，可显式选玩家前遮挡。视觉用途与图集独立，同一Sprite不为两个用途复制。UI Canvas、物理Layer、碰撞矩阵、相机剔除及Z不随之调整。

本轮只接入层定义、素材工具及玩家Prefab／风线／烟尘的渲染来源，不批量修改既有关卡Tilemap或机关实例排序。未迁移房间仍沿用既有排序；以后迁移关卡时需同时按视觉角色配置该房Tilemap与机关，才能对该房进行最终遮挡、落脚点和运行验收。

网页只显示新版主体和新版背景／覆盖／手动图库。旧数组、图片包与索引保留给未迁移房间和旧草稿渲染；不清理用户草稿或缓存。自动选择按连接形状和稳定种子确定变体；手动固定图形及变体，特殊片不参与自动池。图集在载入时按原像素尺寸裁出显示用Blob，不另维护单图美术源。

29形是当前已制作的基础连接集，未覆盖的其他八邻域形状仍显示诊断并要求明确指定，不能用内部填充或近似形状冒充。自动与手动共享图库不等于所有47种归一化八邻域都已经制作。

验证范围：本次15库与232手动记录的定向数据检查、35图集／932切片像素与元数据核对、Unity实时引用与层顺序检查、离屏显示预览，以及网页构建／线上图库检查。不得将本轮验证描述成全量Unity测试或正式关卡Play／Undo／存档验收；这些需要在逐房迁移阶段按授权验证。

已完成：Unity实际932张纹理像素SHA256、958条Sprite映射、1686个规则／固定图形Tile及232条手动Tile／Material，错误0；两端1305例稳定变体一致，种子37保留、原生底部Pivot放置偏移通过。编译主动请求并核对，新程序集最终MVID 3e6ca763-5131-41d5-be9f-a4c020185754。用户重连后编辑器idle、Console无编译错误，FrameworkScene未脏。

网页最终提交8c7122c96b1b0625756391e8b84f34230d4a5269，发布7704325822724689165 finished，入口 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 。typecheck、precommit、Nest与Vite构建通过，图库加载及普通／显式遮挡选择已在线核对，无图片缺失；未点击画布或保存草稿。旧稿自动连接保持原行为，新版按各自材质计算。

33个正式Scene指纹不变；923项旧美术／保存场景保护文件不变；8647个既有Development资产GUID不变，含915个本次重绑的既有新版候选资产。玩家Prefab只有排序字段变化，TagManager只有Sorting Layer表变化。一次性误建的120个新重复规则定义经入站引用审计0后退出Assets，完整保留在.utmp/atlas-layer-integration-20261104/superseded-new-candidate；旧素材没有移走或删除。

本目录包含unity-verification.json、unity-sprite-references.json、cross-platform-verification.json、protection.json、web-release.json和实际显示图。临时文档已更新；后续以实际Assets图集与CanonicalArt20261104/catalog.json为美术源，不从历史单图候选重新覆盖。
