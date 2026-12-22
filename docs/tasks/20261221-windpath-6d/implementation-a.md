# AC2 试点进度与直达

已写入 WindpathPilot.cs、WindwardLevel.cs、WindwardFlowModule.cs。Windward/Windpath/P3 New 或 WindpathPilot.FreshP3()，定向验证可 LaunchP3(token)。通过 windpath.p3 唯一登记定位，临时复制 Level 与 Trial，使用房间 DefaultSpawn 和 RoomId.default，空槽确认后以真实 windpath.p2.flag 规则 Grant，沿用正式事务保存。P1 和确认重开仍从原配置开始。Continue 沿用原图恢复，使用单独 6D SessionState 键和 .utmp/windpath-pilot/<token>/WindpathPilot6D，保留 6C 和 Legacy。

13 使用已有 WindwardStickerPickup 及房间 BindContentSession。正式身份 prologue-sticker-13，同步提交 collectedPickupIds 与背包后隐藏，重绑从进度恢复。不改旧档与原目录。实体与独立目录由 AC1 负责。

已交 AC1 统一主动编译、等域重载、读 Console 及定向实走。此记录不声明 Unity 验收结果。

## R2 A01
AC1 报 FreshP3 的 Analyze 判 P1、P2 不可达。原分析默认只带白名单，缺少事件。修正 WindwardFlowModule、WindwardLevel、WindwardRoomTrial 和 WindwardRoomAbilityRoute，预先生成 P2 Grant 并 BindRoute，临时试点 Trial 将同一进度的副本传给 Analyze，空槽确认后沿用原进度和 runId。原入口 seed 为空，保留原分析与全图可达检查。已交 AC1 复编实测。
