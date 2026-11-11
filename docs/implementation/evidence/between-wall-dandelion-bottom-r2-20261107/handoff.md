# 墙间蒲公英 r2：补齐底部断开的一行（2026-11-07）

用户反馈：“下面空的一行补齐”。本轮继承[r1](../between-wall-dandelion-preview-20261107/handoff.md)，保留r1文件，另存r2候选。

将抵达原下边缘的11片主体按原像素、原材质向下延伸一格，填入 `y122.5—123.5`。左右边、中央灰岩柱和森林柱延伸到预览底边，不增加横向封口。此行位于原坠落伤害带内，登记为主体视觉延伸（无碰撞），不铺新的可落脚地板；原坠落路线、伤害、平台、机关、贴纸、检查点和已确认邻关接缝不变。

- [底部调整前后](bottom-before-after.png)
- [原版与r2完整玩法区对照](comparison.png)
- [完整房框](candidate-full-frame.png)
- candidate-native.json / candidate-plan.json：r2候选与范围；bottom-changes.json：新增11片清单。
- checks.json：r1全部既有地图及Sprite逐项不变；新增片精确复用原贴图UV；碰撞、伤害和接口不变；1385份正式文件和已批准候选哈希未变。
- parent-hashes.json：r1数据和行为计划哈希；原版数据、资源映射与机关/伤害计划沿用r1。

状态：候选待审阅，仅本地保存；未写Unity/网页、未发布、未Play。r1的29形外手动图映射及正式侧口契约待办继续保留。
