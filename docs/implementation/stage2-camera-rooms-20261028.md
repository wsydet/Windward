# 第二阶段：原三关镜头小关盘点与相邻内容预检

接续更新：[第二轮记录](stage2-camera-rooms-r2-20261028.md)已补A/B原危险区和两份可维护制作描述，并扩展到668源根归属审计。以下保持首轮时点；“缺危险区”“未有描述资产”等内容不覆盖第二轮实际增量，正式单关/组合仍未通过。

2026-10-28，范围E05-R1—R4、W19—W21。接续[主工作文档](stage2-0243-acceptance-20261028.md)和[既有技术收尾](../archive/stages/stage2-0243-followup-20261028.md)。**本轮完成了三关源现场盘点、候选身份/源映射、序章相邻实际切镜和两份内容存储草稿的增量验证；没有完成三关小关重现，E05-R2正式样板未通过，E05-R3未展开，E05-R4未验收。阶段2不签收，阶段3不启动。**

本轮未修改业务C#、包、部署身份、模板快照、正式路线或存档schema，未提交、推送或发布。Tools下的`.cs.txt`是经MCP显式执行的验收方法体，不是Assets中部署的运行代码。沿用B03、迁移后包字体源保护和本地正常退出修正的明确通过范围；历史原生AV独立开放，没有扩大引擎调查。

## 现场、规范与证据入口

已读AGENTS及当前缓存正式验证规范/术语、platformer-2d术语、人工交接编译门槛、三阶段顺序、本地方案1.3、框架需求、C12/D13/D14、levels-and-flow，以及四项适用制作skill和安装版API/样例。base无独立glossary文件。目标为唯一`Windward@14c64878d656e2e5`，实时projectRoot核对为本工程，Unity6000.5.4f1；Ember0.24.3，活动模板platformer-2d0.13.0，未升级或重部署。

证据根：[stage2-camera-rooms-20261028](evidence/stage2-camera-rooms-20261028/)。初始Git状态与8335文件SHA256在`.utmp/stage2-camera-rooms-20261028/`。原始现场导出[压缩JSON](evidence/stage2-camera-rooms-20261028/live-source-inventory.json.gz)可用gzip解压；包括实际Tile引用、单元格、颜色/矩阵、Grid/Anchor、碰撞、稳定GlobalObjectId及序列化引用，仅是再生成的审计证据，不是第二套可写地图格式。

## E05-R1：源盘点、身份与边界

| 章节 | 实际触发对象 | 启用且不同CameraKey的候选 | 其中跟随段 | Tilemap | 非空单元格 | 旧检查点 |
| --- | --- | --- | --- | --- | --- | --- |
| 序章 | 4 | 4 | 0 | 40 | 3071 | 4 |
| 森林 | 20 | 18 | 2 | 194 | 37229 | 26 |
| 山顶 | 10 | 10 | 0 | 100 | 11168 | 10 |

**32是本轮源镜头候选身份数，不是验收完成的小关总数，也没有生成32份场景。** 两个森林禁用触发器分别指向Mushroom Forest和Crossroad已登记跟随相机，保留为来源别名，不另算关。同段平移、混合动画、重新选择和返回均不生成身份。当前源目录与实际组件对照未发现某旧命名块同时有多个启用的独立CameraKey；这不能代替全路线观察，也不能据此锁死最终数量。33个源分组（含森林根Grid）全部留在映射中，根Grid不强行归入某个镜头。

逐段登记见[可读清单](evidence/stage2-camera-rooms-20261028/segment-register.md)、[完整候选描述](evidence/stage2-camera-rooms-20261028/segment-candidates.json)、[旧块→镜头候选](evidence/stage2-camera-rooms-20261028/old-block-segment-mapping.json)。预留roomId=`wwr-<chapter>-SHA256(sourceCameraKey)前16位`，不含编排序号；源cameraKey、trigger SourceId、场景GUID、旧块名称及源文件/对象均保留。尚未成为运行时小关注册真相。

边界核对结果：29个Tilemap有单元格原点落入多个镜头触发区，184个有原点落在所有触发区之外。这个统计使用原点与检测AABB的关系，**不是格子完整轮廓、碰撞裁切结果或内容归属判定**。检测框、镜头视口、检查点框和可玩边界分别记录；未定可玩边界保持null。地图不按框擦除、重铺或规整。

源数据见[逐地图归属待核表](evidence/stage2-camera-rooms-20261028/map-ownership-review.json)、[315条宿主或未定引用关系](evidence/stage2-camera-rooms-20261028/cross-content-references.json)。334/334实际地图已对到源地图包，33个秘密墙视觉层通过原secret-wall→associatedTilemapId关系回溯；单元格数与源包逐项一致。这是来源完整性检查，不是内容已归属或几何行为全通过。315包含宿主自身引用，不等于315条已确认跨小关引用；源名启发式尚不能判定的归属保持未定。列出玩家生命/载具表、世界恢复表、区域追踪、rooms/owner、背景/BGM等应归宿主的关系，不复制全局对象。空间相邻仅写入[待核对候选对](evidence/stage2-camera-rooms-20261028/spatial-review-pairs.json)，没有从距离或目录顺序造一条主路线。

兼容方面：[旧身份映射](evidence/stage2-camera-rooms-20261028/legacy-identity-mapping.json)覆盖40检查点、11拾取，保留旧章节LevelId、检查点ID、拾取ID和恢复坐标；[章节描述](evidence/stage2-camera-rooms-20261028/chapter-source-mapping.json)保留入口、原Next及Scheme。按恢复点/拾取参考点列可能镜头，不把接触关系当最终归属。尚未实现磁盘迁移、含数据旧槽恢复或跨场景检查点兼容，未换号、清档或改schema。

## 序章相邻段的实际运行证据

选择原序章已相邻的两个镜头：

| 标记 | 预留稳定roomId | 旧块／来源镜头 |
| --- | --- | --- |
| A | `wwr-prologue-e918f1e550fd598f` | `prologue/690271518`；`prologue/690271518/6271823671405316777/camera-6001296953506686644` |
| B | `wwr-prologue-80db955d83d136f9` | `prologue/15945071`；`prologue/15945071/6271823671405316777/camera-6001296953506686644` |

由`EmberLevelTrialSession.Start`的正式Position入口从(17,-2.35)进入**未拆分的原序章**，预检0诊断，零初速和原Scheme；不是进入后传送。观察器只通过独立InputSystem Keyboard发D/Space/A，不额外Tick、改速度或挪玩家。正式适配器在Init前创建全新绝对隔离根：有效记录为`Library/PlayerFormalAcceptance/bb455e0bb74c4faa960526db0789d482`；前一次证据导出失败的会话使用`06a57f431ff043bd88aa617769bb8b66`，没有复用旧回执存储。

纯行走在x=19.4800072被台阶挡住，9秒超时，保留[失败轨迹](evidence/stage2-camera-rooms-20261028/probe-attempt2-walk-blocked.json)。随后从同次现场使用普通跳跃+右移，进入B、等混合结束，再左移返回A并等混合结束；[有效轨迹](evidence/stage2-camera-rooms-20261028/source-boundary-probe.json)224条、failure=null、phase=done。两个方向切换首次观测分别在x=20.5439968、19.72399；是离散帧观测值，不当成精确几何边界。全程玩家组件身份一致，玩家数1，MusicStarts=1，返回复用A镜头。

A的触发区x∈[-19.25,19.25]，B为[20.75,59.25]。空带内镜头取决于此前选择和玩家碰撞体进入，因此不能按中心线唯一分割可玩空间。行走失败时检查点已变为B的原ID，而Current仍为A：**镜头小关与检查点归属不能按旧块一一硬绑**。该实际观察已作为A/B挑战和恢复依据追加候选描述。

这仅验证原整关的一组A↔B输入/切镜，不是独立场景组合通过，也未覆盖森林/山顶全路线、所有支路回环、死亡或加载继续。

## E05-R2：两份内容存储草稿及正式阻断

| 内容草稿 | 场景GUID | 当前内容／身份 |
| --- | --- | --- |
| [PrologueA_ContentDraft.unity](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028/PrologueA_ContentDraft.unity) | `5fd47b09db5d9254cb54a0d8e1081fef` | A源块的9份原地图、秘密墙Prefab及旧检查点；预留A身份关联在候选描述中 |
| [PrologueB_ContentDraft.unity](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028/PrologueB_ContentDraft.unity) | `19f721aa3fd11e24eae4958226f3b66a` | B源块的9份原地图、原生成支撑体、秘密墙Prefab及旧检查点；预留B身份关联在候选描述中 |

用AssetDatabase.CopyAsset生成两份独立候选，在候选中保留明确来源的完整根对象；未按视口裁单元格、未改源场景、未重跑FormalAssembly。两份各10个Tilemap（含秘密墙空视觉层）。它们是**不完整的存储预检片段，不是最终房间内容归属方案**：缺宿主、镜头绑定、无明确旧块归属的危险区、背景、区域、出口等；未登记WindwardLevel资产、工作台可试玩目录或发行场景。不能直接按Play验收。

已实际验证保存/关闭/重开；20地图的Tile/GUID、格子、颜色、矩阵/flags、世界/局部姿态、Grid/Anchor、排序及检查的Collider配置指纹一致。秘密墙Prefab仍连原源；[草稿清单](evidence/stage2-camera-rooms-20261028/content-drafts.json)、[最终全地图复核](evidence/stage2-camera-rooms-20261028/drafts-final-map-check.json)。指纹没有覆盖Collider的全部内部字段或运行时碰撞几何，不能据此宣称全量碰撞行为已通过。

应用已读`ember-level-add-terrain`技能，执行闸门为空；对A实体层原格[-20,-12,0]通过公开Paint(erase)执行擦除、Undo、Redo，保存重开确认擦除持久化，再恢复原Tile、颜色、矩阵及flags。最终重开恢复正确，B及原正式序章字节不变；20地图再次与制作初始指纹全部一致。见[独立编辑回执](evidence/stage2-camera-rooms-20261028/content-edit-isolation.json)。没有将原地形转换成规则Tile，也没有新增/更新地形素材，故不把此增量称为重跑W18整套技能新增/更新验收。

正式Validate均返回`windward.scope`、`windward.participant`，未降低校验或复制玩家补齐。单宿主引用跨场景参与者的实际最小复现返回Faulted。详细安装版契约、负例和最小需求见[框架组合缺口](../design/editor/framework-camera-room-composition-gap-20261028.md)。当前只证实这条路径被拒绝，不推断Unity Additive不能实现。**样板正式单关试玩、相邻组合、停止恢复和构建均未通过；按先样板后覆盖顺序，本轮不继续全三关批量拆分。**

## 难度与编排

逐镜头候选已有独立challengeEvidence，收录实际源机关及恢复点；A/B另有普通跳跃、连续输入和检查点跨镜头的运行依据。等级刻度、grade、requiredActions、连续操作和失败代价中尚未审定的字段明确保留null。源机关在检测框内的参考点只是取证线索，不代表必经路线或难度评级。

没有按名称、序号或Tile数量评级。D14等级选择尚未成为当前阻断点，本轮不要求用户提前决定；依赖其验收时再集中询问。未制作X，未调整A→X→B，未证明其他小关内容与连接在插入后保持。因此E05-R4/W20不通过。

## 实际E/W状态

| 项目 | 本轮实际状态 | 剩余 |
| --- | --- | --- |
| E05-R1 | 部分完成：三关实时源盘点、候选身份/源映射、依赖待核表、A↔B原路线观察和契约负例已落盘 | 完整有效路线/支路回环、可玩边界及内容归属尚未闭合，最终数量未定 |
| E05-R2 | 部分实施：两内容草稿的独立编辑和保存重开通过；正式Validate/跨场景宿主预检失败 | 合法宿主组合契约、完整相邻小关内容及正式单关/组合/恢复/构建 |
| E05-R3 | 未实施 | 等样板正式通过后逐小关覆盖原三关，不能把334地图盘点算重现完成 |
| E05-R4 | 仅收集逐候选原始挑战依据，未验收 | D14、完整逐小关标注、X及A→X→B全部待做 |
| W19 | 部分存储预检，不通过 | 全覆盖编辑/试玩及源内容对照未完成 |
| W20 | 未实施，不通过 | 未评级、未插X、无新组合构建 |
| W21 | 原整关A↔B定向观察通过；独立组合未通过 | 跨小关连续机制、死亡/继续/隔离保存/兼容与唯一所有权尚未验证 |

## 编译、失败和保护

本轮经MCP显式请求脚本编译，compilationFinished=`2026-10-28T08:40:10.9792097Z`，随后状态资源确认域重载，非编译/更新、scriptCompilationFailed=false；运行MVID仍为既有`38179f44-1267-480d-937e-51a24cf120c9`，编辑程序集MVID=`5289db51-c538-430a-aab4-6c057728994c`，没有改业务脚本。之后才启动源关自动探针；场景草稿通过MCP资产刷新。见[编译回执](evidence/stage2-camera-rooms-20261028/compiled-before-source-probe.json)。

编译Console再次记录既有6个包内空Editor asmdef诊断，未修改缓存或假称不存在；[原始Console](evidence/stage2-camera-rooms-20261028/console-compile.json)。本轮不交付人工Play现场或宣称全程零错误。动态验收方法体出现过GetInstanceID过时、lambda局部名、BoundsInt枚举的CodeDOM编译拒绝，均在执行前修正，不是业务程序集编译失败。最初一次观察导出因Vector2.normalized自引用失败，回执[保留](evidence/stage2-camera-rooms-20261028/probe-attempt1-failure.json)，没有冒充有效轨迹。最初两临时普通场景预检因未保存的Untitled阻止第二个场景创建；已确认并关闭本次空场景，改用finally清理的PreviewScene复现，未保存源现场。

保护核对：8335项起始文件中8333项字节保持，正式三关及GUID、Scheme、代码、Grid/Anchor/碰撞/Prefab、包manifest/lock、模板快照、BuildSettings保持。新增资产只有候选目录meta、两个场景及其meta。[保护结果](evidence/stage2-camera-rooms-20261028/protected-files-final.json)同时保留两份**项目自有可写字体**字节变化：DefaultLightSans与EmberGenerated钉钉SDF；本轮代码未编辑这些文件，变化发生在Unity试运行/资源处理期间，没有起始字节副本供安全逐字节恢复，未用Git回退覆盖旧本地内容，也未把变化藏入“全部保持”。最终两者及子资源dirty=false。来源包34文件与上一轮迁移后保护基线全部一致，四源字体/Atlas/材质dirty均false，见[字节比较](evidence/stage2-camera-rooms-20261028/font-baseline-comparison.json)、[dirty](evidence/stage2-camera-rooms-20261028/font-dirty-final.json)。不把此比较称为安装原始字节检查，也不重做字体迁移。

真实存储与此前既有空writer-lock基线一致；没有填充旧档夹具，不宣称旧进度迁移通过。[存储比较](evidence/stage2-camera-rooms-20261028/real-store-comparison.json)。本轮没有新Player构建；旧构建/正常退出证据沿原范围保留，新房间组合构建尚无合法入口，未覆盖或冒用旧产物。

## 人工复核和接续

1. 编辑模式下打开两份ContentDraft场景之一，选择各源命名Grid/Tiles、原检查点或秘密墙Prefab进行来源核对；地图保持世界坐标，source→draft位移为零。可使用工作台/原生Tile工具编辑，普通制作仍遵守保存与编译规则。**这不是可试玩入口，不直接按Play或为消除报错复制宿主。**
2. 可读镜头登记与JSON能定位预留roomId、原章节/旧块/实际cameraKey、检测框、检查点和原始挑战依据；空字段仍是待核对项。原A↔B源观察重放入口为工作台prologue的Position(17,-2.35)，在满足当前编译门槛后使用D+普通跳跃越过台阶、等待切镜、A返回；记录的是原整关，不能作为小关组合验收。
3. 先按组合缺口文档取得正式宿主/内容流程及绑定接口，再完成A/B完整内容归属和正式单关/组合/死亡/检查点继续/隔离保存。样板通过后才推进E05-R3；在E05-R4依赖时集中确认D14，制作已有机制X并验证A→X→B及新构建。
4. 保持原LevelId/检查点/拾取的兼容映射和支路回返；不接入正式路线，不启用或复制Streaming通用系统。不因本记录自动升级/部署；E06/W12、新跳跃、新机关、NPC与支线保持未实施。

最终现场恢复到原B02Candidate、非Play；未留人工会话。最终状态/Console和证据索引见本轮证据目录，旧失败与历史回执均保留。
