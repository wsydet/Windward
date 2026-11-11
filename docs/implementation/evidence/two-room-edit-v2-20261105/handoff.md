# MushroomForest 候选v2：下部背景、平台支撑与顶部边角（2026-11-05）

用户要求继续预览调整，未授权采用第二关。本轮没有修改任何Unity Scene、C#/asmdef、采用JSON或正式关卡。JumpMushroom第八版已在上轮保存，本轮不重放4机关位移。

## 候选改动

- 下半部从左右侧墙向内补枝叶/深色森林背景，底部增加低矮背景轮廓；中间蘑菇跳跃区域保持留白。不恢复旧蘑菇装饰。新增背景687格，均为无碰撞背景。
- 两格平台保持网页x13～15/y9，左端由平梁改为项目已有左斜支撑原图Sprite435；右侧仍是平梁。真实原Tile见checks.json，不翻转或新绘无关图，不增加第三格/主体碰撞。
- 顶部4个口侧主体格(x2/7/26/31,y0)使用上方画外邻域，封顶角改为连续侧边，内部黑色保持；实际主体占用与出口尺寸/位置不变。
- 左侧隐藏墙、两只新增蘑菇及已有机关、危险、平台、主体和碰撞占位与上版候选一致。
- 上半部背景排序保持上版；下部枝叶在新深色岩壁前。正式采用时需要明确两套背景Tilemap排序，不能依赖同order创建顺序。

完整预览mushroomforest-candidate.png；前后v1-v2-comparison.png；局部details.png；隐藏墙揭开图mushroomforest-revealed.png。使用真实PNG最近邻拼接，无缺图。10个背景特殊片上轮保留，本轮剩8个不受29形覆盖，继续保留原图，不称29形完整覆盖。

candidate-draft.json与candidate-plan.json为待确认计划。单向平台platformCreation尚需正式实例化真实Effector并登记；原空隐藏墙_visual=null，采用时必须正常绑定原Tilemap并验证触发/消隐。不能直接用旧move-only工具重放此候选。

## 飞书认证核对

用户明确本机有两套认证并要求使用另一套。profile list显示windward-miaoda（当前，无用户登录）与cli_aacd99f2eff81bd8（吴彧）。后者auth status --verify成功，已有用户令牌可自动刷新，含spark:app:read/write；无需扫码。

但以--profile cli_aacd99f2eff81bd8 --as user执行apps +git-credential-init --app-id app_17hb7jtcyk3，服务端返回400002579“无权限访问该应用”。未切bot、未改remote/权限、未改全局默认profile，也未重复发起OAuth。按官方Git credential流程已停止后续推送/发布，未绕过权限。

网页本机提交仍为2bbe74d，尚未推送/发布；线上仍86b9f88。后续应使用有此妙搭应用开发权限的用户认证（或由用户在应用中配置授权），不能称另一个用户令牌有效即有应用开发权限。本轮旧二维码无需用户扫码，不能复用已过期链接/device code。

本轮checks.json通过候选占位/机关/出口/原PNG/正式Scene SHA保护核对，未进行Play验证。
