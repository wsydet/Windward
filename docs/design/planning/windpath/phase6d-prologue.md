# 6D · 序章五关

沿用 6C 的 windpath.pilot.v1、P1、P2 身份和 P2 的 windpath.p2.flag。正式生产入口为 WindwardRoomProduction，资产位于 Assets/Game/Development/Windward/LevelAuthoring/Windpath/Prologue。P3–5 复用 Wave、PrologueA 镜头和原宿主，不开放其他能力。四条双向边均接 Right/1 到 Left/1。P2 右口仍需授旗后使用。

|房间|内容场景 GUID|出生和局部调整|
|---|---|---|
|P2 旗坡|b3c2f4f06fbff4c4582c037bc3012c8a|移除 x39–40 止步墙，在高台末端 x37–38 加实体顶面 y11.6，门内 x38–41 顶面 y9。|
|P3 顺风桥|89c25456c1113734ab2a770593cb3798|(94,13.91)；桥面 y13、顺风 x16–26，下层 y3.5 沿左侧三阶回到桥面。windpath.p3 只作直达定位，不自动存盘。|
|P4 逆风台|ce47814baed87bd47bb0b428288b6806|(138,8.91)；两道逆风，windpath.p4 蓝台恢复 (147,8.91)，沟内补两级单向回台。|
|P5 回湾|91a7ac246b593de4db92cfeb889bfde2|(176,8.91)；windpath.p5 蓝台恢复 (187.6,8.91)。下层 prologue-sticker-13 在 (195,6.45)，用本房独立目录。上层通向旗台，右端保留保护墙，无 F1。|

候选脚底坐标分别平移 (100,13)、(147,8)、(179,8)。局部坐标只扣除各房 x 原点 84、126、168。风区以原生 WindwardWindField、WindwardWindReceiver 合成，叶片显示抵消。白盒不含最终美术。

五房默认点和八个门内落点静态检查通过，预留区障碍数均为零，起点 P1 共七个可达状态。首次直达 P3 命中从中途启动时丢失授旗历史的问题，后续处理见任务回执。

## 运行与恢复

单独打开 FrameworkScene，用 Windward / Windpath / P1 New 从头开始，或 P3 New 直达风桥。直达沿用 P2 的授旗事件，先绑定路线，再用同一份进度检查可达性和开始游戏。P3 注册无碰撞的恢复标记。Continue 使用本次编辑器会话最近的 6D 试点档。试点目录为 .utmp/windpath-pilot 下独立编号的 WindpathPilot6D，原 6C 与旧路线档保留。

实施实走从 P3 起跳，顺风过桥，P4 两处逆风区挥旗，P5 上层未取贴纸，再折返走下层，收集 13 后保存成功。P4 沟内增设两层回台，高度 4.6 和 6.4。P2 高台末端改接双向步行口。当前只交付正式关卡白盒，章末止于旗台，未接森林。视觉记录只覆盖地形、旗台和风向叶片，未验收最终美术。
Windward@b79fd5655be1b8df，复用 fix.md 编译记录。全新隔离档 RunId 348aae5d3ea3430caaffc76f77fb322c。键盘回放 vc.csv P1→P2 授旗一次、挥旗上岸，P3 挥旗数保持1、+8顺风153样本，过桥到 P4 逆风 -8。蓝台第三次保存后以 RequestEnvironmentalDeath 请求环境死亡，vdeath.json 恢复 (147,8.89)，能力保留。vd.csv 见 +5、−3 的抵消与 P5 回湾 +8，四次过门。vupper.json 上层背包空，ve.csv、vlower.json 下层拾取13提交1次。
退出 Play 再 Resume，vresume2.json 同局恢复(187.60,8.91)、挥旗与唯一13。vf.csv 逆向 P5→P4 再回 P5，vdup2.json 再经下层(195.43,6.39) 仍仅一件，提交0。保护清单1055哈希一致，Console 0错误。输入清理并退出Play。未逐门倒走其余三口，未测试自然陷阱致死、构建或人工手感。新档P3试玩交收尾。
