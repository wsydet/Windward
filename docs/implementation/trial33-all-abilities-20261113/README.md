# Trial33-20261113-02 全能力试玩回执

执行：2026-11-13；最终桌面文件校验：2026-11-14。用户要求先解锁玩家全部能力、二段跳除外，并制作与桌面01包相同形式的测试包。

交付：`C:/Users/wuyu/Desktop/Trial33-20261113-02`。Windows64 Development Build，33房选择器、正式主菜单、无边框全屏、包内独立Saves目录。01包保留，未复制旧存档。

## 实际修改

- 共享Scheme启用墙跳、墙滑、下穿、挂边、翻越、踩头跳、地面/空中冲刺；二段跳槽保持禁用，默认开放状态改为关闭。其他手感参数未改。
- `WindwardPlaytestAbilities.Enabled`当前开启；入口冻结统一九项资格（上述八项加挥旗），切房与恢复沿用冻结资格，训练牌事件不再阻挡本轮试玩。房间Profile、原解锁事件、布局和连接保持原数据。
- 当前为用户指定的临时试玩规则，不能将本次结果作为渐进解锁验收。恢复原规则需关闭此开关，并审阅Scheme启用项和不同能力路线签名的存档兼容；不直接混用01包存档。

## 验证与边界

主动通过Unity MCP请求编译，确认新API和程序集MVID `13fad011-4936-4557-b942-63a78aafa6a6`已加载，非编译/更新状态，Console错误/警告0。

[33入口定向检查](config-verification.json)：Scheme校验、精确九项资格、二段跳禁止、各房间端口无需原训练事件，以及能力进度序列化恢复通过。该检查不等于实际逐房通关。

[第二关短运行](prologue-b-runtime.json)：通过正式隔离试玩生命周期进入PrologueB；运行实例的实际资格与预期九项一致，二段跳为`ProjectDisabled, Closed`，其余受管能力为Available，LastError为空，Console无错误/警告。本轮没有操控完整路线或逐项实发动全部动作。

退出Play时框架编辑现场恢复第一次遇到`This cannot be used during play mode`时序异常；待真实退出且清理完成后，再调用原恢复方法，已恢复FrameworkScene单场景、编辑模式、无Active Trial、无清理中状态，Console错误/警告0。未修改框架缓存。

[构建回执](build-result.json)：`build-76175af6db`成功，148.37秒，219.64MiB，0错误/0警告。[40场景清单](build-scenes.json)包含构建专用引导、三个章节宿主与33份房间内容。[源文件指纹](source-hashes.json)及[包文件指纹](package-manifest.json)保留。桌面复制后406个文件全部SHA256一致，总230541713字节。

未运行完整连续流程、全图通关、手柄、异常时序或长时间测试；最终Windows包玩法由用户测试。FlyingMantis/TravelWithMantis原暂缓范围未重开。

备份：`.utmp/all-abilities-20261113-02/before/`，保留本轮修改前的三份接线源码和Scheme资产。没有提交、推送、升级框架或发布。
