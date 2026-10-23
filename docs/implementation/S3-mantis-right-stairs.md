# 螳螂原房间右阶梯连续组合

2026-10-22；Ember0.21.1/platformer-2d0.11.0，认可WindwardWaveTrajectoryCandidate不变。使用unity-mcp既有正式入口，Mountain只读，无部署或Git提交。

核对剩余门槛：云房物理出口与蒲公英弹跳完整几何链已有通过证据，不重复运行。本轮新增product-mantis-right-stairs，原诊断台阶(62,53.65)→真实挥旗→原螳螂实际风驱→追赶登乘→跳离至原地形→右阶梯三次连续普通跳。前段作为新组合的连续前缀，不另运行旧独立标签。

地形来源 Migration/Mountain/s3-collapse-room-forest-1820702166.json：阶梯目标X85.3/87.8/90，原顶面Y52.75/54.75/57.75，各匹配实际原boxes；接近点X82顶面50.75。没有添加支撑或修改原几何，沿用原候选场景。不是原检查点起点，不计完整出口，不含机关弹射乘员下降；要求LaunchCount=0以明确P04-D01独立范围。

仅新增Editor键盘驱动，记录每物理步位置/速度、载具速度/风/支撑、自有风/动作与每层实际接触碰撞体。运行状态待补，不将静态目标匹配算通过。

## 实际结果

报告 evidence/s3-carrier-probe-20261022-025657.txt：新增1/1通过、0失败，CLEANUP COMPLETE=True。目标120、实际平均FPS56.508，fixedDelta约0.02，Input System合成键盘，不宣称稳定120或人工键盘观感通过。逐步轨迹同前缀 real-wave-route-Mantis-right-stairs.tsv。

三个落点依次(85.06,53.64)、(87.73,55.64)、(89.68,58.64)，均接触SourceDandelionRoomGrid原地形；终点持续8物理步落地，载具LaunchCount=0。没有途中复活、重开会话、Motor改位或人工风。初始仍为局部诊断台阶，不把它计为原检查点/完整房间出口。没有本轮运行失败或产品修复；已有失败证据不删除。

保护证据 evidence/mantis-stairs-protected-20261022.json：82个既有方案/配置/输入hash全部一致。P04-D01、P01/P04、S3签收保持未完成；手柄暂缓、听感待确认。
