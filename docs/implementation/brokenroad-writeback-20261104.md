> 本轮关于四处视觉整理的结果已被用户退回；以[后续美术修正回执](brokenroad-art-20261104.md)及其当前采用SHA为准。下文保留当时执行记录。

# BrokenRoad 逐房写回与网页修正（2026-11-04）

本轮采用用户 Desktop/Windward-地形草稿-2026-11-03.json 中的 BrokenRoad（wwr-forest-c91a320f94ea770a），不采用其中其他房间。来源指纹 a7fac6179550af1ca67b83f6ea824b4a248c76e72750233eb76d16a3b00608c9 匹配冻结目录；原 Scene、Room、Graph、Review Config、用户 JSON 和原生对象快照保存在 .utmp/brokenroad-20261104。Unity 为唯一认可基准，网页云端保存仍是待审编辑稿。

本关保持 Scene GUID 2a6319ed18d9476d9be63b37417ba648、房间身份、能力装配、两个检查点、唯一贴纸和原机关引用。房形采用 1×1，世界框 [21,-2,42,24]。主体为302格，专属实体 Tilemap 同步302格；清除16个旧 RetainedPhysics、18个 RetainedVisual 和旧工具保护边/踏板，未生成白墙。左侧入口上缘两处突出格与12格截断背景作局部整理；顶部开口附近31格取消旧边角保留规则，按当前邻域更新。

Left/2 为双向7格，世界 x=21、Y=[0,7]，继续与 FirstStep Right/1 配对，未改 FirstStep Scene。Top/0 显式v7，世界Y=22、X=[24,28]，宽4格；旧通往 JumpMushroom Bottom/0 的8格连接移入 applied.json 的 pendingConnections，待下一关逐房调整后配对，不强接旧口。

底部原生 EntityContactTrap 1412985219 移至世界 [21,-2,42,1]，保留原伤害、阵营、间隔和稳定身份。三个原生 CollapsingPlatform2D 整体按交付位置移动，实体、站立/恢复探头、原图和行为引用保持；两原生单向平台沿X和Y与目标格对齐，Effector 和 usedByEffector 保持。出生/恢复点依据当前地面校正，默认出生(26,14.91)。

经 MCP 保存重开：302个主体格无缺失碰撞，可见位置误差0；规则图使用原纹理和UV，与网页结果一致（Ember会生成归一化渲染Sprite，不能用运行时Sprite GUID或rect直接比较）。3个消失平台、2个原生单向平台、贴纸和死亡机关关键组件参数保留。其余32个候选 Scene 哈希不变。更新本关图卡预览和连接图排版。未Play、未运行全量/长测试、未修改Unity C#/asmdef、未提交推送Unity主仓库。Console有先前MCP启动连接错误，连接已恢复；不能描述为空Console。

网页修改：未标几何版本的上下口按中央4格显示，并导出 resolvedPorts；死亡区支持位置/宽高和底部一行复位；增加背景素材入口，背景放置无碰撞；主体冲突检测不再受隐藏物理格阻挡。按用户本轮补充，实体碰撞层锁定，不能单独选取、拖动或复制，主体变化后自动重建关联碰撞；原生平台、机关和危险独立维护。现有浏览器缓存、草稿与云端历史未清理。

验证范围：16项定向Node检查覆盖接口、危险范围、碰撞锁定/同步、主体重叠和机关分离；妙搭项目原生 precommit 检查及构建。妙搭最终发布 7703987272593198111 已 finished，实际提交73500c05cf8b7d6031d8c720af5db6c51376e5d1，作者wuyu。线上正常读取六关Unity副本 unity-e16a727f4b8ec3fafa75，实体碰撞编辑控件 disabled；本关背景面板36种素材可选，危险区X/Y/宽/高可编辑。本机定向UI应用危险矩形并撤销通过。首轮线上检查发现背景标题控件缺失，已补齐并重新发布、回读通过，未改变Unity/云端草稿。

证据：docs/implementation/evidence/brokenroad-writeback-20261104；当前采用状态 accepted-draft-state.json，网页读取副本 unity-current-brokenroad.json。
