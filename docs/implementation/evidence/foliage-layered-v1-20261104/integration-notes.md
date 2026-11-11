# 枝叶背景与顶层碎屑接续

背景共用 forest-foliage-29：29主形（13原片＋16新增）、10同部位变体、4手动特殊图，共43款；两张原图的27切片RGBA逐一相同，仅排列不同，source-pairs.json保留双源GUID/fileID映射。原生10×10／PPU10／中心Pivot，新增图只取原方向像素与调色板。top6原5片仅手动，无碰撞，不旋转镜像。

网页 legacy/layered-decorations.mjs 使用独立占格与 decoration 前缀元数据，自动稳定种子、手动固定外观，原特殊图不进自动池。虚拟空层 windward:foliage-background／windward:top-fragments 只在内存补充定义，不改冻结JSON；排序读取绑定主体再取前后位置。旧装饰默认目标明确排除这两个专用层，旧索引及主体规则组不变。

Unity入口：Windward/关卡/枝叶背景与顶层装饰。候选根目录 Foliage29_20261104／TopFragments_20261104。107个枝叶Tile＝64自动种子＋43固定手动；另5个顶层Tile＋5个装饰材质。绘制默认关闭；使用时显式选主体与独立无碰撞目标Tilemap，验证同Grid、同Sorting Layer、相对Sorting Order、中心锚点及1×1世界格，不自动创建或调整场景对象。

未来草稿回写需明确将网页虚拟层映射到实际独立Tilemap，然后使用 WindwardLayeredDecorations.ResolveDraftTile（返回TileBase，支持背景及前景）。旧主体 ResolveDraftTile 返回EmberTerrainTile，只能委托枝叶；顶层固定Tile不能通过旧主体返回类型，调用会明确拒绝，不能强塞进主体回写。当前没有执行回写或创建场景对象。

规则／资产验证及离线图案通过；Unity主动请求编译且确认本轮MVID加载、编译／导入结束、Console无error。因用户要求先完成素材、暂不改关卡，场景绘制、真实Undo、运行相机遮挡与关卡回写验收延后。网页本地提交与构建完成；用户本轮明确授权后推送及发布成功，发布7704279600495086783的finished回执匹配f27c05a，线上图库核对通过；先前审批阻挡保留为历史。详见release.json与online-validation.json。

美术仍为候选待审阅：叶尖透明不是实体漏点；细条的重复感和复合角剪影仍可调整。29形不等于47形，未支持的18种显示诊断，不自动近似。全部原图、旧资产、正式场景、冻结数据保护核对见protected-files.json。
