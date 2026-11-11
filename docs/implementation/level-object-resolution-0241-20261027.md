# Ember 0.24.1 存量对象适配接续

0.24.2消费复验（2026-10-28）：已核对用户安装的Ember0.24.2及B02恢复类加载，保持platformer-2d0.13.0部署身份。原Variant与混合Tile夹具连续两次真实域重载、制作保存重开及Editor正式试玩／返回编辑通过。Windows构建成功，但Player首次加载规则Sprite为null、普通Tile正常，两次返回Menu后退出码均0xC0000005，形成B03及独立退出异常。**B02的Editor修复通过，完整消费回归未通过，阶段2仍不签收，当前不能进入第三阶段。** 最新E00—E05、证据及边界见[0.24.2复验记录](b02-0242-20261028.md)。以下各旧版本结果保留历史范围，不据旧文再次升级／部署。


剩余验收接续（2026-10-27）：已执行19个原生Box手柄及15项机关/流程对象实际触发、真实编译错误/隔离IO失败注入、整个Unity进程重开、森林副本283次持续编辑操作与键盘试玩。B01保持关闭；新发现B02规则瓦片在脚本域重载后丢失显示缓存，手动Refresh可恢复、完整进程重开对照正常。**阶段2仍待B02关闭，当前不能进入第三阶段。** 最新E00—E05状态、失败和证据见[剩余验收记录](e05-closeout-20261027.md)。此前“未执行这四类补验”的说明仅保留历史范围。


2026-10-27。接续 E00—E05，不进入第三阶段。当前结论：**Windward 非 Prefab 对象解析器已接线，原 B01 阻断的定向消费回归通过。** 已实测工作台按钮、身份及关联事务、Scene 范围、保存重开、正式检查点进入、真实接触死亡恢复与键盘操作。第二阶段其他未覆盖项仍按前轮 W 矩阵保留，不能据本次定向通过宣称全量验收。

## 安装与模板核对

- manifest / lock 为 `v0.24.1`，UPM commit `c83ecb13a4e16f1f070c2937a3bdb1cc157d6a05`。
- 实际包 `Library/PackageCache/com.ember@37114f04f924`，package.json 为 0.24.1，指纹 `37114f04f9247d679574a2d1283257398c966f55`。
- 活动部署仍为 platformer-2d 0.13.0，部署记录 frameworkVersion 0.24.0、时间 `2026-10-27T09:41:12.2224396Z`、hash `ff217ca17005f39519049c46a83c138b`。这是既有部署身份，不能手改成新包版本。
- 已读本版 `Documentation~/manual/level-object-resolution.md`、CHANGELOG、实际实现、测试源码及框架仓库 `docs/dev/release-0.24.1.md`。交付说明明确本补丁模板、依赖和技能内容不变；已有 0.13.0 项目无需为该修复重新部署模板。
- 前轮只做静态核对；本轮新增项目 Editor 接线并调整原注册入口，没有升级包、部署模板或修改 PackageCache、模板快照。候选仅用于临时验证，完成后精确恢复。前轮静态证据 [static-audit.json](evidence/level-object-resolution-0241/static-audit.json) 保留原时点语义，不能将其中旧的“未注册/未编译”当成本轮最终结果。

## 已确认的修复契约

`Ember.LevelAuthoring.Editor` 的 `EmberLevelAdapters` 新增公开 `RegisterObjectResolver(string, Func<GameObject, IEmberLevelObjectAdapter>)`、`UnregisterObjectResolver(string)`、`ResolveObject(GameObject)`。

项目解析器只读，返回已登记的同一适配器实例；无匹配返回 null，再走原 Prefab 素材路径。多个不同适配器结果、失效返回或解析异常阻止编辑。相同解析器 ID 不能覆盖。解析不会自动向父节点递归，消费端必须明确组件与选择边界。

源码确认：工作台复制/删除调用默认对象服务；服务在省略或传 null 时于 Undo 事务开始前解析；Scene 范围也调用 `ResolveObject`。放置保持素材声明的适配器路径。原问题已具备公开修复入口，无需本地复制通用解析系统或改框架。

框架发布说明报告其相关回归 14/14 通过（含 GUI、范围像素、Undo/Redo、失败回滚），这是框架样例证据，不是 Windward 产品回调或正式三关验收结果。

## 本地实际接线

新增 `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardObjectResolution.cs`。该 Editor 接线通过 InitializeOnLoad 注册同一个 `WindwardObjectAdapter` 实例及 `windward.scene-objects` 解析器；原 `WindwardLevelAuthoringAdapter` 中的临时 new/注册移除，避免注册后返回不同实例。域重载前注销解析器和适配器。

按 Windward 已发现的关卡场景及所选节点的明确业务组件识别检查点、区域、已有机关、出口、拾取、房间、接触伤害与世界复位参与者。关卡路径缓存只在 projectChanged 后失效，不在每次 SceneGUI 扫描 Assets 或整图。普通背景/装饰保留素材回退，玩家、普通 Tilemap、相机、预览场景和未知节点不被接管。带 WindwardSecretWall 的专用 Tilemap 属于已知机关，按其组件处理。

不迁移旧场景结构、不批量转 Prefab、不在解析时改 ID。选择仅含子节点业务组件的任意容器不隐式提升为机关根：请选真实业务节点或登记的完整 Prefab 根。原房间触发器若未包含自己的相机，复制会明确拒绝并回滚，应使用既有 Room 素材制作新房间；没有复制原相机所有权。

## 定向回归结果

| 范围 | 结果与证据 |
|---|---|
| 工作台真实按钮 | [27 项断言](evidence/level-object-resolution-0241/gui-transactions.json)。向实际绘制的复制/删除按钮发送 MouseDown/MouseUp，经完整 OnGUI 分发；原非 Prefab 检查点唯一 ID、源姿态、复制/删除 Undo/Redo、原区域与 tracker 关联同组恢复均通过 |
| 普通对象、Prefab、失败保护 | [46 项断言](evidence/level-object-resolution-0241/services-and-failures.json)。八机关与四背景/装饰目录项、Prefab 源、无适配器普通对象、外部场景、未登记返回拒绝、房间复制回滚、候选拾取新身份和删除失败保护。普通 Sprite 素材的 Prefab GUID 为空是预期，不冒称其拥有 Prefab 连接 |
| 非空载具/世界关联 | [9 项断言](evidence/level-object-resolution-0241/carrier-world-associations.json)。仅新建隔离夹具解除 Prefab 连接并加已有 TranslationSupportReset2D，明确实际非空的载具与世界列表随复制/删除及 Undo/Redo 同组恢复。正式对象没有解除 Prefab |
| Scene 实际范围 | 从 GUIView 读取实际绘制缓冲，Collider 4×10 时范围为 236×585 像素，改 6×2 后为 352×119；[Undo](evidence/level-object-resolution-0241/range-undo.json)和[Redo](evidence/level-object-resolution-0241/range-redo.json)准确复现相应结果。[原范围图](evidence/level-object-resolution-0241/range-before.png)、[修改后](evidence/level-object-resolution-0241/range-edited.png)已视觉检查；没有用相机重渲染替代 Handles |
| 保存重开 | [save-reopen.json](evidence/level-object-resolution-0241/save-reopen.json)。源 ID `wa-864ee1861aae427ab03d140825807cf9` 不变，新 ID `wa-edf772239ac44097a3fd23556e6f53ed` 保存重开后仍非 Prefab、解析到同一登记实例，场景 GUID 不变，校验零错误 |
| 正式试玩与死亡恢复 | [checkpoint-runtime.json](evidence/level-object-resolution-0241/checkpoint-runtime.json)、[death-recovery.json](evidence/level-object-resolution-0241/death-recovery.json)。隔离根 `Library/PlayerFormalAcceptance/2d704a3b63b943579fda26d659b98d23`；正式生命周期从新 ID 进入，移动既有接触伤害体形成真实伤害，死亡一次后恢复到新 ID，玩家继续运行，产品错误为空。没有直接调用死亡/瞬移恢复替代 |
| 实际键盘控制 | [jump-summary.json](evidence/level-object-resolution-0241/jump-summary.json)：普通跳一次，高约 1.608，右移约 2.140，123 个运行样本无产品错误；[controls-summary.json](evidence/level-object-resolution-0241/controls-summary.json)另记录艺术板移动/已有蘑菇弹射，不能将其零普通跳事件当成跳跃验证 |
| 停止与兼容 | [stop-and-discovery.json](evidence/level-object-resolution-0241/stop-and-discovery.json)：正式清理完成，原候选干净恢复，临时检查点删除，14 个关卡配置全部无错误。真实存储仅有既有空 writer lock，[校验值不变](evidence/level-object-resolution-0241/real-store.json)，不宣称已填充旧档兼容通过 |
| 正式三关只读解析 | [formal-readonly.json](evidence/level-object-resolution-0241/formal-readonly.json)：forest/prologue/summit 的 101/13/42 个非 Prefab 检查点、区域、接触伤害、房间节点均解析到同一项目实例，未发生 dirty 或保存；三关 Scene GUID 保持。另验证正常但未登记的场景不被项目解析器接管 |
| 保护 | [protection.json](evidence/level-object-resolution-0241/protection.json)：2,495 项与本轮起点一致；正式三关/Tile、玩家方案、包与部署身份不变。候选及独立拾取目录最终字节级恢复 |
| 0.24.1 构建 | [build.json](evidence/level-object-resolution-0241/build.json)：Windows64 Development，64.58 秒，269.97MB，0 错误、1 警告；输出 `Builds/Windows64/E05-0241/Windward.exe`。显式使用原正式三关和独立候选/引导副本，不改变全局发行资格 |
| 实际 Player | [player-summary.json](evidence/level-object-resolution-0241/player-summary.json)：正式进入候选，右移约 2.280、跳高约 1.608，返回 Menu，退出码 0，无产品错误；仅使用 `.utmp/level-object-resolution-0241/player` 独立根 |

本次构建警告为 Unity 报告包内 DingTalk、NovelSerif、NotoSansSymbols2、AlimamaDongFangDaKai 四个动态字体缓存发生变化，未手工修改 PackageCache 或通过缓存补丁消警。Player 的 D3D11 运行另记录一条 Graphics Ring Buffer 空间警告，动作和退出成功，但不将其描述为零警告。构建自动改写 ProjectSettings 的预加载资源，已核对旧备份 SHA256 与本轮起点完全相同后精确恢复；没有重置用户其他设置。

最终 [final-state.json](evidence/level-object-resolution-0241/final-state.json) 记录原候选单场景、干净、非 Play/非 Trial、非编译/非更新、无编译失败、21 个项目素材无重复 ID、有效构建登记零诊断、无活动独立 Profile。历史重连/构建告警先归档，之后清空 Console 并[再读](evidence/level-object-resolution-0241/console-final.json)为零错误零警告；本轮编译完成依据是已加载新程序集和 API，不能只凭清空后的 Console。

## 编译、连接历史和边界

前轮客户端握手失败后按规范重试 10 次停止；用户再次启动 Local HTTP Server 后，本轮通过同一 `http://127.0.0.1:8080/mcp` 的真实 MCP HTTP 会话连接并锁定 `Windward@14c64878d656e2e5`。内置客户端仍保留启动失败状态，使用项目 `.utmp/resolver_mcp.py` 发送 MCP JSON-RPC，不使用 BatchMode、dotnet 或 Editor.log 代替 Unity 编译。

机关技能闸门本轮返回 null，API 已加载。代码修改后主动通过 MCP 请求脚本编译；首轮 scripts 范围未导入新文件，已在确认旧轮完成且新类型缺失后执行 all 范围刷新/编译。最终 [新程序集证据](evidence/level-object-resolution-0241/compile-final.json) MVID `00957583-4728-412a-b8af-c458956eccf4`，新类型和解析回调已加载，非编译/非更新、无编译失败。编译后读取 Console，再执行上述测试和 Play。

候选备份恢复后的资源刷新一度等待就绪 60 秒超时。已立即请用户检查外部场景修改弹窗；用户确认重载后查询恢复，未重复刷新或绕过确认。此前 MCP WebSocket 关闭/重连告警已归档到 console-post-reload.json，不能混称为产品编译失败。

失败记录保留：服务夹具最初假设编辑候选含 Camera，改用独立临时相机后通过；范围脚本最初用了 Unity 6000.5 废弃 ID API，并使用了过严的黄色像素阈值，修正后取得上述实际像素证据；清理脚本最初调用了不存在的零参 ValidateEffectiveScenes，未执行任何场景修改，修正后完成。以上为动态验收脚本失败，不是项目程序集编译失败。

首轮新增检查点放在入口，与原检查点触发盒重叠，控制虽可操作但出现 QueueFull。保留 controls-overlap-failure.json；将临时副本移至独立艺术板并调整其真实触发盒后重做正式启动/死亡/控制，全程无该错误。没有改保存系统，也没有将首轮结果算通过。制作新检查点时必须分离不同 ID 的触发范围；复制保持原位置的工具行为不变。

E00/E01/E02 已核对；E03 的 B01 定向验收通过并销项；E04 补齐新检查点保存—重开—正式试玩—死亡恢复—返回编辑；E05 继续记录本补丁构建与既有覆盖。前轮 W04 全部机关手柄/实际触发、W07 本地编译错误和隔离 IO 失败注入、W10 整个 Unity 进程重开、W11 大图持续制作压力等未覆盖项保留。本次不是全项目测试，第二阶段整体仍不宣布签收，第三阶段不自动启动。

人工入口仍为 `Ember/Level/2D 关卡制作工作台`。先打开 `AuthoringCandidate.unity`，选择直接带 WindwardCheckpoint / WindwardRegion 等业务组件的节点，使用工作台复制/删除并 Undo/Redo；保存后以唯一检查点 ID 试玩，停止等待正式清理。原三关现在可只读发现并解析，正式制作时仍保留原身份、Grid、Tile Anchor、碰撞、玩家方案及 Prefab 关系。

82 项编辑断言对应的动态验收脚本及范围/保存/试玩脚本以 `*.cs.txt` 保存在本证据目录，供复核，不作为 Unity 运行代码导入。原始输入逐帧轨迹和 Player 日志在 `.utmp/level-object-resolution-0241/`。本轮没有新增制作素材或正式关卡，只增加一份 Editor 接线、删除旧入口一行注册，并更新文档和验收证据；无提交、推送、发布。
