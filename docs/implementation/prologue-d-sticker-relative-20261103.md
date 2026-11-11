# PrologueD贴纸相对原地形位置修正

用户澄清：按网页左图贴纸相对地形的位置，放回右图平台下凹槽。旧绝对坐标(131,6.75)不适用。619个复制原地形项共同网页位移(-0.5,+5.625)，与贴纸下方地面匹配；左图贴纸矩形[30,9.875,2,2]，目标[29.5,15.5,2,2]。相对底层地表保留0.5格间距；Unity目标中心(134.5,-5.5,0)，房框[104,-13,42,24]。

范围仅D原有拾取对象Transform、候选拾取目录位置、预览及本机读取副本。保持唯一PickupId/type13/原组件、D地形机关/死亡区/出入口和A/B/C不动；正式奖励目录不改。备份在.utmp/prologue-d-sticker-relative-20261103。沿用windward-create-room和Unity MCP技能、官方guard；保存重开核对、MCP刷新与Console，随后更新逐房回执。不修改C#/asmdef，不跑路线。

已完成：Unity保存重开中心(134.5,-5.5,0)一致；Scene语义差异严格仅原贴纸Transform位置，其他文档/组件/地形完全一致；正式目录SHA不变，A/B/C当前Scene SHA不变。候选目录同步。本机四关及D单房副本已更新，未重导出rooms.json、未读写浏览器缓存。新预览：wwr-prologue-51717eda4b6b2efa 10.png。证据：evidence/prologue-feedback-20261103/d-sticker-relative.json。

最终MCP资源刷新idle，Console无错误/警告；FrameworkScene clean、非Play、非编译/更新。独立网页回读确认贴纸在相同凹槽相对位置，截图evidence/prologue-feedback-20261103/d-sticker-relative-web.png。追加正式制作回执：room-production/wwr-prologue-51717eda4b6b2efa/20261102T1700499509269Z-handoff.json。未修改C#或运行长测。
