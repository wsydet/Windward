# 螳螂与云原表现独立候选

2026-10-22，Ember0.21.1/platformer-2d0.11.0。保持认可WindwardWaveTrajectoryCandidate，Mountain只读，无部署/提交。旧Prefab的实际控制器为Mantis collider.controller与Cloud CloudAnim.controller，非同目录其他未绑定变体。迁移16项依赖清单见Migration/Mountain/carrier-original-presentation-assets.json，保持原GUID/子资源切片/片段/事件，未迁入旧MonoBehaviour。

独立WindwardMantisPresentation/WindwardCloudPresentation场景与配置复制自原出口候选。保持碰撞体/原世界坐标，移除占位显示，原SpriteRenderer+Animator绑定在根节点，原曲线只控制sprite/visibility，云使用renderer.flipX避免翻转碰撞体。旧候选不覆盖。

旧规则来源MoveMachineControl/PlayerControl：有效重新登乘计数、离开时isStart，sitTimes>=2且离开触发isBack；离开窗tempLeaveFrame10，资格在>10后的步骤开启。FadeOut事件Back@.51666665回起点，FadeIn事件ReBirth@.46666667恢复碰撞。CloudControl：240/60秒后isCanMove=false并禁碰撞；Cloud-disapear事件RebirthPosChange@.5回起点，Cloud-rebirth事件EndRebirth@.33333334恢复。死亡强制返回另外依赖S4，尚未接通，不宣称完整复活。

WindwardCarrierPresentation负责原Animator参数与事件接收；WindwardCarrierMotion提供公开产品回位门控，暂态清理使用模板公开CancelLaunch/Support.Teleport；不改框架私有字段或现有正常运动参数。回位冻结时不接收新风驱动，恢复后清理云寿命/启动态与承载引用。旧场景未挂表现组件，正常行为不变。

新增product-presentation-mantis/cloud为原房间路线叠加真实原表现与返回周期，需完整组合回归；不重复旧独立标签。验收状态待运行，静态绑定不算通过。P04-D01独立保留，P01/P04和S3未签收，手柄暂缓，听感与人工视觉待确认。

首轮031541：cloud新表现完整路线/原动画返回1/1通过，实际99.216FPS，returnCount/originEvent各1；原点151.5,32.25回位后正常无人点头到32.42（原规则）。mantis新表现完成阶梯，最终X90.481停住超时（75.946FPS）；载具已回65,53.405，未据此改手感。静态核对出口附近无额外高于地面的阻挡盒，所有动画曲线均为SpriteRenderer sprite/color/enabled，不含Collider曲线。保留首轮报告/轨迹；补充输入、状态与墙传感器超时记录，输入丢失时重发同一D保持，用于区分输入驱动与几何。

## 螳螂第二次诊断与尚未运行的接缝修复

032011再次失败，实际79.926FPS，清理完成。超时位置90.481,58.64；Horizontal=1、D=True、state=accelerate、RightWall=none、Ground=SourceDandelionRoomGrid，排除保持按键丢失；不将该结果归为动画导致。原图/动画组合使此前略有差异的落地相位触发了候选重建中X91独立盒内部接缝，仍需受控修复验证，不宣称因果已完全证明。

已实现RepairMantisPresentationSeam工具：只在独立MantisPresentation候选，将Y56.75～57.75的X89～91与X91～98两个原始盒合为X89～98同厚度单盒；保留两原显示器，禁用原两碰撞盒，以相同layer单盒代替。集合占地严格相同，无抬地面/加支撑/移动墙体。旧候选保持不变。新建表现候选也包含同一修复逻辑。

执行场景修复前Unity MCP 127.0.0.1:8080服务断开，两次execute_code均为HTTP传输失败，未执行，不能把修复代码或静态候选算运行通过。服务恢复后需scope=all编译、确认0错误，再执行RepairMantisPresentationSeam并只复测product-presentation-mantis。云已通过，不重复。当前MantisPresentation场景尚无SeamUnion，修复未落场景、未签收。

## 连接恢复后实际应用与复验（032807）

全量Refresh编译完成，Console错误0；RepairMantisPresentationSeam已在独立WindwardMantisPresentation场景保存。同占地原盒合并X[89,98]、Y[56.75,57.75]，原两显示器保留。旧031541与032011失败记录、待办快照不覆盖；当前应用/运行状态另存evidence/carrier-presentation-seam-applied-20261022.json。

只运行product-presentation-mantis，不重跑已通过云。evidence/s3-carrier-probe-20261022-032807.txt新增1/1通过、0失败、CLEANUP COMPLETE=True；目标120、实际平均72.609FPS、fixedDelta约0.02、合成键盘。完整轨迹同前缀real-wave-route-Mantis-presentation.tsv。

同一次原检查点→下降自然登乘/离开→真实挥旗风驱→重新登乘→跳离→右三阶梯→跨X91（91.17,58.64）→相邻原地形94.66,58.64稳定8步，支撑碰撞体SourceMantisExitAdjacentGrid-SeamUnion。原Sprite与原Animator有效，returnCount=1/originEventCount=1，全部载具碰撞体恢复，回位原点65,53.5后受原重力正常落稳至65,53.405。载具LaunchCount=0，不依赖P04-D01。修复同失败组合后通过支持候选内部碰撞边缘为阻塞来源，不将其归因于原动画或原手感。

evidence/mantis-presentation-seam-protected-20261022.json：82既有方案/配置/输入hash匹配。只修复独立候选的地形碰撞表示，未更改玩家/载具数值，未写Mountain、未部署或提交。人工视觉/听感、多次回位与暂停/禁用等生命周期以及S4死亡回位尚未签收；P04-D01、P01/P04与S3状态不变，手柄暂缓。
