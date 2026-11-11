# FirstStep右下坠落危险补齐（2026-11-03）

用户指出右下空区漏设边缘危险，授权补齐。按前四关已采用规则在FirstStep房框最底1行设置原生坠落死亡触发：世界X[-21,21]、Y[-9,-8]；网页[0,23,42,1]。覆盖右下空区，不改变原20格荆棘/6段伤害、地形、机关、平台、出生/恢复/接口。克隆现有原生EntityContactTrap参数，独立stableId，使用Box触发且不产生实体墙。向网页death-zones登记并更新Unity副本，保持只在页面内临时编辑。不改C#/asmdef，不进行Play或章节联调。

写前核对当前(14)已采用Scene SHA，备份.utmp/firststep-fall-20261103，检查正确空闲Unity实例和windward-create-room官方guard。写后保存重开、检查触发范围/原伤害参数/安全点，MCP刷新Console及追加回执。

已保存重开：新增对象2135179051，原有所有对象/组件语义不变，仅新增触发。原6段荆棘保持；右下底行触发、底行上方不触发，默认出生/检查点/接口到达点不在新死亡区。目录与本机Unity副本已同步，网页继续透明显示并允许底部整数行高度调整；当前Scene SHA已更新。验证证据evidence/firststep-14-writeback-20261103/fall-bottom-reopened.json。
