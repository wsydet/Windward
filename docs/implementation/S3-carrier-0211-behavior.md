# Ember0.21.1载具：Windward独立行为验收

2026-10-22（原始报告文件名使用UTC时间）。本轮不升级或部署；当前包0.21.1/提交d11b6ea123603d10038ae7cb2522bfa1bdd566c2，已部署platformer-2d0.11.0/hash48deb2fc08b00e1c7ee279890b289dad。不是维护侧测试结果的转录。

新建`WindwardCarrierAcceptance`，通过旧正式入口选择`accept-`专用分支。旧collision/rider诊断与原始失败保持原样，旧标签的REPRODUCED不是验收通过。测试宿主保留-1000，支撑自动-500，PlayerModule唯一驱动；无手动Simulate、PrepareStep、额外Player FixedTick或玩家刚体覆写。新增宿主回调用于在-1000阶段构造本步障碍，只在Editor夹具中使用。

## 已完成批次

- `161928`：新增核心 **18/18通过**，清理完成。P01十个方向/切向用例；P04左右×StopVertical/ContinueVelocity×有无顶棚八组。核心实际FPS范围104.585–117.395，目标120，物理步约.02。
- `162510`：新增来源/生命周期 **6/6通过**，清理完成。九个独立原尺寸单向盒，上穿/下降落稳/左右跨格接缝；左右各一组唯一PlayerModule承载上穿；两种结束策略各一组替换、owner禁用、Body.simulated=false暂停/恢复、Teleport revision、支撑禁用/恢复。
- `162931`：第11步才引入顶棚的左右×两结束策略 **4/4通过**，清理完成。当步平台/Support/Command均归零，后续没有恢复旧Y。

三批标签不重叠，共28个不同用例。本轮无新增失败，旧缺口复现与维护侧首次失败未覆盖。

## 核心判据

P01是1×1 Kinematic实体盒，障碍沿法向距2、厚.5，41个.02物理步。显式ConfigureMotion(true,layerMask,.025)。单轴法向在约1.225位移停止；斜向法向停止后切向±4继续，位移超过2.9，不能以Motor整向量扫掠替代。测试使用脚本宿主发令，玩家不参与空载约束。

P04由合成键盘真实登台，Departure=None；ConstantRise Y20，13/60秒，PreserveControl。宿主保持期间只写X±2，不写Y。逐个采样22步，并明确断言第11步到期：StopVertical及已撞顶组合=平台/Support/Command的0/0/0；ContinueVelocity无顶棚=20/20/20，不能改结束策略掩盖差异。独立跳跃未混入这段采样，所以总Command此处可以直接比较。

原单向盒保持size(1,.3)、offset(0,.35)、179.5度、Grouping=false、独立Collider，无新增本地Rigidbody。上穿承载全程仍为Y20，未重复合成为40。原尺寸测试证明消费侧契约行为，不代表全部原房间路线。

核心轨迹记录物理步、dt、产品水平请求、到期后TargetVelocity、最终允许速度、平台/玩家位置、Support和MotorCommand。P04中hostY=0表示没有提交Y，不能解释为宿主发出清Y。位置字段可离线计算相邻采样区间速度，不能未经相位核对便与同一行指令对比。来源空载与生命周期四例未单独记录渲染FPS，不将其当作帧率稳定性证据。

## 保留范围

当前普通跳、移动惯性、旗跳/墙跳与风规则不改；152个玩家方案/配置、输入及Windward运行时文件与完整恢复预期字节相同（验收夹具另列）。Mountain只读。新类型经Unity刷新编译/域重载可用，Console无错误；不使用dotnet或BatchMode替代。

仍需：真实Mantis/Cloud接线、原房间路线、实际风/多来源合成、多个附着形状/薄障碍/角落/高速、owner销毁、完整暂停/转场及产品输入/快照交叉回归。后续按新契约分批接线，不重复部署，不凭此关闭P01/P04或S3。人工听感和手柄未代验。


## 原始证据与当前状态

- [核心18例](evidence/s3-carrier-probe-20261021-161928.txt)
- [来源与生命周期6例](evidence/s3-carrier-probe-20261021-162510.txt)
- [到期同一步净空4例](evidence/s3-carrier-probe-20261021-162931.txt)
- [28例汇总、14份第11步输出、保护哈希与位置差速度索引](evidence/carrier-0211-behavior-summary.json)
- [编辑器实际版本、编译类型及顺序记录](evidence/carrier-0211-editor-verification.json)

Importer读取三组件均为0，类声明依次-1000/-500/0；以声明及同一步行为证据共同核对，不把Importer的0误报成支撑实际无顺序。结束后回到Edit，Console错误0。本轮只增加验收代码、Editor条件夹具回调和证据，未修改五个模板运行源、产品方案、manifest/lock或部署记录。

后续继续真实载具接线与原房间，不重新部署。当前结论是消费项目独立核心/来源边界通过；P01/P04产品缺口和S3尚未最终关闭。

日志显示修正：上述原始报告首行沿用旧普通跳回归入口的candidate显示名，实际验收分支在Enter前将_feelComparisonScheme设为WindwardWaveTrajectoryCandidate。已修正后续carrier入口的显示名，保留原始报告字节；此项仅日志修正，不重跑已通过行为用例。
