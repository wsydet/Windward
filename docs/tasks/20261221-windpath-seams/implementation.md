AC1 · Windward@b79fd5655be1b8df，guard 空，编辑态交独验。见 docs/design/planning/windpath/continuous-rooms.md。
普通 AssetDatabase.Refresh 后主动 RequestScriptCompilation，evidence/bcompile 与 bidle 记录加载 MVID 变化，非编译更新，Console 无错误，有菜单归属警告。实际导入次数未知。
install.csx 按原图写七景，bvalidate.txt 复开全14间检查。bwalk-192109399、192124422 空手往返，192135218 取4后贴边卡住，192316316 调整后取4一次、Cross两次，回 F1 (245.131,13.89)。随后抬高下沿避开预留区，最终运行交独验。F5 直走上层，FC 由 x15.6 落下走到 x30 再向左，FC x5.6 连跳返回。
已提供 receipts-seams.csx，独验收尾编辑态执行七间追加回执，尚待执行确认。

R3 修复 V02。先 install.csx 后 fix2.csx。F5 Bed 合并至 x5..27.11，删除 Stop，原断面不变。FD Step 单向 x4.5..8 顶6，与入口下方 Rung 合并，Entry 至 x6.4。未改右侧机关。普通 Refresh 复开记录 bfix2、breview2、bvalidate2，40 点通过，26 口无障碍，24 状态，Console 0 错误，停编辑态交验。待复测脚本 btestF5.csx 从 F5 x16 y4.89 出发，btestFD.csx 从 FD x5.6 y2.89 出发，未自行执行。

R4 V03。fix3.csx 让 F5 高台 Shelf 连续覆盖 x17..41 y8.82..9，Cross 下方保留实体 y2..8.82。普通 Refresh 后 bsweep3 复开14景比对同高 BoxCollider2D，bvalidate3 40点、26口、24状态通过。其他同高拼缝涉及保护边、机关墙顶和原平台，未复现同类卡脚，未扩大修改。复用指定隔离档 Launch，btest3.csx 停0.6秒后 D/A/D，bV03-194940420.csv 两次 x408.4804 速度均为10，反向 -10，y9.89，无切房。已停编辑态，Console 零错误。
