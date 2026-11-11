# 删除C/D错误写入的白盒边墙

用户明确纠正：Unity里不应有这些白块。此前将网页whiteFrame=true解释为Unity实体保护墙有误。本轮删除C/D所有生成Wall（含停用旧版本）及空Container，连同Renderer/Collider，不以换皮或隐藏预览代替。C删除8墙，D删除11墙（含5旧停用墙），各删除1空Container。无外部有效引用；备份.utmp/remove-cd-whitebox-20261102/before。

保存重开确认Wall=0、默认出生按完整玩家形状检查Safe。语义核对原Tile格位/样式/矩阵/颜色、原生机关、检查点/奖励/能力与Portal不变；只有生成墙GO/组件及父子/SceneRoots引用删除。Scene GUID、roomId、图连接保持。C/D adopted-current SHA及图卡静态预览已更新，旧回执保留历史。MCP刷新完成，Console error0。无C#/asmdef修改，无Play；原FrameworkScene干净现场保留。

后续写回不再据whiteFrame字段自动生成Unity白块或额外实体墙，不恢复本轮删除内容。保留原游戏已有地形、危险与机关的真实碰撞。用户原JSON/浏览器草稿不改，其他未交付候选不批量修改。
