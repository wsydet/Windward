> **历史用途与当前入口校正 · 2026-11-11**
> 结论取文末“恢复后的实际验证与收束”：只读视图17项通过。中段未编译/断连/请用户手动编译是此前现场，不能重新启动旧专项或重复Create；今后编译按AGENTS当前规范主动完成。
> 当前操作见[规范与操作入口](../../implementation/current-workflows.md)，阶段结论/待办见[历史对账](../../implementation/stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# S5 供结尾复用的只读旗面视图

## 最新结果（2026-10-24）

**正式只读视图已完成主动编译与增量验证，17 项一次运行通过。** 该 S5 交付缺口已关闭，完整结尾与完成历史仍归 S6。此前断连与待验证记录保留为历史，不代表当前状态。

## 范围与最初状态

接续 [S5 人工签收及剩余门槛](S5-manual-signoff-and-remaining-gates-20261024.md)。只补独立快照视图，不改已签收旗面编辑、玩家手感、拾取、保存或历史结尾业务。

实际 Unity 6000.5.4f1、Ember 0.21.5、platformer-2d 0.11.2，封存 hash `986ceff5bf74695b8c82a33347a48d7d`。开始时 MCP 确认 Windward 为 Edit、非编译/非更新，旧已验证 MVID 为 `9a3a7a7c-514a-4b03-9297-127c486d148a`；这个旧 MVID 不能证明本批新代码已编译。

**正式 Prefab/Binding 已生成，用户逻辑和专项已写入；本批主动编译与运行尚待 Windward MCP 恢复。不得标记该门槛通过。**

## 实施与所有权

- 新资源 `Assets/GameResource/Resources/UI/Module/WindwardStickers/Prefabs/EUIWindwardFlagSnapshotItem.prefab`，角色为 Item、Business 模式。通过 EUICreationService.TryBuildPlan/Create、PrefabUtility、EUIBindingEditorUtility 和 TryRegenerateCode 完成。见[实际生成报告](../../implementation/evidence/s5-snapshot-eui-generation-20261024.json)。调用返回时连接重置，按落盘报告和生成文件确认完成，没有重复创建。
- 读取生成的 FlagSurface/PlacedRoot 绑定后填写用户 partial，未手写或修改 Binding。Item 不创建 Canvas、EventSystem 或 Page 注册；宿主提供 Canvas/Rect，并拥有 EUIItem 与 GameObject。
- `WindwardFlagViewSnapshot` 独立复制实例 ID、类型、坐标和层序并按层排序，拒绝重复身份/层、非有限或越界坐标；不持有当前 Run、服务或原数组引用。显示再核对既有 FlagLayout 定义和完整贴纸禁放边界。
- `EUIWindwardFlagSnapshotItem` 复用原背景/旗面和现有贴纸 Item，以归一化锚点和原 bigSize 显示。内容按原 1919:1080 比例适配宿主大小，不拉伸旗面比例。没有交互控件、输入或玩家锁/保存访问。
- Hide/Show 保留同一借用显示；ResetForPool/Dispose 释放本次子 Item，下一次 Show 可接新快照；销毁 GameObject 仍归宿主。调用顺序为 EUIItemFactory.TryCreate → item.Show(snapshot) → Hide/Show 或 ResetForPool → Dispose → Destroy(host-owned GameObject)。显示中可调用逻辑 Present(snapshot) 替换内容。

## 唯一增量验证入口

`Game.WindwardStickers.Editor.WindwardFlagSnapshotAcceptance.Launch()`。只有确认本批编译完成、Console 无错误后才执行一次；如调用超时先查 SessionState/报告和 Play 状态，禁止盲目再启动。

专项用临时 Canvas 独立承载正式 Item，不进入玩法或保存链。覆盖空/非空快照、源数据不变与复制隔离、层序/Sprite/尺寸/归一化位置、两个宿主尺寸、隐藏/显示不重复、回池重开、空替换、重复释放和子 Item 清理，并生成截图供读取。不是 S6 结尾接线或完整分辨率验收。

## 证据与保护

[82 项保护核验](../../implementation/evidence/s5-snapshot-protected-20261024.json)全一致。旧页面、贴纸 Item、定义/图集/场景均复用，不修改旧资产。旧失败报告及人工签收保留。未升级、部署、提交、推送或修改框架/PackageCache。

生成后 MCP 连接被重置，旧 HTTP session 返回 404；保留旧 session 并重新初始化后，服务当前仅列框架实例，Windward 未登记。按正式 30 秒间隔、最多 10 次对同一 Windward 目标重连；期间没有向其它实例发送制作/编译/测试操作。最终重连和验证结果在接续记录补充。

## 本轮停止点

10 次重连已用尽，目标 Windward 未恢复，最终仅列出 ember-unity-framework 实例。见[重连记录](../../implementation/evidence/s5-snapshot-reconnect-20261024.json)。本批无法向目标提交显式编译请求，编译未验证，专项从未启动。不能宣称 S5 只读视图门槛通过。

请确认 Windward 编辑器 MCP 状态。本次未完成 Unity 编译验证。请在 Unity 中手动触发编译；如果仍有报错，请提供首条编译错误及完整堆栈。恢复后先核对真实会话和部分资产，主动请求 compile=request、确认新程序集及 Console，再执行一次 WindwardFlagSnapshotAcceptance.Launch。不要重复 Create 或重建已有资源。

## 本轮用户确认重连后的核对

本轮已挂载原生 unityMCP 工具。用户确认重连后重新开始一次正式有界恢复流程：首次查询及间隔至少 30 秒的 10 次查询全部只列出 `ember-unity-framework@b23e9b768e85ed30`，未出现 `Windward@14c64878d656e2e5`。没有操作框架实例；已停止 MCP 依赖工作。

[本轮连接与文件核对](../../implementation/evidence/s5-snapshot-resume-connection-20261024.json)记录五个现存文件及哈希。资源未重复创建，代码未更改，未提交编译请求，未执行 Launch，故没有新专项报告或可确认的运行失败。下一步仍须让 Windward 登记到本对话 MCP 服务后，确认实际状态，再主动编译并验证，最后只启动一次专项。

## 恢复后的实际验证与收束

重新确认 Windward 后，只读检查现有 Prefab、Placed 节点和已加载入口，没有重复创建。主动执行 refresh_unity(force/all, compile=request)，第 5 次有界恢复查询确认非编译/非更新及已加载 API；域重载完成戳由 1792814400381 变为 1792814726919。运行程序集 MVID `b4144f34-b99e-4b63-a374-c2c931e30f77` 对相同源码保持不变，Editor MVID `0186ea23-6390-4934-baa1-6f9105dfad5e`；本次证据是显式请求后的域重载完成、加载 API 和 Console，并未伪称 MVID 变化。编译后 Console 错误/警告为 0，见[编译记录](../../implementation/evidence/s5-snapshot-compilation-20261024.json)。

Launch 只调用一次。[报告](../../implementation/evidence/s5-snapshot-20261024-120654-80d106.json) **PASSED，17 条，errors=[]**。覆盖空快照、不改源数据、复制隔离、显式层序与 Sprite、原尺寸、归一化位置、960×540 和 640×640 宿主适配、隐藏/显示不重复、无交互与停表、回池清理/重开、空替换及幂等释放。没有重跑拾取、旗面编辑、保存、玩家或 S3/S4 通过用例，没有为通过而改实现。

Play 域重载第 4 次查询恢复，已进入原专项但停在 frame=2，实际 runInBackground=false、未暂停、timeScale=1，Console 0；编辑器失焦导致无法推进。只临时设运行时 runInBackground=true，原专项随后完成，没有第二次 Launch。完成后恢复 false，不改 ProjectSettings。

[截图](../../implementation/evidence/s5-snapshot-20261024-120654-80d106.png)已实际读取：原旗面、两张叠放贴纸可见，无编辑光标/背包。截图中外围是现有 FrameworkScene 背景/诊断界面，不作为正式结尾 UI 验收。仅两个宿主尺寸的检查，不替代 S8 全分辨率覆盖。

[最终现场](../../implementation/evidence/s5-snapshot-final-state-20261024.json)：Edit / FrameworkScene、非编译/非更新、临时 Canvas=0、Console 错误 0；退出时有一条 EUIMainPanel 正在 Showing、Close 已挂起的警告，明确保留，不称最终零警告。[82 项保护](../../implementation/evidence/s5-snapshot-final-protected-20261024.json)全一致。

至此 S5 已授权键盘范围与只读视图交付可收束；手柄暂缓，S6 完整结尾/历史保存、S7 路线及 S8 构建仍待后续。只读 API 不读取 live Progress：调用者从当前或历史记录取得 placements，构造 WindwardFlagViewSnapshot，再交给 EUIItem.Show；不需要玩家/编辑会话。宿主应 Dispose Item 后销毁其 GameObject。
