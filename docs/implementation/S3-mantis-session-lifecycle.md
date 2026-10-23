# 螳螂活跃弹射：受击、退出与跨场景（2026-10-22）

Ember0.21.2/platformer-2d0.11.1。P01/P04框架缺口已闭合；本轮是S3产品接线验证。当前认可WaveTrajectoryCandidate保持不变，Mountain只读。

## 输入与入口

三个用例先在Travel with Mantis房间通过合成键盘实际挥旗、登台和原蘑菇触发带乘员弹射，确认请求活跃后操作。受击用独立场景WindwardTravelMantisHit（从原候选复制，仅增加默认禁用的诊断接触陷阱），实际重叠触发伤害；退出调用PlayerModule.ExitToMenuAsync(flow,null)，不新增存档；跨场景调用正式EnterLevel直接进入Cloud表现候选，没有先返回菜单。

## 首轮证据

`evidence/s3-carrier-probe-20261022-065917.txt`：2通过1失败。目标120FPS、fixedDelta约0.02，实际FPS如下。

- session-7受击通过，51.673FPS：实际接触扣血1发生在载具请求仍活跃时。当前方案反应关闭，玩家没有进入life.hit，载具请求正常到期、不重复接受。24个物理后样本均保持同一承载，记录精度内双方Y位移差、Y速度差最大均0。
- session-9跨场景通过，87.532FPS：新玩家owner提交，观察20步后新载具无弹射、新玩家无旧自有风，D输入可移动；旧场景、玩家和载具卸载，保留的旧弹射对象IsLaunching=false，旧风失效，TimeScale恢复。
- session-8首次失败，84.378FPS：正式无存档退出、会话释放、旧场景卸载、旧请求清理、旧风清理、TimeScale恢复均通过；finally再次调用Leave触发Main重复转移，被误判为失败。修正仅在尚未处于Main时收尾Leave，保留原始失败和轨迹，不改产品代码。

## 边界

受击结果只覆盖当前认可方案的damage-only行为，不宣称击退/硬直、致死或完整复活通过。退出未保存，不等于S4/R保存回菜单完成；跨场景是受控正式入口，不等于原关卡出口业务已全接。旧请求失效通过保留对象的公开状态和旧场景卸载检查，不读写私有字段。

S3未整体签收。手柄暂缓，人工听感及其他原房间/机关组合仍独立保留。保护哈希见 `evidence/carrier-session-protected-20261022.json`（82项一致）。


## 退出复验与最终结果

`evidence/s3-carrier-probe-20261022-070403.txt`：仅复验session-8，1/1通过，实际41.636FPS；无重复运行受击/跨场景。全部清理完成，Console错误0，退出Play回到编辑态。本轮4次尝试，3通过1失败（测试收尾重复转场，已修复）。未修改产品或框架代码。

原始报告沿用通用历史字符串“no S3/P01/P04 signoff”和“inspect carrier gaps”；这些固定标签不表示旧框架缺口重开。当前权威状态仍为P01/P04已闭合、S3产品验收进行中。
