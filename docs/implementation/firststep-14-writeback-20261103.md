# FirstStep 用户(14).json逐房写回（2026-11-03）

范围仅FirstStep（wwr-forest-0af5b60b7abb823f）。序章四关patch与本机已采用副本一致，其余房间为自动校准，不采用。冻结来源指纹1e32deb4913f315a58b1c8043ca1c4b327e272187d97b5f1311fef668e2bbbd1匹配；Unity当前Scene SHA与上次(13)已采用回执匹配。沿用windward-create-room、Unity MCP技能和官方guard，保护FrameworkScene干净现场。

本次框[-21,-9,42,24]保持。12花朵误置主体层，仅改归装饰层保留像素位置；实体主体356格（345规则格、11手工木块），碰撞旧稿缺71/多74格，按可见主体同步。20荆棘格精确并集为6段，保留已有4危险对象/身份/伤害参数，另外2段克隆原生行为并独立stableId。两格原生平台保留Tile/cell/spawn/Effector和Box参数，按实际可见板顶校准。whiteFrame=false，不恢复旧白墙；清理本关旧生成保护边及旧WebDecor再按新稿装饰重建。框外木质单格保留，不裁切用户暂存内容。

保留原生玩法/机关、roomId/Scene GUID、真实能力装配、检查点与奖励。出生/恢复落脚依新地形检查净空/危险和支撑；检查点触发对象不随恢复位置自动搬动。Right/1仍与BrokenRoad Left/2双向配对（x21,Y[0,7]），不改邻房和图连接。D→森林原章节转场保持，森林首关联调另行按用户要求开展，当前不擅自启动Play或采用正式路线/存档。

写前备份：.utmp/firststep-14-20261103/before。写后保存重开，对可见Sprite/矩形、实体占用、危险区覆盖、单向平台、出生/检查点/接口逐项核对，MCP刷新并读取Console，再更新逐房回执与网页Unity副本。无C#/asmdef修改，不涉及新编译。

完成：保存重开核对896个可见矩形、345规则主体+11手工木块、356实体格；房框1008个格中心实体/荆棘实际Collider覆盖分别核对，无错误。20荆棘格/6段伤害，旧4段身份/参数保持，另2段独立ID。两原生平台Box原低0.5格，已对齐可见板顶Y=-2，Effector和Box参数保持。默认出生(16.25,0.91)和两检查点恢复(16.25,0.91)/(-16.5,-3.09)不变，净空/危险/支撑检查通过；Right/1→BrokenRoad Left/2接口仍无阻挡且有支撑。旧WebDecor与所有本关生成保护墙删除，原玩法对象/机关行为保留（reopened报告的originalIdentitiesPreserved=82为写前扫描总数，含允许删除的生成对象，不代表82个全保留）。33个Scene范围哈希只有FirstStep变更，前四关和其他房间不变。

网页本机副本已加入FirstStep（local-progress/FirstStep.json及既有合并文件prologue-current.json，现在含5关），逐项materialize后896可见矩形与Unity保存计划完全匹配。原四关副本完全保持。冻结rooms.json不重导出，原Chrome/缓存/备份/8794保持，仅内存编辑。没有发布线上，没有改C#/asmdef，没有启动Play/章节联调或主仓库提交推送。

最终MCP资源刷新idle；Console错误/警告0，FrameworkScene干净，未Play、非编译/更新。独立IAB成功回读FirstStep 1×1，网页error0；截图evidence/firststep-14-writeback-20261103/web-unity-readback.png。制作回执：docs/implementation/room-production/wwr-forest-0af5b60b7abb823f/20261102T1721520911811Z-handoff.json。本轮完成静态核对，完整玩法与D→森林章节转场仍待联调。
