# T07塌陷平台独立玩家候选（2026-10-21）

## 追加：表现暂停与组件失效修复（044916）

新增表现生命周期专项。[044754首轮](evidence/s3-mushroom-20261021-044754.txt)通过全局暂停三块Animator冻结，但失败于仅禁用平台组件后AudioSource继续播放。原因是子对象未随宿主组件触发OnDisable。修复WindwardCollapsePresentation：宿主组件失效时停止自身声音、清除isTouch/isLive；动画事件恰逢TimeScale=0时立即暂停新播放源。

[044916复测](evidence/s3-mushroom-20261021-044916.txt)3/3通过，含新增表现生命周期与真实站立/提前离开两项回归。验证三Animator暂停180ms不推进、声音实际开始播放后组件禁用停止、重启占位等待、多Collider失效及公开复位；两项玩家回归仍各一次有效音量事件、实体位置尺寸不变。首轮失败保留，清理完成。来源/认可方案审计通过，结束Console无错误警告。未修改玩家手感或模板运行代码。

占位层核对：当前TagManager尚无独立Player/Terrain/Machine层，本候选仍为诊断全层掩码。正式房间应通过项目层配置和正式玩家方案/资产工作流分离占位角色与静态地形，并验证传感器/碰撞兼容，不能只把全层Mask改成Default来声称解决。此项尚未实施，不擅改全局矩阵；原房间接线仍未完成。四个塌陷标签最新通过，不代表A07/S3或S4完整复活通过。

## 追加：原美术、动画及声音接入（044328）

迁入BrokenRock.png、原控制器和Broken/idle/drop/re四段动画、原18360_1464637141.1mp3.mp3，共7份资产，保留GUID；来源和目标字节审计通过，清单见 [原资产hash](evidence/collapse-art-sources.json)。原引用校验无缺失，drop的AudioPlay事件在0秒，见 [动画绑定](evidence/collapse-animation-bindings.txt)。

独立候选重建三块原石头，锚点x=-1/0/1，动画在各自视觉子对象上，实体仍由T07负责。WindwardCollapsePresentation将Counting映射isTouch，Ready/Counting映射isLive；原动画事件驱动AudioSource，保留pitch0.8，仅一块volume0.5，另两块volume0。禁用停止声音，TimeScale暂停冻结Animator并暂停声音。未添加镜头效果。

[044328回归](evidence/s3-mushroom-20261021-044328.txt)持续站立/提前跳离2项通过，无新增失败；两例均验证三块视觉存在、有效音量播放事件恰好一次、实体位置和3×1尺寸未被动画改变。动画使用原控制器，但尚未逐帧验收全部状态/暂停视觉，计数不代表人工听感通过。真实声音输出和原画观感仍待人工确认。

本轮未接原房间，未改玩家方案或平台模板。保护审计通过，编译和结束Console无错误/警告。原房间接线前仍需占位层收敛、实例差异及表现生命周期回归；S3未签收，P01/P04不绕过。

## 追加：占位、多碰撞体和生命周期（043705）

[043705报告](evidence/s3-mushroom-20261021-043705.txt)新增1个组合专项通过，无新失败。使用独立原尺寸候选与两个诊断非Trigger碰撞体，通过实际Overlap和FixedUpdate驱动模板，未反射调用Advance或修改运行字段。

验证：公开SetPaused暂停180ms后倒计时完全不变；恢复后正常塌陷，2秒到期但净空占位时维持WaitingForClearance/实体关闭；禁用第一个Collider后仍等待，销毁最后一个后恢复，不依赖Exit事件。重新占位后公开RequestReset仍不恢复实体；平台禁用关闭实体，重启继续等待净空；占位对象禁用后正常恢复。

此例是诊断碰撞体专项，不算真实多Collider玩家、载具、不可恢复配置或完整死亡/检查点链通过；也未覆盖暂停全游戏时间、探头丢失等全部变体。固定步0.01999999秒，没有独立FPS统计。候选/运行代码未改，仅增加Editor测试。正式退出和输入清理完成，编译/结束Console无错误警告，来源及认可方案保护审计通过。现在3个塌陷候选标签最新通过，原表现与原房间接线仍待完成，S3未签收。

S3独立候选已实际创建并完成两个真实玩家专项，不签收S3/A07，不绕过P01/P04。实际版本仍为Ember0.20.5 / platformer-2d0.10.0，当前认可玩家方案不变。

## 来源与接线

Mountain `Assets/Script/Machine/BrokenStone.cs` 在FixedUpdate累计计数，玩家站立触发，提前碰撞退出塌陷。首个来源 `forest/84070461/collapsing-platform-2576857570966069325` 原实体3×1、maxFrames40、reFrames120、可恢复。旧 `ProjectSettings/TimeManager.asset` Fixed Timestep为0.016666668，因此候选配置40/60秒塌陷、120/60秒恢复；没有误用当前0.02秒换算旧帧数。

新资产 `Assets/Game/Development/Windward/WindwardCollapseCandidate.prefab` 使用已交付 `Game.Entity.CollapsingPlatform2D`，未自写平台生命周期或修改模板。通过Editor SerializedObject正常编写新资产Inspector配置，运行测试只使用公开Phase/RemainingSeconds等接口，不反射调用私有Advance、不修改模板私有运行状态。候选实体3×1，独立顶部站立探头2.9×0.16/offset(0,0.55)，净空探头3.04×1.04；诊断占位Mask为全层，正式放置前必须收敛为真实占位层并避免地形误占位。

当前只有逻辑候选，没有接原美术/动画，没有加入原房间，没有改变其他已放置机关。模板净空恢复比旧代码直接恢复更安全，这是T07已交付语义；尚未以本轮测试证明所有占位组合。

## 真实验证

[042550报告](evidence/s3-mushroom-20261021-042550.txt)2/2通过，无新增失败。测试从正式关卡进入当前认可方案，公开Motor冻结/应用/恢复接口用于将玩家放到独立候选上方，随后使用真实玩家碰撞与键盘；无直接驱动平台状态机。

- `collapse-real-countdown`：玩家站立开始计时，实体实际关闭，实测0.6799998秒塌陷，玩家下落离开后2.0399993秒恢复。
- `collapse-real-early-leave`：计时中真实键盘跳离，约0.04秒后塌陷，2.0399993秒后恢复。

当前固定步0.01999999秒，记录是物理时间，不能解释为旧版逐帧完全一致。本轮未记录独立实际FPS，不声称稳定120FPS。输入为合成键盘，正式回Main和设备清理完成。编译及结束Console无错误/警告，保护和旧源审计通过；Mountain只读。

## 后续门槛

需补占位等待净空、多碰撞体、暂停/恢复、显式复位、不可恢复配置及生命周期；收敛占位层、迁移各实例参数/尺寸、美术动画，再接入Crossroad等原房间并验证连续路线。S4完整死亡/检查点复位仍另验。P01/P04载具组合不以本候选代替，手柄暂缓，S3未签收。
