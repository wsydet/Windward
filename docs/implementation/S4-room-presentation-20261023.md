# S4 原房间相机、背景与音乐（2026-10-23）

> 当前结果：接线完成，限定表现42项通过；发现16:9退化边界纵向不跟随，保留FAILED报告并修复，聚焦补测15项通过。34项来源接线核对一致、Missing Script为0。下文“进行中／待补”为执行历史；最终结果见文末。

## 来源与接线决定

本轮范围为已装配三关的表现补齐，不重新生成关卡、不修改认可方案/PlayerFeel/重力/风公式。现行Ember0.21.3、Cinemachine3.1.7、Unity6000.5.4f1；未升级或部署。来源Mountain和框架/PackageCache只读。

`Tools/Build-WindwardS4PresentationPlan.py`验证既有相机/Confiner来源hash，输出 `Migration/Mountain/s4-presentation-plan.json`。34个CameraCheck中32启用、2禁用；30个固定取景、2个跟随取景。入口使用原Box范围；退出不自动回退，后一次进入覆盖前一次；恢复则从实际玩家碰撞体与原触发盒重新定位，清除阻尼/混合历史。CameraCheck/Confiner不参与安全区分类。

两个跟随相机沿用源FramingTransposer数据，按当前CM3包内升级映射转换为PositionComposer：ScreenPosition=原ScreenXY-0.5、DeadZone原宽高、HardLimits原SoftZone、Offset=原Bias×2。原多边形世界路径交给Confiner2D，阻尼0，不能把其AABB误当相机中心范围。普通混合沿用EaseInOut0.5秒；死亡冲量监听保持Channel1/Gain1。

三关各有一张主相机子背景bg1.5：原localPosition=(0,0,10)、scale=(1,1,1)、sortingOrder=-10、Simple、源尺寸40×22.5。按源纹理/metadata接线，通过晚更新跟随最终输出相机；不擅自加视差或扩图。三首BGM分别沿用原关卡实际覆盖引用，循环、源音量0.3、0.5秒淡入。项目场景拥有AudioSource，通过公开BgmMixerGroup接入混音，避免调用实际未实现fadeDuration的PlayBGM签名并误称淡入。当前无Mixer时按源音量输出；完整用户设置归后续UI业务。

17个先前未解析单元全部位于同一山顶Tilemap，共用Level-Top.unity内嵌Sprite1124555655及Tile106383120。Sprite原始m_RD.texture.fileID=0、4×4、PPU4；不是漏复制的外部纹理。迁移原生Sprite序列化对象，保留null纹理、网格、pivot和单元颜色，不猜测替代图片。该结论与真正有图纹理的完整视觉还原不同，需人工比对原表现。

正式消费者为WindwardRoomPresentation/CameraTrigger；原PlayerCameraParticipant保持不改，新增参与者在它之后、PlayerSceneParticipant之前订阅提交。注册/切换/注销均使用公开接口。BGM首次提交启动，恢复不重启；退出停止音乐、注销房间相机、恢复主相机背景色与混合参数。失败时不重放Wire，先核对部分资产。

## 验证状态

运行代码第一次编译通过，Console0错误/0警告，重连第3次恢复。新增LaunchRoomPresentation编译验证进行中；正式Wire及运行专项尚未执行，不能称通过。计划仅验证新房间切换/两Confiner的16:9和4:3边界/恢复绑定/背景跟随/音乐淡入与释放/17单元引用，并保存三关截图。未重跑40项入口专项或S3。

## 首轮限定运行证据

一次Wire成功，报告 `evidence/s4-presentation-wiring-20261023.json`：4/18/10个有效相机、34个来源入口（2禁用），三张原背景和三首原曲，17单元原生Sprite引用。后续不得重放Wire。

`s4-room-presentation-20261023-141655-775b3a.json`为PASSED，42/42，errors=[]；已验证固定房间切换、背景跟随、BGM播放/达到源音量/恢复不重启、释放音乐与注册相机、主相机参数恢复、两个Confiner在16:9/4:3的边缘不越界及17单元引用。三张同名前缀PNG截图已查看，分别显示原序章/森林/山顶背景；截图中的现有模板UI不代表正式产品UI完成。

报告的16:9两个上下采样都落到边界中心，首轮仅判断不越界，不能证明纵向跟随正常。新增LaunchConfinerTravel仅补测两Confiner的上下可移动范围，不重跑42项；独立目标采样排除玩家物理位置同步干扰。结果另记。保留原报告，不把范围有限的PASSED解释成所有相机行为通过。

### Confiner 纵向范围失败与修复

`s4-room-presentation-20261023-142526-21b9d9.json` FAILED，前置3项通过，errors=[]。16:9下第一处上下相机中心均(223,147.75,-10)，纵向0，预期37.50015。独立采样目标排除了玩家位置同步；原边界宽40恰等于视口宽40，CM3内缩多边形退化，未启用OversizeWindow时落到中心。

仅两个正式森林Confiner通过公开OversizeWindow配置启用骨架求解（Enabled=true、MaxWindowSize=12、Padding=0），保持原世界路径、Ortho11.25、阻尼0。同步更新作者工具，但未重放Wire。仅复测ConfinerTravel，结果待补。

### 最终限定结果与接续

[143224-1f9f0e](evidence/s4-room-presentation-20261023-143224-1f9f0e.json) **PASSED，15/15，errors=[]**。两个Confiner在16:9和4:3下均实现原矩形容许的纵向范围：第一处Y129.00→166.50（37.50015），第二处Y21.00→32.50（11.49756），同时屏幕四边不越界。首次 [失败](evidence/s4-room-presentation-20261023-142526-21b9d9.json) 保留，不覆盖。该15项只补测受影响Confiner，没有重复42项表现或此前40项入口业务。

[首轮42项](evidence/s4-room-presentation-20261023-141655-775b3a.json)、[34来源接线核对](evidence/s4-presentation-structure-20261023.json)、[装配结果](evidence/s4-presentation-wiring-20261023.json)、[82项保护](evidence/s4-presentation-protected-20261023.json)均保留。34项核对包括实际触发中心、启用状态和原Ortho，三关Missing Script为0；禁用入口未被算作运行切换通过。

截图已实际查看：[序章](evidence/s4-room-presentation-20261023-141655-775b3a-prologue.png)、[森林](evidence/s4-room-presentation-20261023-141655-775b3a-forest.png)、[山顶](evidence/s4-room-presentation-20261023-141655-775b3a-summit.png)。三种背景与原固定入口取景正确呈现；不是逐房间人工美术比对，也不是全部路线验收。17单元的源空纹理不是新增绘图；保留对象后引用通过，不宣称找回不存在的纹理。

最终现场FrameworkScene编辑模式、未编译、未Play，Console0错误/0警告。最后编译第2次重连恢复，最后Play第1次恢复，全程按框架规则，无重放Wire/启动。运行代码、专项入口、Confiner作者配置均已通过Unity编译；仅项目代码/正式场景/所需素材与文档改变，未改框架/PackageCache/认可方案、未提交/推送/发布。

下一步是用户人工确认死亡/复生、房间过渡、三首音乐的实际观感听感，以及按主实施文档逐项审计S4剩余门槛；不代替用户签收。自动BGM证据证明实际音源播放、达到0.3源音量、循环与释放，不等于听觉评价；淡入中间曲线没有逐采样音频验收。S5/S6产品UI、S7全分支及S8构建仍留在各阶段。
