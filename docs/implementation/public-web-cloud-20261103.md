# 公开网页与 Unity 唯一基准（2026-11-03）

用户明确调整流程：不再维护本机网址；更新原公开免登录站点，在网页保存编辑数据；用户交付 JSON 后才逐房写回 Unity，Unity 是唯一认可版本；再通过对话手动同步 Unity 版本到网页。此次授权覆盖发布五关已采用副本，不能把其他房间的网格校准当作全部采用。

站点继续使用 project_id `appgprj_6ae7f30645188191957213de15e8d878`，公开网址 https://windward-room-terrain-lab.zhhjay888.chatgpt.site ，access_mode=public 未变。第16版源提交 `96c865075e7f20aaf9f5e33a138375511e727cac`，仅为独立网页仓库，未提交或推送 Unity 主仓库。正式部署结果另记同目录 evidence/public-web-cloud-20261103/site-release.json。

## 数据与权限

已发布基准 `docs/Tools/RoomTerrainLab/web/unity-baseline.json`，snapshotId=`unity-1246a005ad05c84adc7b`，包含 PrologueA/B/C/D 和 FirstStep 五关。每关 `unitySceneSha256Current` 与当前磁盘 Scene 文件逐项匹配；原版身份、来源指纹、已采用布局及机制绑定保留。其余关卡仍按冻结素材与自动校准显示，不因此获得写回授权。

网页首页载入发布基准。点击“保存云端草稿”将编辑结果存到站点 R2 `BUCKET`，首次生成独立 UUID 草稿链接，后续编辑延迟1.5秒自动续存；“草稿链接”可复制到另一台电脑继续，“另存新草稿”创建独立分支。草稿始终为 `draft-not-applied-to-unity`。不使用 localStorage/IndexedDB，不读取或清理旧缓存。需要保存链接；不带 draft 参数打开首页仍从 Unity 基准开始。

云端 API 只保存草稿，不提供列出所有草稿、删除、改 Unity 基准或访问本机 Unity 的接口。持有具体草稿链接的人可以编辑该草稿，但不会更改发布基准或 Unity。R2 使用 HTTP ETag 条件写入拒绝过期覆盖；冲突时保留当前编辑，要求导出或另存新草稿。只有通过对话核对并发布的基准才更新。旧基准的草稿继续保留编辑及原 snapshotId，提示写回时核对最新回执，不自动当作已合并。

## 本轮同步范围

包含最近本机改动：42×24房框与单一相机视野、框外编辑、图层隔离、规则地形与内部黑块/装饰整件、独立荆棘层与底行透明死亡区、贴纸编辑、D→森林单向章节出口、整房恢复/复制、上下五段8格内居中4格出入口、BrokenRoad三个原生消失平台整体移动。Unity 中现有 v0—6 端口不自动迁移为 v7；旧平台行为与唯一身份仍须逐房写回核对。

网页源码从旧 dist 保留到 web，冻结 rooms.json 字节一致，未运行旧导出器。dist 现在是 Vinext/Worker 的生成产物，public/studio 为构建复制物；编辑必须改 web。R2 API 在 worker/draft-api.mjs，入口 worker/index.ts 保留 Sites starter 的绑定处理。无 Unity C#/asmdef、Scene 或原生资产改动。

## 保护与验证

完整原 dist、旧本机五关副本和配置备份于 `.utmp/public-site-20261103-before/`，旧目录另保留在其 retired-dist 下。发布产物未包含 local-progress、浏览器数据、服务日志或缓存。仅发布本次明确授权的五关基准。已移除本机计划任务并结束残留旧 host；Start-Lab.cmd 仅打开公开网址。临时预览结束后停止，不恢复本机常驻服务。

13项直接相关 Node 检查通过（云端保存与新客户端回读、独立草稿、并发冲突、来源验证、上下4格、原生机关绑定、恢复复制、内部黑块），生产构建通过。独立 IAB 实际载入五关基准及33关库，BrokenRoad机关页显示三个平台，浏览器 error0，截图 preview.png。Wrangler 本机预览虽启动但HTTP请求超时，未伪称完成本地真实R2联调；改用静态页面核对UI，API通过单元测试，线上部署及可达性另记实际证据。无 Unity Play/长测试/最终统一验收。

后续同步：先明确用户交付房间、核对冻结指纹与当前采用 SHA、备份，再写回 Unity 并保存重开核对；更新对应房间副本和 snapshotId 后，按用户指令发布网页。不能让网页草稿或任意访客请求直接覆盖 Unity 基准。森林首关与D章节转场联调、全部房间完成后的原项目后处理复刻仍为后置工作。
