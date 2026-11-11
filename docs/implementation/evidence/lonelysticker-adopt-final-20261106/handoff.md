# 孤独的贴纸：最终候选采用接续

2026-11-06。用户已批准 border-slots 版本写入 Unity 并同步发布网页；包含整体 (-4,+2.125) 校准、342 格主体/碰撞、4 格原生单向平台及 FlyingMantis 顶边 22 格接缝补片。

用户明确右口只保留 4 格实物口，邻关适配时再连接。本次不注册右口、不新增 Graph 连接，不跳接 DandelionBounce。左口 Bottom/1 与 FlyingMantis Top/3 使用 v7，锚点 (168,103.5)，净口 [166,170]。右口 [182,186]，两口对称，各留 2 格支撑、2 格下行空隙。

## 当前状态（已写入、发布并完成线上回读）

- Unity 两关已保存并重开验证，`reopened-integrity.json` passed=true：LonelySticker 342 格、FlyingMantis 427 格实体；四个原生平台保持原对象，碰撞为 1×0.3、Effector 有效。两端口官方匹配结果为空（匹配）。
- 贴纸身份/目录/动画字段、检查点身份与原隐藏墙行为保留。检查点恢复点随已批准整体变换到 (159.64,106.41)。原隐藏墙空视觉碰撞组件启用状态已恢复并重新保存、提取核对。
- 保存后地形与装饰渲染与确认候选逐像素相同。唯一图像差异是保留当前 Unity 粉色贴纸；旧 Mountain 候选为橙色图标，未改变正式贴纸行为。见 saved-candidate-comparison.png、visual-identity-check.json。
- Graph 只更新两房 authoredWorldOrigin 与实际房框一致，连接数组不变，右口未登记。
- 网页采用副本 `unity-2592b35695d2759a09b4`，13 关；10 个相关机关身份回读，142 个全目录登记总量不变。两关 materialize/validatePatch/校准稳定、无待执行机关移动或创建；冻结 rooms.json 未改。
- 网页 TypeScript 检查、Vite 构建、现有提交钩子通过。只提交推送妙搭子仓库四个 JSON，提交 `9243acf03f045a9932927ba66c702184d1641e47`；发布 `7705023085946686701` 已 finished 且 commit_id 对应。
- 网址 https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3 。浏览器已重新载入本轮版本，分别查看两关并下载实际线上导出；`published-check.json` passed=true，房框、接口、实际 Unity 引用和机关身份/行为一致，无待执行移动、创建或隐藏墙编辑。显示证据为 published-lonely.png、published-flying.png，导出存档为 published-export.json。此前旧版首次载入发生 60 秒素材请求超时，本轮成功载入后另行核对。
- 线上回读注意：未进入房间时，导出顶层冗余 `frame` 可能暂留冻结源房框，`patch.worldFrame` 和实际显示使用新房框；进入两关后再导出，两处 frame 均与保存基准相同。记录为既有元数据整理问题，本轮未修改前端代码。不得把顶层旧 frame 当作正式房框回写。FlyingMantis 的 765 项规则派生字段经前端规范化，与本地 materialize 结果一致，实际 Unity Tile/Sprite/矩阵引用未改变。
- 资源经 MCP 刷新，编辑器空闲；无项目 C#/asmdef 改动。Console 仅有此前 MCP 重连失败两条，无编译错误。本轮未 Play/真实路线验证。

## 执行经过（保留）

- 正确 Windward MCP 已恢复，官方三个业务 guard 通过，FrameworkScene 清洁且非 Play。
- 24 个正式文件已备份至 `.utmp/lonelysticker-adopt-final-20261106/backup`；哈希见 protected-before.json。
- 已读取两场景真实 Tile/Sprite/矩阵及所有组件；before.json 与 source-sprite-index.json 为本轮证据。
- 已准备 payload.json、flying-cap.json 与 apply-preview.cs.txt；通过内存 C# 编译后，独立预览请求返回空结果，目前只出现 request-preview-started.txt，尚无成功/失败回执。已立即请用户检查编辑器状态。不要重复执行此请求，也不要开始正式保存或发布。
- 当时临时校验脚本只在 `.utmp`，未改项目 C#/asmdef。随后原请求完成：两房 preview-errors 均为空；按用户既有授权执行 save=true，保存回执齐全。不要再次运行 apply-save 或 sync.py（后者向邻关追加补边，非幂等）。

## 后续边界

本轮预检、正式保存、保存重开、资源映射同步、发布与线上导出核对均已完成，不要重新运行 apply-save.cs.txt 或 sync.py。以当前 Unity 保存文件及采用副本 `unity-2592b35695d2759a09b4` 续接。

右下口保持 physical-only-await-neighbor，后续邻关适配再登记连接；FlyingMantis 与 StickerBehind 的历史侧口偏差不属于本轮成对底口调整，另行适配。尚未进行 Play 或真实通关路线验收。网页冗余 frame 字段的统一规范化可在后续前端维护时处理。

本次不删除旧素材、不升级框架、不提交 Unity 主仓库、不启动全量或长测试。
