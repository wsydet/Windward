# 02 /root/crestworld · 场景装配和静态自检
2026-12-21 Windward main 8df7aa24，详见 tools/02/design.md。MCP 锁定 Windward@b79fd5655be1b8df，guard 空，01 二批 MVID 20ef7f94-1e2b-4db5-8b5f-de98f343aaed 已加载。工作区原状与备份见 tools/02/status-before.txt 和 before.tar。仅改资源，未修改产品 C#。下列证据均位于 tools/02。
 
AC1 新建 Summit/Camera1x2 仅作版型，S7–10 正式内容、定义及四组预设，S6 右口及落岸门，Prologue/Graph.asset。camera、plan、build、s6、core+rooms+end、precheck 的 jsonl 对应每步。首次 Calculate 在 S7→S8 返回零接口，撤销整批，通过 board 修正 S8 图块左上位置 (11040,-270)，未改世界。join.jsonl 第二条结果四组 Calculate 各新增一对双向口，无移除，经 ValidateJoin、Commit。保留原 25 房 24 边，现 29 房 28 边。磁盘重读确认 Right/2↔Left/2、Right/2↔Left/5、Top/2↔Bottom/2、Right/2↔Left/2。S8 顶缝中心 (987,48)。
 
AC2 实装采用 FWGD。S7 白线 x14.5，S8 顶返程区 y43 以上，顶台恢复 y41.91。S9 完整单向木台高 2 登记 originalLandingSupports，生成层没有叠加木板。S10 正路走斜坡直接触旗，备用出口可以在旗前 x15–20 上跳至 8.5、11、13.5 高的旁路，越过 x24 且脚底高于 12，再右行 x39。注意旁路仅供测试和可选通行。
 
presets 普通 AssetDatabase.Refresh()，实际导入次数未知。validate、verify、config 的 jsonl 记录 77 能力状态，试跑图 29 房，S6–10 重新打开无缺失和外部场景引用，镜头范围匹配，默认及门口、11 个恢复点支撑通过，门口障碍零。receipts.jsonl 为五份白盒回执，runtime、handoff 留待独验后由 04 调用 delivery-receipts.csx。FrameworkScene 无脏，编辑态，Console errors.json 零错误，console.jsonl 既有菜单归属警告。未启动 Play，行为、回访与人工交接待 03/04。

## C03-02 · 02 R3 2026-12-22
tools/02/r3guard、r3before.tar、r3probe、r3fix、r3validate、r3verify、r3config、r3errors、r3receipts 记录。基线 9d34f16c-1f96-48af-b5a5-65fba302f120，guard 空。S8 入口定义及内容，原 GUID 未变，顶口索引、整身越界和边不变，Affected=0。入口到达点改为 (987,47.06)，登记单向支撑 HatchStep 高 46.15、宽 1.65、中心 x21，下一级从 44 降到 43.4。两侧各留 1.175 格下行空间。顶台 y41 → 43.4 → 46.15 → S9 y50。以实测长跳净升 4.216 计，第二跳脚底峰值约 47.63，不会过 48.02；末跳可达 50.38。S9 中央开盖后下方金踏板头顶约 47.915，可过下行 47.98。先居中再连做落稳后的独立长跳。
静态 29/28，77 状态，端口支撑及净空、跨场景引用、各检查点正常。普通刷新，未改产品代码。Console 零错误，FrameworkScene 编辑态干净。计划与白盒回执已追加。仍需 03 复验。末跳若短按使净升介于 1.87 至 3.85，原整身跨口可能在够不到木台时触发。建议 01 为 S8 顶口设置延后到脚底越过目标木台才进 S9 的判定，同时保留 S9 主动下穿；需核实触发器纵向覆盖。提示建议明确“居中长跳上金踏板，落稳再长跳”。
