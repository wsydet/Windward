# P04-D01：承载下降减速时最终提交Y保留上一拍（待维护判定）

日期2026-10-22。Windward Ember0.21.1 / platformer-2d0.11.0。P04尚未签收；本单是下降加减速补充边界，不否定此前到期第11步专项结果。只读调查，未修改模板或PackageCache。

## 实际复现

产品真实蘑菇→螳螂→乘员：上弹20，13/60秒ConstantRise、ContinueVelocity；保持到期后原宿主每原60Hz步减2（当前fixed .02换算减2.4），下降限速-4沿用旧分支，允许短暂-6.4后下一步回-4。玩家由真实键盘跳上载具，机关原尺寸触发器实际进入，一次Accepted，多碰撞体去重。

首次三向全部重现：`docs/implementation/evidence/s3-carrier-probe-20261021-181217.txt`及`rider-real-mechanism-*.tsv`。补录上弹：`s3-carrier-probe-20261021-181624-rider-real-mechanism-0.tsv`，step22允许/支撑Y=-4、CommandVelocity.y=-6.39999；grounded=true、SelfVelocity.y=0、仍同一Support.Source，脚底和顶面相差约-.01。

## 独立最小复现（已执行）

`WindwardFlagAcceptance.LaunchS3CarrierProbes("product-descent-trough")`；代码 `Assets/Game/Module/WindwardPlayer/Editor/WindwardCarrierDescentIsolation.cs`，宿主 `WindwardCarrierProbeDriver`(-1000)，正式EntityTranslationSupport2D(-500)、唯一PlayerModule固定步。

矩形通用运动平台、真实键盘登乘后只通过公开SetVelocity提交速度：step1..11=20；step12..22=20-(step-11)*2.4；step23..25=-4。无Mantis业务、无风、无蘑菇、无挥旗、无额外玩家FixedUpdate、无手工Physics.Simulate、无内部字段覆写。

原始报告 `docs/implementation/evidence/s3-carrier-probe-20261021-181933.txt`，原始 `s3-carrier-probe-20261021-181933-descent-isolation.tsv`：

|step|允许Y|支撑Y|最终提交Y|自身Y|grounded|同一支撑|
|---|---:|---:|---:|---:|---|---|
|21|-4|-4|-4|0|true|true|
|22|-6.4|-6.4|-6.4|0|true|true|
|23|-4|-4|-6.4|0|true|true|
|24|-4|-4|-4|0|true|true|

实际FPS113.363，目标120，fixedDelta约.02，合成键盘。输入清理完成。

重要限制：此记录证明最终提交与当前支撑速度不一致；逐步脚底/顶面仍保持接触，尚未证明实际物理位移出现分离或滑落。请维护侧明确CommandVelocity是否承诺在无自身Y的稳定承载时等于允许承载速度；若本项仅是有意的物理解算前预测值，请提供明确契约和最终物理一致性验收入口，不应直接把字段差异宣称为运动缺陷。

较窄对照 `181624-descent-isolation.tsv`没有-6.4低谷，直接下降到-4，25步通过；它不足以覆盖上述实际波形。两个结果均保留。

## 所需契约与交付

1. 正式支持持续承载时平台下降后减速/钳回限速的序列；无自身垂直输入时，玩家不得额外累积旧平台Y或重力。明确允许速度、支撑速度、CommandVelocity、Rigidbody实际速度及位移各自的采样阶段。
2. 若确认模板缺陷，在模板内修复；Windward不通过改原重力、去掉原限速低谷、手写刚体或反射字段规避。若是采样契约差异，给出正式最终位移/速度观测和可重复验收方法。
3. 增加以上准确速度序列，以及-4.4→-4侧弹、单/双碰撞体、单向顶面、不同物理步、撞顶/落地/离台/替换清理专项；分别记录固定步提交和真实物理后位移。
4. 回归此前第11步到期、P02水平控制、P03资格刷新、P06尾段；不得影响当前移动惯性、普通跳、墙跳、旗跳和空中挥旗自动回弹。
5. 正式发布框架/模板版本及hash，通过正式消费流程交付。模板测试通过不能代替Windward实际机关乘员组合和原路线复验。

影响：S3乘员弹射完整签收及P04补充边界；独立玩家挥旗驱动/原房间路线可继续。当前没有将本单计作已解决。

## 2026-10-22 消费更新

Ember0.21.2/platformer-2d0.11.1已实际消费；准确低谷最小用例与三向原尺寸蘑菇/螳螂/乘员4/4通过，提交与物理后分别验证，旧失败保留。见S3-P04-D01-0212-consumption.md与报告035438。本单具体复现范围已修复，不再作为该四例阻塞；P01/P04整体与S3仍未签收。
