AC3 032 实施第一轮。已核对 guard 由 build 报告放行，三份已有源码写前备份见 evidence/before/entry-*。修改 Assets/Game/Module/WindwardFlow 下 WindpathPilot、WindwardFlowModule、WindwardLevel，新增 WindpathBranchDoor。配置及安装顺序见 entry.md 和 entry.csx。
保留试点沙盒与路线签名校验，旧签名不迁移。续档合法解锁集合依次为空、旗、旗＋双墙。P3/F1 直达仅预置 P2 事件。门使用正式 Cross 和正式拾取的 Collected，保留同一玩家和会话。支房失足局部复位，正式死亡仍执行原检查点规则。以 C1 操作为基础，返廊从右向左。静态核对 807358 下墙技绑定、图顺序与端口，修改既有跟踪源码 git diff --check 无错误。
Unity 由 build 独占，等待统一普通刷新、主动编译、重载、Console、资产安装和实测。未宣称实际通过。
追加修正：安装脚本从场景根提取独立 WindpathForest 序列化引用，保证重试能复位机关。
