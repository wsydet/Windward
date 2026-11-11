# 人工试玩反馈与候选剩余待办

用户在2026-10-31体验相邻Ready后要求停止，明确反馈“试玩过程中帧数保持在10帧以下”。没有提供主路、挥旗捷径、返程分别成功的确认，不能将本次人工会话标为玩法或美术签收。

本次请求`manual-start-20261031T0622504184041Z.json`，就绪记录为同名前缀`.ready.json`。独立存储`Library/PlayerFormalAcceptance/61e7136af2f3468f9db565751c3ddd72`原处保留；停止后5份文件另复制到`.utmp/forest-flag-path-20261031/storage-evidence/61e7136af2f3468f9db565751c3ddd72`并SHA256核对，见`manual-storage-20261031T062832.json`。未读取或迁移正式存档。

通过EmberLevelTrialSession.Stop正常停止；`.cleanup.json`确认Play/changing/trial/ready/authoringCleaning/storageCleaning/driver/stopping/pacing均false，编译/更新/编译失败false，LastError=null；唯一原场景`Candidates/B02Candidate.unity`、isDirty=false。停止后Console0错误/0警告，见`manual-console-20261031T062832.json`。没有在Play中编辑代码、资源或改玩家参数。

## 性能事实与未决原因

停止前`.before-stop.json`记录：unscaledDeltaTime=0.3418642秒（该单帧约2.93FPS）、smoothDeltaTime=0.317854375秒；targetFrameRate=60、vSyncCount=0、timeScale=1、captureFramerate=0、runInBackground=true、自动输入驱动false。当次查询时Application.isFocused=false，不能据此推断整段人工体验均在后台。单点快照佐证低帧现象，不代表全程平均FPS、CPU/GPU瓶颈或原因定位；Console无异常也不代表没有性能问题。

## 按优先级推进

1. **P0 性能复现和定位**：先设计短时、固定环境的人工Game视图前台基线；记录Game分辨率、Scene/Game/Inspector窗口、Profiler/Deep Profile状态、CPU主线程/GPU/渲染/物理/GC数据和采样窗口。对照只载主关与相邻两关，必要时比较工作台视图开闭，区分编辑器开销和运行内容开销。保留原始Profiler/帧时序；每次只改变一个诊断条件。尚未启动此批采样，不能声称已定位；预计较长的Play/采样须先说明范围耗时并取得授权。无需为诊断升级、构建或改PackageCache。
2. **P1 性能恢复后重做人工体验**：主路节奏、挥旗朝向和落脚点、右上出口/返程、危险提示及默认恢复分别记录。当前人工验收保持待验。性能问题修复前不以低帧体验推导修改玩家参数。
3. **P1 自动输入重复稳定性**：保留第五轮15项通过和后续失败；处理慢帧下控测过冲，不为凑测试改变产品手感。修复后仅复验受影响范围，较长测试遵守授权。已有回弹/生成证据不能替代风场实际助推验证。
4. **P2 内容制作**：根据有效人工反馈完善挥旗操作引导、出口返程导视、危险区视觉和装饰，再评估难度；维持roomId、GUID、真实边界、默认出生与旧关不变。歇脚关安全区/停表语义当前未新增。
5. **P2 剩余接线覆盖**：新候选其余7份预设目前仅预检；显式端口/检查点组合、未来左入口真正接入、Skill模块实际关闭/恢复与存量资产逐批审阅待做。不把本轮停止检查当作这些项目通过。
6. **另行授权项**：业务模板冲突Apply、包升级、正式路线采用、正式旧档迁移、旧25项矩阵、构建、提交发布。本次未执行。

本轮仅停止、保留证据和维护文档，无C#或场景资产修改，无需新增Unity编译。文档修改前快照在`.utmp/forest-flag-path-20261031/before-manual-feedback-20261031/`；回退只审阅撤销本次文档追加，不还原整目录、不删除隔离库或历史证据。
