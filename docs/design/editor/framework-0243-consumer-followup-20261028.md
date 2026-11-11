# 0.24.3 消费复验剩余问题

后续更新：见[本地收尾记录](../../archive/stages/stage2-0243-followup-20261028.md)。已从迁移后干净基线验证四字体显示及34源文件保护通过；旧迁移写入负例仍留作框架安全迁移反馈。退出超时已定位到Windward本地wantsToQuit回调同步重入，最小修正后隐藏不截图/可见带图/游戏中直接保存退出均为0；该超时不再要求框架调查异步清理等待。**仍须框架/引擎侧独立销项的是历史UIA原生AV**，本轮没有修改引擎或通过其他退出对照宣称其已修复。下文为定位前的准确失败记录。

2026-10-28，Windward，Unity6000.5.4f1，Ember0.24.3/b04da0de17617a1a38685b0d2aebb557b05405b7，platformer-2d0.13.0部署身份保持。完整事实及E/W结论见[验收记录](../../implementation/stage2-0243-acceptance-20261028.md)。不请求重做关卡编辑器；B03在实际候选上的范围已通过。

## 字体：迁移前源缓存与迁移期间的安全处理

最小操作序列为：

1. 旧项目字体库/固定TMP仍直接引用包内动态字体；四源Font/Atlas/材质起始dirty=false，34文件建立SHA256。
2. 原候选正式Play并显示UI、Stop；钉钉Font dirty=false而Atlas dirty=true。
3. EnsureProjectFonts迁移库，MakePrefabsWritable迁移指定UI目录；现有API会先LoadPrefabContents，再为TMP换成项目字体。迁移后另改项目DefaultLight的包源fallback。生成字体的Atlas/材质归项目。
4. 真实脚本域重载后NovelSerif Atlas dirty=true；后续构建产生该字体immutable package警告及源SHA变化。最终相对最初，钉钉和NovelSerif两源变化，其他32文件不变。第二构建已0警告，但不能替代初始保护闭环。

对应[dirty基线](../../implementation/evidence/stage2-0243-20261028/font-dirty-before.json)、[迁移前Play](../../implementation/evidence/stage2-0243-20261028/font-after-premigration-play.json)、[迁移后域重载](../../implementation/evidence/stage2-0243-20261028/font-after-reload-1.json)、[构建警告](../../implementation/evidence/stage2-0243-20261028/console-build.json)、[字节比较](../../implementation/evidence/stage2-0243-20261028/font-bytes-before-comparison.json)。本轮未手改或恢复包源，没有完整初始文件备份，仅有初始哈希；后置文件副本保存于证据。

请明确消费端已有源引用/脏Atlas时的正式安全迁移及恢复流程，特别是加载旧Prefab时TMP是否会在替换引用前准备源字体。该时序目前只是源码和消费证据提示，未取得本项目写盘栈，不能断言唯一根因。不要要求消费端复制字体渲染器、屏蔽警告或手工补缓存。当前授权保持包/模板，未经另行授权不重装或覆盖源资产。

## 退出：隐藏不截图的60秒超时

使用最终`Builds/Windows64/Stage2-0243-20261028-r2/Windward.exe`，D3D11、960×540、独立根与既有正式引导。命令行及输入命令分别保存在每次`process-start.json`和`.command.json`。

可见带截图/不截图各一次均实际移动、跳跃、秘密墙触发、原位恢复、卸载再加载、返回Menu，最终退出0。隐藏带原生截图的一次也退出0，但图像黑帧不计图像证据。隐藏不截图两次（第二次为串行复验）均driverCompleted=true、Menu，Application.Quit经产品/框架正式退出请求后60秒仍未退出，exitCode=null；日志尚无正常退出0对照的完整最终关闭尾段。

[两次隐藏与可见对照汇总](../../implementation/evidence/stage2-0243-20261028/player-comparison.json)。原始日志、进程结果均在对应子目录。没有强杀制造0，没有捕获到本轮0xC0000005，也未将超时归因B03或字体；宿主观察结束后的状态不构成正常退出结果。请分别核对隐藏窗口下的正式异步清理/渲染等待，以及交付已知的UIA原生无障碍AV。本轮未查询Player UIA，也未做新的原生dump/引擎环境变更。历史AV仍开放。

## 空Editor程序集诊断

第一次Player构建后再次编译出现6条“Assembly ... will not be compiled, because it has no scripts associated with it”，涉及包Input/UI/Camera/Scene/Resource/Audio的Editor asmdef。实际检查Input/Editor只有asmdef/meta。业务新程序集加载成功且scriptCompilationFailed=false，随后第二构建0错误0警告；[原始诊断](../../implementation/evidence/stage2-0243-20261028/console-after-driver-fix.json)保留。请在框架交付源核对空程序集声明，不在消费PackageCache删除文件。

以上问题独立处理。阶段2尚不整体签收，第三阶段不启动；不增加升级、部署或发布授权。
