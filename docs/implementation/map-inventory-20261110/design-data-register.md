# 设计JSON、候选与网页导出数据登记

2026-11-10，仅核对，不改数据、不回写、不发布。完整8份同名网页数据的路径/大小/SHA见 [web-data-copies.json](web-data-copies.json)。33份采用/批准记录及208个批准文件的路径和逐一SHA核对见 [adoption-record-details.json](adoption-record-details.json)，208项匹配、0项不匹配。批准记录里的pending状态保留原文，最终是否落盘仍串联后续实施记录，不能仅以旧pending判断未采用。

| 数据层 | 实际路径 | 与其他版本关系/用途 | 当前建议 |
|---|---|---|---|
| 冻结原导出 | `docs/Tools/RoomTerrainLab/web/rooms.json` | 老网页提取/素材指纹基线；不是当前Unity反向实时导出 | 保留，不重新导出覆盖 |
| 旧Sites源码静态副本 | `docs/Tools/RoomTerrainLab/public/studio/rooms.json` | 与web/rooms.json逐字节SHA相同 | 保留源码责任，不当地图删除目标 |
| 旧Sites构建副本 | `docs/Tools/RoomTerrainLab/dist/client/studio/rooms.json` | 与上两份SHA相同；有历史部署上下文 | 可再生成性另核，未纳入C2；C2只针对Miaoda/dist |
| 当前妙搭源码冻结库 | `docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/rooms.json` | 与三份旧库SHA相同，维持共同sourceFingerprint；不代表四套Unity地图 | 保留 |
| 旧Sites采用基准 | RoomTerrainLab的 `web/unity-baseline.json`、`public/studio/unity-baseline.json`、`dist/client/studio/unity-baseline.json` | 三份SHA相同（`fde8dc50ebcd47…`）；历史采用快照，不是当前妙搭基准 | 标历史、保留；不自动覆盖当前稿 |
| 当前妙搭采用基准 | `docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json` | SHA `680b62fae0bbdc…`；与下述UnityProgress逐字节相同，明显不同于旧Sites三份基准 | 当前网页维护源中的已采用快照；后续Unity修复未必已同步发布 |
| 项目采用进度 | `Assets/Game/Development/Windward/AdoptedArt20261105/UnityProgress.json` | 与当前妙搭unity-baseline一致，44,227,667字节；记录roomId/scene/patch/指纹，不是另一个可玩Scene | 保留，后续special-pair/neighbor修复证据优先于其中旧Scene哈希 |
| 逐房原采用状态 | `docs/implementation/evidence/*/accepted-draft-state.json` | 包含roomId、输入源指纹、当前Scene哈希/采用patch等，不同轮次职责不同 | 33份记录总表中逐份定位；不重放其他房旧patch |
| 已确认候选设计 | `docs/implementation/evidence/*/approval.json` 所引用的candidate-native/candidate-plan/changes/checks/预览和源脚本 | 当前208个批准文件与记录SHA相同；后续批量写回/运行修复可能使Unity当前Scene有合法差异 | 保留原批准件；不是当前运行状态的唯一真相 |
| 批量写回目标与回执 | `docs/implementation/evidence/batch-writeback-20261107/`、`.utmp/batch-writeback-20261107/` | 世界/本地坐标变换与Scene写入来源、冻结备份、保存重开证据；后来授权改动继续追加 | 保留，禁止为了整理再应用整房位移 |
| 未采用/被取代预览 | passability下standard-preview、buffer-preview、linked-solution、special-block、fixed-b等 | 否决、采用基础和后续E追加分别记录，见cleanup-plan的A2 | 逻辑归档，不删失败、原图或采用依据 |
| 来源提取JSON | `Migration/Mountain/source-manifest.json`、room-reconstruction-catalog、TilemapInstances、checkpoint/pickup等来源表 | Mountain原scene/Prefab/Tile/检查点/拾取的身份与坐标依据；不是可直接套用的新设计 | 保留，不以当前地图坐标覆盖来源 |
| 用户草稿/云端与浏览器备份 | `windward-terrain-draft/v1`协议、浏览器localStorage/IndexedDB、妙搭terrain_drafts、旧Sites云稿 | 不能仅从本机文件判定最新。此次未读取/枚举，也未清理或采用 | 待用户明确交付具体草稿，保留 |

这里的字节相同只是复制关系证据，不是删除授权。与源码/构建/线上发布责任不同的副本仍按各自职责保留。此表没有访问线上确认当前发布状态，发布历史以本地回执为依据。

图像层也分开：`OriginalRoomReferences20261109`是有来源的原静态复原图；RoomDefinition的 `_authoringScreenshot` 指向当前工作台卡片图；evidence下runtime截图、预览before/after和Profiler原始采样是验证证据。1958张RoomPreviews中95张被至少一份Room截图字段直接绑定，其余1863张列为待确认，不能据此认定可删除。
