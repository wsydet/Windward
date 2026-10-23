# S2 当前候选听感入口

后续确认：用户已回复“这一项通过，继续吧”，记录当前候选键盘听感通过。见[接受记录](evidence/s2-listening-accepted-20261020.json)。本次日志14次造风/14次声音，地面旗跳计数0，不虚增该项人工覆盖；沿用既有地面旗跳证据。S2键盘出口据此关闭，实机手柄仍待补。以下保留入口准备当时的事实。

2026-10-20。本轮从静态准备返回S2剩余人工出口，没有重复整套已通过白盒。当前本地框架仍0.20.4、模板0.9.0；P01/P04仍待交付。

通过既有`WindwardFlagAcceptance.LaunchWaveTrajectoryKeyboard()`进入正式Play→Main→160米`WindwardManualCourse`。采用已认可的`WindwardWaveTrajectoryCandidate`，没有重建工程、改默认方案或调整手感。

## 就绪证据

- [生命周期](evidence/s2-manual-lifecycle-20261020-164325-805.txt)：16:43:25启动，16:43:28进入正式场景事务，16:43:33观察器Ready。
- [人工输入记录](evidence/s2-keyboard-manual-20261020-164333.tsv)：被动读取Dynamic/Fixed阶段，另有同名motion/wind轨迹文件；本轮没有注入按键。
- [MCP快照](evidence/s2-hearing-entry-20261020.json)：最终Play=true、未暂停、唯一玩家、场景正确、frame=13735；原始初次frame=307也保留，帧数持续增长。
- 挥旗音源为`Assets/GameResource/Resources/Audio/WindwardPlayer/FlagWave.mp3`，配置音量0.5、声音时刻约0.1666667秒；AudioListener未暂停、音量1。Console错误/警告查询0条。

初始观察器的Keyboard.current指向遗留的合成Keyboard。通过公开`Keyboard.MakeCurrent()`选择唯一启用的原生键盘后，记录已变为`1:Keyboard (RawInput)`；全程保留当前Play，没有退出重进或删除既有设备。最终显式按类型统计为1个原生键盘、3个合成键盘。初次诊断的Keyboard.all.Count实际上继承了设备总表计数，不能解释为6个键盘，原始快照附有说明。

就绪时挥旗/声音计数均为0。设备选中和idle记录只证明观察器准备好，不能当作真实按键、播放或听感通过；操作系统输出、编辑器静音按钮及扬声器听感仍以人工体验为准。未改变音量来代替听感校准。

## 最小听感步骤

1. 切到Windward的Game视图并点击画面。站稳后按一次J；每次有效挥旗应听到一次挥旗声，留意是否明显滞后、爆音或拖尾。
2. 按A换到左朝向，站稳再按J；再按D换右朝向，重复一次。左右应保持一致的声音与动作关系。
3. 空格起跳后在空中按J；比较地面和空中挥旗的声音是否都正常。无需重测已认可的整套跑跳手感。
4. 一次挥旗时稍长按J，再松开并等动作/风消失。长按不应持续重复触发挥旗声；额外风场声音按Q08保持不播放。

反馈可以只说明“地面/空中都能听到、无重复或明显延迟、音量可接受”；若异常，指出是哪一步及表现。当前Play保留供人工测试，未将此入口准备记为S2签收。手柄仍暂缓，正式S3不因静态准备完成而越过门槛。
