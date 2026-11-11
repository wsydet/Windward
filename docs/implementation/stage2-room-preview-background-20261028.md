# 小关静态预览合成共享背景（2026-10-28）

接续[节点界面记录](stage2-room-graph-ui-20261028.md)。用户授权继续将正式共享背景接入小关预览；本轮仅Editor静态合成及序章四张截图，无新Play、构建或长路线测试。

## 实现与来源

WindwardRoomThumbnail根据当前编排的WindwardLevel/RoomTrial引用解析唯一宿主。重复的24份到达配置最终去重为同一PrologueChapterHost，不按名称或关卡顺序猜背景。UI传入当前编排；没有正式宿主或存在多个宿主时明确报错，不任意选一个，也不静默退回纯色图。

在独立PreviewScene读取宿主WindwardRoomPresentation的Background与clearColor，再将背景SpriteRenderer的配置复制到独立内容预览Scene。复制贴图、材质、颜色、排序、翻转、绘制模式及宿主世界缩放，并沿用正式LateUpdate的“相机前方10单位、同相机旋转”定位规则。没有调用正式Prepare/Begin、播放器会话或音乐播放，也没有把背景写入各小关内容场景。

当前宿主背景为OriginalBackground，引用Assets/GameResource/Levels/Mountain/Art/bg1.5.png，Sprite尺寸40×22.5，使用URP Sprite-Unlit-Default，sortingOrder=-10、缩放(1,1,1)。这是**现有正式宿主配置**的静态复用，不据此宣布原游戏美术完整还原已验收。[宿主读取](evidence/room-preview-background-20261028/host-inspection.json)。取景仍以小关固定连接边界为准，静态预览不等于完整运行镜头/动画/特效取证；本轮没有新增多层或视差系统。

相机与中性预览Light2D、复制的背景渲染组件只存在于本次内容预览Scene；源宿主预览Scene也在finally关闭。读取宿主Scene时包含其序列化对象，但不启动其Gameplay生命周期；只把背景渲染组件合成到截图Scene，不克隆运行所有者。

保留上轮的720×396、NPOT None导入设置和固定100%画布；每张截图使用新路径，旧无背景PNG/meta不覆盖。四份小关描述仅更新截图引用，其余数据不变。按钮改为“捕获小关与共享背景”。源内容或宿主场景若有未保存修改，拒绝生成并提示先保存，不自行保存或丢弃用户现场。

## 实际验证

- 主动MCP编译完成，Editor MVID 57d3a6b6-1fb4-457a-b686-f9d486ad4e12，scriptCompilationFailed=false，非编译/非更新，随后读Console无错误/警告。[编译](evidence/room-preview-background-20261028/compiled.json)。
- 先生成A确认背景与前景真实合成，再生成B/C/D；四张实际图片均已查看，云层、山脉、树林在地形背后，贴图均为720×396，NPOT None。[批次与释放](evidence/room-preview-background-20261028/generated.json)。A先作为样本生成，所以批次行A的previous是该批次开始前已生成的新图；真实起始引用保留在字节备份和[引用对照](evidence/room-preview-background-20261028/room-reference-changes.json)。
- 成功批次前后Unity previewSceneCount都是1，保留的为既有SceneView灯光预览；自建Windward Thumbnail对象为0。已加载PlayerController资源数前后均2（含非运行资源），没有新Gameplay会话，未进入Play；不将资源计数称为运行玩家数。
- 用本次自行打开的内容场景做未保存标记后，捕获被拒；关闭此测试场景而不保存，原B02Candidate保持干净。临时无正式宿主编排也被拒，截图引用不变，预览Scene数量保持。[保护分支](evidence/room-preview-background-20261028/guards.json)。
- 序章A—D原roomId、连接、端口、出生/检查点、所需能力及验收记录均未修改。每份描述剔除截图引用行后与本轮起始文本完全相同。

## E/W范围

E05-R/W20的制作预览进一步完善，不能记为新的实际通行、死亡恢复或背景视觉完整还原验收。C连续内部路线未通过、森林/山顶独立覆盖未完成、D14评级与X/A→X→B未完成的状态保持。W19—W21及阶段2整体不签收，阶段3未启动。没有新能力/机关/管理系统、包或模板变更，也没有提交、推送或发布。

保护基线13338文件，备份`.utmp/room-preview-background-20261028/`；最终字节核对与现场随收尾记录，旧截图及此前证据保留。


最终保护：13338个起始文件中13330个保持，8个预期变更为2份Editor代码、4份小关截图引用及2份文档；无非预期差异。原三关/独立内容/宿主Scene、图连接、旧PNG/meta、34份包字体源与真实存储基线保持。[保护回执](evidence/room-preview-background-20261028/protection.json)。

最后已显式保存四份截图引用，描述与图均不脏，B02Candidate单场景干净，非Play/Trial/Gameplay，会话及音乐未启动；自建预览对象0、previewSceneCount仍为起始的1，画布100%。[保存后现场](evidence/room-preview-background-20261028/final-editor-saved.json)、[编排窗口](evidence/room-preview-background-20261028/final-window.png)、[A预览原图副本](evidence/room-preview-background-20261028/PrologueA-with-background.png)。
