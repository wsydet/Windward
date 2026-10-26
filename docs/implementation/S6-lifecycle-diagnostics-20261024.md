# S6 遗留生命周期异常定位（2026-10-24）

用户授权释放现场，定位并修复旧空引用和蘑菇 Animator 错误，只增量验证。原始证据 [旧 Console](evidence/s6-ending-pre-agent-console-20261024.json) 保留：GameLauncher.OnBootUpdate:147 50 条、WindwardFlagEditor.Update:83 49 条、WindwardMushroomPresentation.Down/OnDisable 1 条。当前结尾正常退出 Play 后 MCP 确认 Edit/FrameworkScene，Console error/warning=0，故不能将旧错误直接归因于普通退出。

静态定位：GameLauncher 的 Fsm 仅 OnBootAwake 创建，OnBootUpdate 以 IsInitialized 门控后直接访问 Fsm.Current；旗面输入仅 Awake 创建，Update 无条件使用 _edit。Play 脚本重载可能保留可序列化状态却丢失这些非序列化对象，需受控复现确认。框架源与当前缓存均有该访问，禁止改框架/PackageCache。

本地修复：旗面输入改由 OnEnable 创建、OnDisable/OnDestroy 幂等释放；保留原编辑节奏与业务。蘑菇 Down 仅 Animator 活跃、有 controller 且已初始化时写入；重新启用在 Animator 就绪后清除旧 isOn，成功弹射仍优先保留原触发。未改方案、运动、重力、公式和计时。

已主动请求编译；本轮结果与受控复现待实际确认，不以静态推断称为修复通过。

## 实测结果与边界

编译已主动请求并确认完成，新 runtime MVID `21dba292-c5a9-45a9-a93d-c14ed82ae27b`，非编译/非更新，旗面 OnEnable 新入口可见。无编译错误，编译恢复时两条 MCP WebSocket 警告保留。编译第5次查询恢复，诊断 Play 第4次查询恢复，受控重载第3次查询恢复，未重复提交请求。

[本地增量结果](evidence/s6-lifecycle-local-delta-20261024.json)：
- 真实山顶蘑菇 Animator 先停用，再停用表现组件并恢复：无错误。
- 整棵蘑菇物体停用/恢复：Animator 已初始化、isOn=false、ActiveSoundCount=0。
- 旗面组件停用/恢复后 CanEdit=true、TryOpen=true，进入 ContentReady；打开中的组件停用会关闭会话，重新启用恢复 CanEdit。
- 此时 Console error/warning=0；未重跑原蘑菇弹射/听感路线和其他已签收用例。

一次 `EditorUtility.RequestScriptReload()` 受控重载明确复现框架问题：[重载前](evidence/s6-lifecycle-before-reload-20261024.json) IsInitialized=true/Fsm存在；[重载后](evidence/s6-lifecycle-reload-20261024.json) Play仍在、IsInitialized=true/Fsm=null，重复 GameLauncher.OnBootUpdate:147 空引用。旗面 _edit 已重新创建（只读反射观察，未写私有字段），按 WindwardFlagEditor 和 Animator 错误文本分别查询 Console 均为0。该结果证明重载足以触发旧框架堆栈；旧现场缺少当时的重载事件记录，因此不声称已还原旧操作的唯一原因。

失效重载会话已退出，最终 Edit / FrameworkScene，非编译/非更新，TimeScale=1，runInBackground恢复false。Console复现错误保留，不清空或称为零错误。[82项保护核验](evidence/s6-lifecycle-protected-20261024.json)全部一致。

本地两处生命周期修复已完成范围内验证；框架 GameLauncher 热重载问题仍未修复，交回框架维护。S6正常退出保存仍未完成，S7/S8未覆盖。

## 可交给框架维护的接续提示

请修复 Ember 0.21.5 / Unity 6000.5.4f1 下 GameLauncher 的 Play 脚本重载契约。Windward 已有最小复现：正常启动后 IsInitialized=true、Fsm非空；保持 Play 调用一次公开 EditorUtility.RequestScriptReload，恢复后 IsInitialized仍true但Fsm=null，OnBootUpdate第147行 Fsm.Current?.OnUpdate 每帧空引用。证据位于 Windward docs/implementation/evidence/s6-lifecycle-before-reload-20261024.json 和 s6-lifecycle-reload-20261024.json，旧现场完整堆栈保留于 s6-ending-pre-agent-console-20261024.json。

Fsm仅在OnBootAwake创建，脚本重载不重新执行该初始化；不能只加 Fsm?.Current 消除日志后将空业务会话视作恢复成功。请明确框架是否支持 Play 热重载：若支持，提供完整 Manager/Module/FSM 的重建与业务恢复契约；若不支持，应提供正式的重载退出/重新启动策略和明确状态，阻止初始化标志仍为true却继续Update。业务需要公开生命周期状态/通知来拒绝输入、取消异步任务和清理所属资源；禁止要求消费项目写私有字段、重新new框架状态机或修改PackageCache。

增量验收：正常启动→一次Play脚本重载→各Update/LateUpdate/FixedUpdate无空引用；状态与FSM/Manager可用性一致；输入/UI不重复注册，初始化回调不重复消费；未提交业务不写入保存；正常退出、再次进入Play可用。若选择不支持热重载，必须验证明确退出到可再次启动状态，而不是静默停摆。Windward将保留旧证据并在框架正式修复后消费验证，本对话未修改框架。

新版消费结果见 [Ember0.21.6](S6-framework-0216-consumption-20261024.md)：旧Fsm空引用复现路径已按新契约退出且未再出现，本页旧失败完整保留；进行中IO等范围未据此关闭。
