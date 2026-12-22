准备稿，未应用、未编译。任务根 WindwardRoomCameraPolicy.cs 为唯一候选，基于 Assets/Game/Module/WindwardFlow/WindwardRoomCameraPolicy.cs，应用前核 diff。仅 WindpathPilot.Active 且单屏，配置时缓存正式端口矩形，常规边界和修正完成后加 RawPosition 偏移。镜头轴向离缝 8.375m 内以二次曲线从静止加至 1:1，过缝时约 4.19m 提前量，切向超出口 5m 平滑衰减至零。位置函数可折返，无计时、无新相机、无提前换房。框架 ActivateCamera 会禁用旧镜头，保留现有 EaseInOut 0.5s。
vFBret2-192850586.csv 两次换房前10至后25样本，用实测旧 cameraY 还原混合比例，假设源镜头冻结在切换前两物理帧、目标跟随当前坐标、切向居中，估计上行最小纵向中心余量 3.25m，下行 2.98m。仅离线估算，需编译后复测真实镜头。重点验 FB 双向、横向直行、F5 两口折返、急停及是否出现空白边角。边缘将露出部分邻房和未铺地形背景，若露白明显需配合场景检查。

## V01 返工已应用
采用上方方案，不额外增大提前量。备份 camera-before.txt。横纵均覆盖，旧 vP 的 P4→P5 卡顿段 x169~172 共用渲染帧号1902，不能把物理累计 320ms 当作渲染离屏时长，横向由独验实走复核。
Windward@b79fd5655be1b8df 确认编辑态空闲后写入，MCP refresh_unity scripts compile=request，首次状态空返回，等待后重连一次成功，MVID 95ebdb6e-fdc4-483e-aabb-1e70526b6995 → 1337e5fe-5b68-4553-a1b6-42761f29e2fd，SeamOffset 存在且非编译非更新，Console error 0，既有 Ember 菜单归属警告，实际导入次数未知。
Windward/Windpath/F1 New Ready 后 Game View 聚焦执行 cameraFA.csx。evidence/cameraFA-193901783.csv 实走跳上 FA 并空返，Cross 0→1→2。上行交接时镜头 y17.095（原12.1875），下行 y31.91168（原36.1875）。切房前20后30步最小中心余量 3.9075 / -0.62554m，下行帧731多次物理步末两次中心越出，半高0.875碰撞体未完全越出。evidence/corners.png 为四张原图缩略，角色可见且画面四角背景覆盖。有限截图不证明逐帧可见或所有折返无晃动。退出后核实 FrameworkScene 干净、编辑态 idle、Console error 0。已交独验。
