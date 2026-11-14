# Windward 老项目后处理复刻方案

日期：2026-11-14。状态：**方案 A 已本地实施、增强泛光已正式采用，用户决定本项收束截断**。三章背景开启的新截图与有限验证已交付，不再追加校准或测试；山顶边缘缺图保留为独立已知问题，不作为本项后续必做。当前参数与收束边界见[最终回执](../../../implementation/post-processing-replication-20261114/calibration-v2/README.md)，首次实施、失败保留及历史证据见[实施回执](../../../implementation/post-processing-replication-20261114/README.md)。下文调研及“尚未实施/未来验证”描述保留为设计阶段事实，以最新实施回执为当前结论。

设计轮按 `ember-solution-design` 进行静态调研，只写本目录设计和证据。不修改老项目或当前项目的业务代码、场景、配置、包，不启动 Unity Play、编译、构建、升级、部署或发布。保存本文本身不代表批准实施。后续用户要求代开新对话接续方案A，实施范围及仍不授权事项见第7节补充。

## 1. 推荐结论与需求

在当前 Unity 6000.5.4f1 / URP 17.5.0 / Linear 环境中，用原生 Volume 复刻老 Mountain 的**序章、森林、山顶三套章节效果**。先建立原值基线，再针对色彩空间和 Bloom 版本差异做有限视觉校准；由当前章节 Host 的场景会话持有启用和释放，不在每个 Content 房间复制 Volume。

目标是恢复老项目的暖黄序章、绿色森林和橙暖山顶，以及其柔光、镜头污渍、暗角、轻微色差。色调描述来自配置推断，本轮未观看两工程的实时画面对照。首版复刻标准建议为“效果构成和章节氛围接近原版，允许为当前管线校准参数”，不是逐像素一致。

项目专用 Profile、纹理、接线和生命周期适配都归 Windward。已有 URP 和 SceneFlow 能力足够支撑初版，不提出 Ember 框架、模板或包升级，也不修改 PackageCache、模板快照。

非目标：重做光照/材质/贴图、迁移旧相机与 Cinemachine 2、切换整个项目色彩空间、增加景深/动态模糊/雾/滤镜菜单、重跑全图通关、恢复旧地图、重做当前 UI。主菜单和结尾不新增章节滤镜；退出章节恢复进入前状态。现有样例后处理是否以后从菜单中清理，另行处理。

## 2. 证据和当前事实

原工程：`C:/Users/wuyu/My/Mountain`。来源配置逐项参数、override 标志、资产 GUID、场景接线和 SHA-256 见 [evidence.json](evidence.json)。[collect-evidence.py](collect-evidence.py) 可重新生成该静态证据，只写本目录的 evidence.json；它不是迁移工具。旧脚本有非 UTF-8 文本，搜索读取以替换字符容错，源文件 SHA-256 仍按原始字节计算。

### 2.1 工程环境

| 项目 | Mountain（旧） | Windward（当前） |
|---|---|---|
| Unity | 2021.3.23f1c1 | 6000.5.4f1 |
| URP | 12.1.11（manifest） | 17.5.0（manifest/lock 和实际包源码） |
| Cinemachine | 2.8.9 | 3.1.7；继续沿用当前房间镜头 |
| 色彩空间 | Gamma，`m_ActiveColorSpace: 0` | Linear，`m_ActiveColorSpace: 1` |
| 管线选择 | Graphics 指向旧 RPAsset，六档 Quality 的覆盖均为空 | Graphics 默认为空，但 Quality 的 PC/Mobile 均指向 URP；不能判断为 Built-in |
| 桌面默认 | Ultra 继承旧 RPAsset | PC_RPAsset；Standalone 默认 PC |
| HDR / 调色 | RPAsset HDR=1，LDR grading，LUT=32 | PC/Mobile HDR=1，LDR grading，LUT=32 |

依据：两工程的 `ProjectSettings/ProjectVersion.txt`、`Packages/manifest.json`、`ProjectSettings/ProjectSettings.asset`、`GraphicsSettings.asset`、`QualitySettings.asset`；当前实际包为 `Library/PackageCache/com.unity.render-pipelines.universal@e38be786c41e`，Ember 实际包 `com.ember@ad7f89f5ad0c/package.json` 为 0.25.5。

旧 Renderer 是普通 Universal Renderer / Forward，不是 2D Renderer；`m_RendererFeatures: []`。当前 PC_Renderer 有既存 SSAO，且渲染模式与旧工程不同。本功能先保持当前 Renderer，不顺便清理 SSAO 或切换渲染模式；若残余观感差异与此有关，再单列验证和决定。

### 2.2 老项目真正使用的配置

| 章节 | 场景 | Profile（相对 Mountain） | GUID |
|---|---|---|---|
| 序章 | `Assets/Level/Level-Prologue.unity` | `Assets/Level/Level-Prologue/Global Volume (1) Profile.asset` | `e47c95370241aa84c862534db23627a3` |
| 森林 | `Assets/Level/Level-Forest/Level-Forest.unity` | `Assets/Level/Level-Forest/Level-Forest/Global Volume Profile.asset` | `0c2f00e9bf882b04aa9a78fd5665119c` |
| 山顶 | `Assets/Level/Level-Top.unity` | `Assets/Level/Level-Top/Global Volume Profile.asset` | `12480f92a8f229a44894e2135eac6874` |

三处场景 Volume 组件启用，对应 GameObject active=1；均为 Global、priority=0、weight=1、blendDistance=0。三处输出相机均启用 post-processing、HDR，Volume mask=Default（1），AA=0、Dithering=0。

森林另有 `Global Volume Profile 1.asset`（GUID `6cf68ac53a477244e9b62ae5a361ab94`），其所有已解析效果和参数与正式森林 Profile 相同。在旧 Assets 的 unity/prefab/asset/cs/playable 扫描中，只有三处正式场景引用三套正式 Profile，没有找到该副本引用。初版不复制它，也不对老工程做删除。

旧 `Main menu.unity`、`End.unity` 相机后处理为 0，未找到 Volume。正式三章所需效果均来自 URP 原生 Profile；在旧业务脚本搜索中未发现调节 Volume/Bloom 的动态控制。没有证据支持“每房间一套滤镜”或“死亡时额外变色”。

### 2.3 精确参数基线

下表数值直接取 YAML。颜色为源序列化 RGB 浮点值，**不是可直接替代为十六进制色值的美术定稿**。除特别注明外，这些参数均 active=1 且 override=1。

| 参数 | 序章 | 森林 | 山顶 |
|---|---|---|---|
| Bloom threshold | 0.7 | 0.72 | 0.74 |
| Bloom intensity | 0.43 | 0.45 | 0.37 |
| Bloom scatter | 0.7 | 0.32 | 0.31 |
| Bloom clamp | 65472.28 | 65472 | 65472 |
| Bloom tint RGB | (0.9811321, 0.9138348, 0.44891423) | (0.6625705, 0.8773585, 0.39315593) | (0.93333334, 0.61435926, 0.2705882) |
| Bloom highQualityFiltering | false | false | false |
| Bloom skipIterations（旧接口） | 2 | 2 | 2 |
| Bloom dirtTexture | lensDirt7.png | lensDirt8.png | lensDirt8.png |
| Bloom dirtIntensity | 3.73 | 2.83 | 2.38 |
| ColorAdjustments postExposure | 0.2 | 0.59 | 0.34 |
| contrast | -1 | -4 | 2 |
| hueShift | 1 | 1 | 0 |
| saturation | 4 | 5 | 2 |
| colorFilter | 白色，override=false | 白色，override=false | 白色，override=false |
| Vignette color RGB | (0.21698111, 0.12505701, 0.046057317) | (0.11764706, 0.18039216, 0.121427335) | (0.1509434, 0.070487715, 0.13265799) |
| Vignette intensity | 0.4 | 0.38 | 0.44 |
| Vignette smoothness | 0.16 | 0.17 | 0.19 |
| Vignette center / rounded | (0.5,0.5) / false | (0.5,0.5) / false | (0.5,0.5) / false |
| ChromaticAberration intensity | 0.05 | 0.03 | 无组件 |
| Tonemapping | 无组件 | mode=1（Neutral） | mode=1（Neutral） |

注意：山顶没有 ChromaticAberration，序章没有 Tonemapping。这些不能照抄森林补上。当前工程有默认 Profile 继承，新的山顶 Profile 必须显式覆盖色差强度为0，序章必须**显式覆盖 Tonemapping None**，而非仅省略组件。

需要的纹理只有两张：

- `Mountain/Assets/render/lensDirt7.png`：GUID `221039e3cf12c8d4eb6b372910d7c6a0`，序章使用。
- `Mountain/Assets/render/lensDirt8.png`：GUID `a80618658d24e0344a31059bc4afd2d7`，森林与山顶共享。

当前 Assets 的 meta GUID 扫描未命中这两张图。实施前仍按内容 hash 核对是否存在改 GUID 副本，避免重复导入；复制时保留有效导入设置并重接引用，不把旧包、旧相机、旧 RPAsset 一起搬来。其他 lensDirt1/10/14 本轮无迁移理由。

### 2.4 当前项目已有的样例后处理

`Assets/Game/Scenes/FrameworkScene.unity` 已有：

- 主输出相机 `CinemachineBrain`：URP Base，post-processing=1，HDR=1，Volume mask=1；camera stack 指向 UICamera。
- UICamera：Overlay，post-processing=0；EUI Canvas 为 Screen Space Camera，绑定 UICamera。
- Global Volume：启用、priority=0、weight=1，引用 `Assets/Settings/SampleSceneProfile.asset`。
- SampleSceneProfile：Bloom threshold=1 / intensity=0.25 / scatter=0.5 / HQ=true，Vignette intensity=0.2，Tonemapping Neutral；MotionBlur active=false。
- PC_RPAsset 和 Mobile_RPAsset 的 `m_VolumeProfile` **也引用 SampleSceneProfile**。仅禁用场景 Global Volume 或改变 Volume mask，不足以消除管线默认 Profile 的继承。
- URP GlobalSettings 还有 `DefaultVolumeProfile.asset`，其中常规视觉效果主要为中性/强度0，另含测试/自定义条目。本轮记录事实，不借此展开全项目默认配置清理。

因此，“当前完全没有后处理”与磁盘接线不完全一致；准确缺口是**缺少老项目章节配置和生命周期接入**。实际运行画面、当前编辑器 Quality 及效果是否被其他设置抑制，本轮未运行验证，不能仅凭文件宣称用户实际已经看到了样例效果。

## 3. 方案比较

| 方案 | 用户看到的结果 | 成本 / 影响 | 回退与判断 |
|---|---|---|---|
| **A：当前 URP 下原生 Volume 复刻并校准（推荐）** | 恢复三章效果构成，按原值起步，校准 Gamma→Linear 和 Bloom 差异 | 小到中等：3套Profile、2张纹理、1个项目参与者、3处Host接线；不增加包 | 去除参与者接线即可恢复原画面；代码和资源可独立移除 |
| B：只搬数值，不做画面对照校准 | 效果存在、数值可追溯，但可能亮度/柔光/颜色明显不同 | 最小；适合快速基线，不能作为视觉复刻完成 | 可作为A第一步，不推荐作为最终验收 |
| C：以旧 Gamma 渲染结果严格匹配为目标 | 尝试更高保真，但仍需旧版运行参考和管线差异核对 | 大：隔离渲染实验/兼容Shader，或全局Gamma迁移会影响材质、粒子、UI等；不只是搬Profile | 只有A无法满足且用户明确要求严格匹配时另行设计；当前不授权切换Gamma或自定义渲染链 |

估算按工作量分级，不承诺工时；视觉来回次数与用户对还原度的要求有关。

## 4. 推荐方案的关键契约

### 4.1 章节归属与数据

建议目录（实施前核对项目资源约定）：

- `Assets/GameResource/Windward/Rendering/PostProcessing/`：`ProloguePostProcess.asset`、`ForestPostProcess.asset`、`SummitPostProcess.asset`。
- `Assets/GameResource/Windward/Rendering/PostProcessing/Textures/`：两张 lensDirt。
- `Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs`：项目专用参与者，不新增全局 Manager。

Profile 是只读共享配置；运行不修改 `sharedProfile` 内的子资产。原值与校准后值的差异写入实施回执，不能覆盖本文源参数表来伪装完全照搬。

每套 Profile 显式确定 Bloom、ColorAdjustments、Vignette、ChromaticAberration、Tonemapping；源缺省效果也显式写中性值。首次实现可对景深、动态模糊、FilmGrain、LensDistortion 等非目标效果设置明确关闭值，防止默认继承引入额外滤镜。`active=false` 不等同于以参数覆盖掉下层效果，应使用相应 Off/None/强度0并启用 override。

沿用 Default Volume layer，章节 Volume 建议 priority=100、weight=1、Global=true，完整覆盖现有 priority=0 样例的相关参数；不需要为本功能修改 TagManager。管线默认和样例 Profile 保留，菜单及无章节场景恢复原样。若实施时发现其他更高优先级 Volume，须先核对所有者，不直接任意提高优先级。

### 4.2 会话生命周期

当前三章宿主：

- `Assets/Game/Levels/Windward/Prologue/PrologueHost.unity`
- `Assets/Game/Levels/Windward/Forest/ForestHost.unity`
- `Assets/Game/Levels/Windward/Summit/SummitHost.unity`

现有 `GameSceneScope` 串行 Prepare/Start、逆序 Dispose；章节 Host 常驻，Content 按一跳加载/休眠/卸载。`WindwardRoomChapterParticipant.Load` 禁止 Content 中出现额外 `GameSceneParticipant`。所以参与者只能接在 Host，不能放入32房或第33房 Content。

建议参与者登记在章节准备参与者之后、玩家提交参与者之前；保持已有相机/房间表现的必要次序。Prepare 只校验 Profile、相机与所有者，并准备**禁用的** Volume；不得因候选场景加载/Awake/OnEnable 就让滤镜生效。Start 在正式会话提交时启用；Dispose 同步禁用并回收，未启动结果也可安全释放。

旧结果迟到 Dispose 只能释放自己创建的 Volume，不可查找/关闭全局“当前Volume”，不可恢复新会话正在使用的旧参数。当前方案不需要改相机开关，因此尽量不占用共享相机状态。若实施时确需修改，必须保存本次前值并按owner/代次检查恢复。

死亡原位恢复替换玩家参与者，章节 Profile 应持续存在，不重建、不闪回样例。正常章节转场在现有遮幕内完成切换，不新增独立渐变/协程/时间缩放依赖。退出回菜单/结尾或准备失败时释放本章节效果；暂停不移除滤镜。

现有 Visual/Passability Level 多数直接引用这三处 Host，第33房 FallingMantisApproach 的独立查看也引用 ForestHost，原则上自动获得同章效果；实施只做代表性入口验证，不批量重写全部历史 Review 资产。

### 4.3 相机与 UI

效果由 EmberCameraManager 的真实 MainCamera 输出消费，Cinemachine 虚拟镜头只负责位置/取景。房间切换、冲量、镜头尺寸和当前蓝图定位不改，不给每台虚拟相机挂 Volume 扩展。

期望：世界画面接受章节后处理，EUI文字、旗面编辑、Loading遮幕保持清晰及原有颜色/覆盖能力。保留现有 Base后处理开启、UICamera后处理关闭的分工作为首个验证候选。当前URP源码 `UniversalRendererRenderGraph.cs` 由 `cameraData.postProcessEnabled` 判断本相机pass，支持此设计推断，但**尚未运行证明堆栈最终呈现和UI隔离**。

Unity 官方对“整个堆栈统一后处理”的常规建议是只在最后一台相机执行，见 [Camera stacking in URP](https://docs.unity.com/en-us/engine/6000.5/manual/cameras/urp/multiple/camera-stacking-concepts)。本需求要保留 UI，不能照该建议把章节滤镜直接移到 UICamera。先用一章确认当前分工；若UI仍受污染或效果丢失，记录实际pass/截图，再设计最小的本地合成适配，不擅自改成全UI滤镜或自动扩大到RendererFeature重构。

### 4.4 版本与颜色差异

当前实际 `Runtime/Overrides/Bloom.cs` 不再提供旧 `skipIterations` 字段，使用 `downscale`、`maxIterations`，并有 `filter`。不能把旧YAML字段的存在当成Unity17仍消费该参数，也不能把 `skipIterations=2` 直接当 `maxIterations=2`。

建议通过当前 Unity API 创建新 Profile，通用参数逐项赋值；Bloom 从 Half、Gaussian、maxIterations=6 建立试验基线，再按参考画面确定。这个6是当前默认候选，**不是旧版2的精确换算**。原值基线中应标明这项待校准。相关接口依据为已安装包源码，通用参数说明见 [Unity Bloom reference](https://docs.unity.com/en-us/engine/6000.0/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom)。

Gamma→Linear 会改变资源、颜色混合与亮部阈值的关系；不对序列化 tint/暗角 RGB 机械地再做一次线性转换。先保持原始浮点基线和源TextureImporter设置，按当前API的颜色语义检查，再从后处理参数有限校准。**本方案不切换全项目Gamma**，也不承诺只改曝光就能逐像素一致。

不得为了“更好看”自动开启ACES、HQ Bloom、额外雾或色彩查找表；偏离原效果构成的美术增强应单独决定。

## 5. 分步实施与最小验收

只有用户明确授权实施后才执行。默认目标为编辑器内三章效果；不含桌面重新打包。纯文档本轮无需Unity编译，以下均是未来验证计划，不能写成已通过。

1. **接续核对**：读根AGENTS、当前状态/规范、实际包内完整 `unity-validation.md`；核对本文hash、Host、管线/相机和当前Unity现场。保留已有工作区修改和用户验收现场，不重放历史建图/接线工具。
2. **资源基线**：核对两张纹理是否已有同内容副本；创建三套当前格式Profile，原值/override逐项核对，显式填入None/中性值；使用新GUID或经碰撞检查的来源映射，不替换现有资产身份。
3. **单章候选验证**：新增参与者，先在森林Host接入；显式通过Unity MCP请求编译，确认本轮编译/域重载完成后读Console，再进入短验证。验证实际VolumeStack中的Bloom、调色、Neutral和纹理，不以“组件存在”代替被输出相机消费。对照开/关截图，同时检查UI与Loading。
4. **三章正式接线**：单章链路成立后接入序章/山顶；再次按实际改动执行MCP刷新/编译门槛。章节间Profile必须是唯一激活的产品Volume；候选准备期间不可提前污染旧场景。
5. **有限回归**：三章各一个代表画面；一次正常章节切换、一次死亡原位恢复、一次暂停/返回、一次退出至菜单或结尾；一次准备取消/失败释放检查（可在新增生命周期测试中完成），以及同章邻房加载不叠加效果。只验证受影响行为，不重跑全图通关/暂缓房间的解法。
6. **视觉校准与用户验收**：建立同分辨率、相同构图/相近素材的原值与校准对照；记录每次校准差异。优先解决森林继承、Bloom范围、纹理污渍及暗角。若需启动老项目或旧构建补采参考，先确认可用版本和不升级旧工程的运行方式；本轮没有这类运行授权和截图证据。若使用历史截图，标注原版本和构图差异，不当作严格像素基准。
7. **交付现场**：人工入口前完成最新导入/主动编译/域重载/Console检查，再启动Play，交接后不继续修改会触发编译的资源。用户确认观感后才记为视觉验收完成；自动数值检查不能代签。

最低通过条件：三章Profile来源正确；山顶色差强度=0、序章Tone=None，森林/山顶Tone=Neutral；无样例配置错误继承；UI/遮幕正常；死亡不闪回；换章无叠加，退出无章节效果残留；无新增编译错误或运行异常。引用未缺失，未触碰原玩家手感、碰撞、能力、关卡几何、存档schema、蓝图和一跳加载契约。

可在相同场景/分辨率下进行一次有界的后处理开关性能对比，记录环境、CPU/GPU可用性和观测范围。不把既往编辑器低帧率问题重开，不做长期Profiler或全图性能扫描；若出现明确新增开销再决定是否扩大。Mobile/WebGL仅核对配置兼容，不声明已验收；Windows构建由用户另行授权后增量执行。

## 6. 改动边界与回退

实施预计修改/新增：3套Profile、2张纹理及meta；1个产品参与者脚本及meta；3个Host的参与者接线；必要的少量项目Editor接线/定向验证代码；本目录实施回执。当前WindwardFlow位于Assembly-CSharp，不预设新增asmdef；若实际编译依赖有差异，再按已有程序集边界处理。

初版不修改 FrameworkScene、PC/Mobile RPAsset、SampleSceneProfile、DefaultVolumeProfile、Renderer和TagManager。构建用FrameworkScene副本沿用原有底层接线，Profile随Host引用进入依赖；本轮不重写已交付构建/历史快照。

回退先只撤销3个Host新增参与者接线，保留原参与者顺序与全部身份；效果即回到原有样例状态。确认新资源已无引用后才可移除本次新增资产/脚本，不做仓库级reset/clean，不覆盖用户同期改动。不改存档，无数据迁移或回滚需求。

若出现需要通用框架接口的真实缺口，停止扩大本地补丁并读取实际Ember包的 `Documentation~/maintenance/unityfarm-change-routing.md`，另行交付框架需求；不在PackageCache热修。

## 7. 未决项与接续指令

设计交付时的关键决定项为是否接受A的“当前管线下视觉接近原版，允许校准参数”作为首版标准。2026-11-14后续接续：用户要求创建新对话，并带入“效果构成和章节观感接近原版，允许校准参数”；据此按方案A首版标准创建实施对话，不再重复询问同一方案选择。若后续用户要求原版逐像素/严格色彩一致，必须先具备可靠旧运行画面，再把Gamma与渲染兼容单列设计，不把A默认为能够满足严格一致。

以下是实施时待验证的技术项，不要求用户先替实现者作答：Bloom17的实际范围与原版差异；UI在现有堆栈的实际隔离；原项目运行参考的可用性；PC与移动档差异。新对话接续范围为本文方案A的项目资源、参与者、3处Host接线与必要的短时增量验证，保留菜单/结尾恢复原状态、场景会话所有权和已有玩法边界；不扩大为旧工程运行、全量/长时间测试、构建、升级、提交、推送或发布授权。

可粘贴到新对话（**只有用户发送并授权后才执行**）：

> 请按 `C:\Users\wuyu\My\Windward\docs\design\planning\post-processing-replication-20261114\README.md` 的方案A实施老项目三章后处理复刻。我接受保留当前Linear/URP17，用原值建立基线后有限校准，使效果构成和章节观感接近原版。先核对当前规则与文档假设，再实现3套Profile、2张纹理、项目参与者和3个Host接线，先验证一章的UI隔离与默认继承，再覆盖三章及必要的生命周期增量验证。保留既有玩家、关卡、存档和一跳加载行为；不升级框架/模板、不切Gamma、不重跑全图、不构建/提交/推送/发布。人工入口必须先主动MCP编译并确认域重载完成、Console无编译错误。把实际修改、校准差异、验证及未覆盖项写回本文链接的实施回执；旧项目补采运行若需要，再单独明确范围。

## 8. 本轮实际完成情况

已完成：旧工程正式三章Profile和场景引用核对；森林副本参数一致性核对；两张纹理GUID定位；当前Quality/URP/样例Volume/相机栈及场景参与者接口静态核对；保存设计和机器可读来源证据。

未执行：Unity MCP会话操作、编译、Play、截图、旧项目启动、迁移、性能测量、构建或发布。本文所有运行与视觉结果均为待验，不引用历史测试替代本轮验证。
