# 玩家特效挂点与调参工作台 · 方案

- 任务：`20261212-player-effect-anchors`
- 修订：r1 / 2026-12-12 / Asia/Shanghai
- 状态：**已实施（2026-12-12）**；实施结果、偏差、验证与人工 Play 步骤见 [implementation.md](../../../.utmp/ember-workflow/20261212-player-effect-anchors/implementation.md)。方案正文保留为设计基线
- 需求基线：[requirements.md](../../../.utmp/ember-workflow/20261212-player-effect-anchors/requirements.md) r1
- 交接入口：[handoff.md](../../../.utmp/ember-workflow/20261212-player-effect-anchors/handoff.md) r2

方案正文只描述契约与步骤，不代表已获得实施、编译或发布授权。

## 0. 结论

1. 位置不再从碰撞体推导：运行时按“序列 → 挂点 → + 偏移”解析，特效生成后留在世界空间，不挂父节点。
2. 挂点全部挂在玩家根下（不随 `Visual` 翻转），墙点按实际墙面选择；缺挂点时回退到现有碰撞体底边，旧场景不报错。
3. 配置资产给八条序列各加“挂点 + 偏移（+ 可选逐帧覆盖）”，默认 0 偏移等于现行为。
4. 触发时机抽出一份共享表，运行时与工作台同源，避免工具与游戏两套判断。
5. 工作台是独立预览场景的编辑器窗口：真实动画逐帧/循环、触发帧标记、偏移拖拽、原地/模拟移动/假墙、连续播放、保存回资产；不进入 Play、不改场景。

## 1. 需求与非目标

有效需求见 [requirements.md](../../../.utmp/ember-workflow/20261212-player-effect-anchors/requirements.md)：R01–R09、AC01–AC10、D01–D05。

非目标：不烘焙合成图、不改动画 clip/图集/姿态曲线、不做生命周期跟随、不改触发玩法语义、不做美术重绘与音效调整、不新增运行时调试热键。

## 2. 当前事实（实施前需重新核对）

| 事实 | 位置 |
| --- | --- |
| 生成位置 = `Sensors.Shape.bounds` 底边中点，八条序列共用 | `Assets/Game/Module/WindwardPlayer/WindwardMovementPresentation.cs` L119–L129 |
| 触发点：新接受起跳 L74–L81、真实落地 L84–L90、滑墙每 10/60 秒 L106–L111 | 同上 |
| 特效为无父节点的世界对象，时长 0.28–0.33 秒 | 同上 L138–L155 |
| profile 只有音频与八条序列，无锚点/偏移 | `WindwardMovementPresentationProfile.cs` L5–L12 |
| 玩家 Prefab：碰撞体 1×1.75 居中（底边 -0.875），Sprite 节点 localPosition (-0.4, 0.425)，无挂点 | `WindwardPlayer.prefab` |
| 玩家动画由 Animator 状态逐帧换 Sprite；Windward 片段无姿态曲线（只换 Sprite） | `PlayerAnimationSession.cs`、`WindwardRise.anim` 等 |
| 方案资产 `WindwardScheme.asset` 提供 Controller 与各节点 clip 覆盖 | `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardScheme.asset` |
| 三个 Host 场景用同一 Prefab 实例，表现组件是实例附加组件 | `Assets/Game/Levels/Windward/*/*Host.unity` |

## 3. 数据与坐标契约

### 3.1 挂点层级（改 Prefab）

```
WindwardPlayer
└─ Fx                         （根下，不随 Visual 翻转）
   ├─ Feet                    localPosition (0, -0.875, 0)
   ├─ Body                    localPosition (0, 0, 0)
   ├─ WallLeft                localPosition (-0.5, 0, 0)
   └─ WallRight               localPosition (0.5, 0, 0)
```

- 全部挂在根下：`Visual` 会因朝向翻转 `localScale.x`，挂在其下会让左右墙点互换、偏移镜像。
- 墙点由运行时按 `context.Sensors.LeftWall / RightWall` 选择，不按朝向猜。
- 挂点位置为初始建议值，最终由工作台逐序列微调 offset 决定观感；挂点本身在 Prefab Mode 调整，工作台不保存挂点位置。

### 3.2 偏移语义

- 字段：`Vector2 offset`（世界单位）。
- **不随朝向镜像**：与现状一致——位置恒为锚点，只有特效 Sprite 的 `localScale.x` 随朝向镜像。
- 生成：`position = (anchor != null ? anchor.position : fallback) + (Vector3)offset.x/y`，`z` 沿用玩家 `transform.position.z`。

### 3.3 挂点解析与回退

- 优先级：序列上显式指定的挂点 → 按固定路径查找（`Fx/Feet` 等）→ 碰撞体底边中点。
- 回退时不抛异常；同一序列缺失只提示一次（`Debug.LogWarning` 一次即可），避免刷屏。
- 三个 Host 场景无需改场景：挂点随 Prefab 进入实例，按路径查找即可。

### 3.4 逐帧覆盖（可选的第二种偏移）

- 结构：`(stateId, frameIndex) → Vector2`，只在“该帧触发”的生成时使用；未覆盖用默认 offset。
- 数据存在 profile 内，序列化为数组；空数组 = 现行为。
- 不做生命周期内跟随（D03）。

### 3.5 世界空间保证

- 生成后不 `SetParent`；销毁仍由序列 `duration` 控制。
- 不使用对象池；与现状一致。

## 4. 触发定义（共享表）

新增运行时可见的静态表（建议 `WindwardEffectTrigger`），描述“在哪个状态、哪些帧/间隔会生成哪条序列”：

| 序列 | 状态 | 触发帧 | 说明 |
| --- | --- | --- | --- |
| jumpStill / jumpMoving | `jump` | 0 | 新接受的起跳 |
| jumpWall / jumpWallVertical | `wall-jump` | 0 | 墙面起跳 |
| landStill / landMoving | `land` / `hard-land` | 0 | 真实落地首帧 |
| slide | `wall-slide` | 每 10 帧（6 次/秒） | 滑墙持续生成 |
| turn | `move`（变向帧） | 变向当帧 | 现有转向生成 |

运行时仍由现有事件判定生成，表只提供“帧位与间隔”给工作台标点；两处必须读同一张表，改触发逻辑时同步更新。工具标点为近似值，最终以 Play 行为为准。

## 5. 运行时改动

1. `WindwardMovementPresentationProfile`：新增挂点枚举/引用与 `offset`，新增可选逐帧覆盖数组；不改音频字段。
2. `WindwardMovementPresentation`：
   - `Spawn(sequence)` 改为 `Spawn(sequence, stateId)`，按第 3 节解析位置；
   - 墙侧在 `slide`、`jumpWall*` 调用处传 `LeftWall/RightWall` 结果；
   - 保留现有镜像、排序层（`WindwardVisualLayers.ActorEffect`）与时长逻辑。
3. 新增 `WindwardEffectTrigger`（表）与挂点 ID 定义；两者都在运行时程序集，编辑器程序集读取。
4. 八条序列在 `MovementPresentation.asset` 中赋默认锚点：地面/落地/转身 → `Feet`；墙跳/滑墙 → 按侧面解析。

## 6. 工作台

### 6.1 结构

- 新编辑器窗口（建议 `Assets/Game/Module/WindwardPlayer/Editor/WindwardEffectWorkbench.cs`，程序集 `Game.WindwardPlayer.Editor`）。
- 顶部：方案资产（默认 `WindwardScheme.asset`）、状态、朝向、播放模式。
- 左：动画时间轴（帧号、步进、速度、循环）。
- 中：预览场景（Scene 视图），显示玩家、挂点、特效。
- 右：序列选择、挂点、offset、逐帧覆盖表、保存按钮。

### 6.2 预览场景

- 用 `PreviewSceneStage` 模式（参考 `PlayerHitShapePreview`）复制玩家 Prefab。
- 移除玩法组件（`PlayerController`、`Entity2D`、`EntityMotor2D`、`EntitySensors2D`、`PlayerSceneParticipant`、`WindwardFlagActor`、`Rigidbody2D`、`BoxCollider2D`），保留 `Animator`、`SpriteRenderer`、`Fx` 挂点；具体移除名单按 `RequireComponent` 实测调整。
- 用与运行时相同的 `AnimatorOverrideController`（`PlayerAnimationProfile.Controller` + 各节点 `key → clip`），`animator.Play(state, 0, t); animator.Update(0)` 冻结姿态；`speed = 0`。
- 朝向切换：直接设 `Visual.localScale.x = ±1`。

### 6.3 播放模式

- **原地**：只核对单帧对位。
- **模拟移动**：给预览玩家恒定 `vx`（跑速/跳速预设）或镜头跟随，特效留在世界空间，可看出“落在身后”的距离。
- **假墙**：在 `WallLeft/WallRight` 生成临时墙面，核对贴墙关系。

### 6.4 触发帧与连续播放

- 时间轴上按第 4 节表标出触发帧；到帧时在锚点生成真实特效对象，按序列时长存活，继续播放不回收。
- 连续播放整段动作（循环、可串动作），是“改完立刻看效果”的主入口；播放用的是同一份生成逻辑，所见即游戏行为。

### 6.5 保存

- 只写 profile：`SerializedObject` + `Undo.RecordObject` + `EditorUtility.SetDirty`；保存后重开窗口仍生效。
- 不写场景、不改 Prefab、不改动画资产。

### 6.6 边界

- 不进入 Play、不跑 FSM、不跑物理；触发只是按共享表模拟。
- 预览场景关闭即丢弃，不保存。

## 7. 改动清单

| 文件 / 资产 | 改动 |
| --- | --- |
| `WindwardMovementPresentationProfile.cs` | 新增锚点枚举/引用、`offset`、可选逐帧覆盖 |
| `WindwardMovementPresentation.cs` | `Spawn` 解析锚点 + 回退 + 墙侧选择 |
| 新增 `WindwardEffectTrigger.cs`（运行时） | 状态→帧/间隔表 |
| 新增 `WindwardEffectWorkbench.cs`（编辑器） | 工作台 |
| `WindwardPlayer.prefab` | 新增 `Fx` 及四个挂点 |
| `MovementPresentation.asset` | 八条序列赋锚点与默认偏移 0 |

## 8. 实施步骤（可停点）

1. 数据与运行时解析（编译通过即可停）。
2. Prefab 挂点 + 资产赋值（在三个 Host 核对按路径可找到）。
3. 工作台骨架：预览场景 + 动画逐帧播放。
4. 触发帧标记 + 特效生成 + 连续播放。
5. 模拟移动 + 假墙。
6. 保存与 Undo 自检。
7. 三个 Host 各做一次跳跃/落地/滑墙的 Play 核对与坐标断言。

## 9. 最小验收

- 编译：MCP 请求编译，确认本轮域重载完成、Console 无错误（不能只凭 refresh 成功）。
- AC03：生成后 0.3 秒内世界坐标不随玩家变化（坐标采样断言）。
- AC01/AC02：三个 Host 各一次跳跃、落地、滑墙，观察位置并记录坐标。
- AC04：临时无挂点实例回退验证。
- AC05–AC07：工作台五项操作（选状态、逐帧、拖偏移、保存重开、连续播放+模拟移动/假墙）。
- AC08：三个场景分别进入核对。
- AC09/AC10：变更清单核对 + 相关表现脚本回归。

## 10. 风险与回退

- 工作台移除组件可能触发 `RequireComponent`/初始化异常：先在空场景试验，必要时改为“只保留所需子树的复制体”。
- 挂点路径查找对改名敏感：路径集中定义，改名同时改常量。
- 逐帧覆盖若使用会导致工具与运行时两套读取点：只允许在运行时 `Spawn` 内读一次。
- 回退：删除新增字段与工作台即可恢复现行为；挂点留在 Prefab 不影响运行（未被引用时）。

## 11. 未决问题

| ID | 问题 | 建议 |
| --- | --- | --- |
| Q03 | 逐帧覆盖是否在工作台显式编辑 | 建议先只做数据结构，界面后置；验证确有需要再暴露 |
| Q04 | 人工 Play 签收人 | 需用户指定 |
| Q05 | 墙点初始位置（静态 ±0.5 还是动态取碰撞体边缘） | 建议静态，工作台调 offset 覆盖 |
| Q06 | 挂点位置是否也由工作台保存 | 建议不做，走 Prefab Mode，降低误保存风险 |

## 12. 授权边界

- 本方案不构成实施授权：实施需在新对话中明确要求按本文件执行。
- 实施阶段需要：修改上述 C#/Prefab/资产、Unity MCP 编译与 Play 验证；提交、推送、发布不在范围内。

## 13. 新对话启动文本

```text
按方案实施任务 20261212-player-effect-anchors（玩家特效挂点与调参工作台）。
先读项目 AGENTS.md / CLAUDE.md、实际 Ember 包公共工作流规范，以及
.utmp/ember-workflow/20261212-player-effect-anchors/handoff.md 与 requirements.md，
再读 docs/design/editor/windward-player-effects-workbench-20261212.md。
核对工作区与 MCP 可用性后按方案第 8 节顺序实施；每步编译验证，不越到提交/发布。
完成后更新 implementation.md / handoff.md 与证据，返回任务 ID、结果与文件索引。
```
