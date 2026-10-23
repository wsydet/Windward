# 声音素材与触发来源迁移记录

2026-10-19。普通跳隔离契约等待模板维护期间的独立静态工作。当前移动惯性、旗跳、墙跳及人工白盒未改动；未操作Unity Play或刷新。Mountain、框架仓库、PackageCache只读。消费版本沿用Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0，本轮没有升级。

## 已落盘

- 新增可重放脚本 [Resolve-WindwardAudioSources.py](../../Tools/Resolve-WindwardAudioSources.py)，输出 [声音来源目录](../../Migration/Mountain/audio-source-catalog.json) 和[逐项证据](evidence/audio-source-audit.md)。
- 三个正式关卡及其引用Prefab来源闭包内，整理16个可用音频、23处音频引用、12个AudioSource来源声明、2条音频组件参数覆盖，以及12条源动画声音事件。来源声明数量不等于场景实例数；共享Prefab不重复计数，禁用对象的声明仍可能包含在内。
- 补暂存6个原先遗漏的音频：DirtyGround落地Jump_Land_02，以及Run_01/02/03/04/08。仅复制音频字节到 `Migration/Mountain/Sources/`，meta作为 `.source-meta.txt` 证据保存，不复制到Unity导入目录、不沿用旧GUID。已有暂存若字节不同即报错，不覆盖。
- 内容目录构建器升级schema 8，关联声音目录，核验源与暂存SHA256。原主清单50项加6项补充，合计56个唯一暂存素材；16个音频全部可校验。原13项贴纸定义、11拾取点及其空间资料继续保持。

## 已确认用途及迁移注意

| 声音组 | 真实来源依据 | 保留规则／后续绑定 |
| --- | --- | --- |
| 三关BGM | Bgm.prefab默认序章曲；森林、山顶场景分别覆盖m_audioClip | 默认源音量0.3、循环；BgmControl启动淡入0.5秒、淡出0.5秒。后续由Ember声音生命周期实现，不迁移旧全局脚本 |
| 普通跳 | PlayerAudio.jumpClip + PlayerAnim内AudioJump调用 | 不是在本批12条声音AnimationEvent中触发；接新动作时防止代码与动画双播 |
| 落地 | PlayerAudio.landClip；temp-land/temp-down run的AudioLand事件 | 保留DirtyGround Jump_Land_02引用，实际新状态绑定及听感未验证 |
| 脚步 | PlayerAudio.moveClips数组及Random.Range；temp-move四个AudioMove事件 | 保留原5个候选，事件时间约0.1167/0.35/0.5833/0.8167秒；是否被旧控制器实际播放未在本轮验证 |
| 挥旗 | PlayerAudio.windClip + 地空挥旗AudioWind，约0.1667秒 | 源AudioSource音量0.5，PlayOneShot倍率0.7；两者分别记录，不把0.7误当唯一输出音量。已通过字节哈希定位新项目FlagWave.mp3，此次不改其已接线行为 |
| 死亡／重生 | PlayerAudio.deadClip/rebirthClip；death/rebirth的声音事件 | 原声音素材齐全，正式生命／复活链路绑定仍按阶段执行 |
| 方向蘑菇 | MashroomControl.mushClip + mash-On的AudioMush | 留给S3接线，不提前签收 |
| 18360_1464637141.1mp3.mp3 | BrokenStone两份Prefab的BrokenRock_0 AudioSource；drop.anim的AudioPlay→BrokenAnim.ads.Play | 用途为塌陷石块下落声音。源组件有0和0.5音量差异，不能全部改成同一音量；实例有效配置尚待接线时解析 |
| se_maoudamashii_system48.mp3 | shine_0.prefab的AudioSource，音量0.7、PlayOnAwake；temp-collection.effect引用该Prefab；StickerCollect拾取后Instantiate(effect) | 用途为贴纸拾取特效声音。后续新拾取事件／特效只触发一次，避免同时自动播放与业务播放 |

额外风场声GUID `fbc9534f630b414458503889e9c636b5` 在源Assets仍缺失；原Wind.prefab自动播放声明单独保留。按Q08在新项目静音，不发起缺失加载，不用挥旗声或其他声音替代，不连带关闭风场玩法。

## 验证范围

[静态检查结果](evidence/audio-source-audit.json)：124份来源证据文件在扫描结束重新核对SHA256；16份音频及原meta证据与暂存一致。GUID唯一性、AudioSource非空Clip解析、额外风场唯一已接受缺失、16个可用音频及6个补充项数量均有断言。内容目录重新构建通过，原有贴纸／机关／坐标证据校验仍通过。Python解析脚本执行成功。

目录保存来源相对路径、GUID、引用fileID、SHA256、源码/序列化定位、用途依据、暂存路径、导入配置证据及目标字节匹配。目标匹配目前只定位到 `Assets/GameResource/Resources/Audio/WindwardPlayer/FlagWave.mp3`；仅代表字节相同，本轮没有新增绑定或听感验收。

这批不是关卡实例配置解析：记录源组件与两条覆盖，不宣称已合成所有嵌套实例最终参数；动画事件只证明源Clip声明，不证明控制器状态可达。完整空间音频有效配置、实际声音触发/暂停/退出清理、听感与Windows构建仍待对应阶段。

没有执行Unity编译、运行测试或构建；没有导入声音到Assets，没有改玩家方案或运行代码，没有Git提交/推送。不增加A18/A19通过数量，不提前接入或签收S3/S4/S5/S7/S8，S2仍受普通跳节奏契约及既有剩余出口约束。

下一批独立工作可继续整理三关背景／装饰和Tile资源引用、源图子fileID映射；后续声音接线使用本目录，不能以静态材料齐全代替原解法和运行验收。
