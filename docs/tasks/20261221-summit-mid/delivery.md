# 04 人工入口交付
Windward@b79fd5655be1b8df，guard null。生产 API 在 S3–6 各追加 runtime 和 handoff 共8份，证据 docs/design/planning/windpath/summit-mid.md。路径见 tools/02/delivery-receipts.jsonl。
普通 AssetDatabase.Refresh 后等待自动编译结束，15:38:56 UTC 空闲。15:39:06.690 UTC 经 MCP 显式 RequestScriptCompilation，compilationFinished 15:39:11.916，beforeAssemblyReload 15:39:14.320。15:39:40 和 15:39:47 重读域内标记已清空，反射 Chain / FreshS4 / Devices 存在，NearInstruction 已移除，MVID 7e01af5a-c30d-4610-8e34-125f8edfeb30 未变，两次非编译、非更新、场景干净、Console error 0。导入次数未知。
FreshS4 全新隔离档 36d987dfb79c4cbaabe21c735f4d9166，Ready，windpath.s4，(759,2.890) 已落地 idle 零速，Chain=0，辅助开启。多个 GameView，已优先聚焦当前或最大窗口。键盘原生启用，动作设备 Keyboard，无模拟设备，方向零。倍率1，未暂停，GameView 聚焦，保持 Play，Console error 0。详见 tools/02/delivery-landing.jsonl 末条。未改产品代码或交付后资产。
