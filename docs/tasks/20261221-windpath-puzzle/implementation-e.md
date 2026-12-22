## AC2 原生拼接事务
WindwardRoomPuzzleAssembly 原本按投影接口吸附，允许锚点重合但相对槽号不同，且 Commit 仅改画布与连线。现 PairProblem 仅对 IsWindpathPilot 且双方均为单格的连接增加42×24、相同槽位、世界房框整边贴合检查，预览与提交复核共用。提交成功同步接入分量 authoredWorldOrigin 至真实房框左下角。真实房框、地形及场景须先由 AC1 完成，拖动画布不会搬场景。其他图沿用原逻辑。

puzzle.csx 按原图节点顺序，原生单块拖离断边，固定下一房再拖动已拼组吸附，每步 Calculate 与 Commit，组接入后再 ValidateJoin，核验 13 条双向边、全部 14 房世界原点与画布投影后保存。临时画布分行防止误吸附，最后回归 P1 画布原点。失败走 Undo，成功输出 evidence/b-puzzle.txt。仅静态 git diff --check 通过，Unity 编译、执行与现场证据由 AC1 统一负责。

E01 已将额外校验限定为双方均为 1×1，含长房的连接沿用既有配对校验，已通知 AC1 复编。
