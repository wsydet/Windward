# 新关静态地板与能力门禁接线

第二轮启动失败发生在实际输入前，完整状态堆栈见`startup-r2-error.txt`；Console先报告“能力出口缺少可验证的实体碰撞层，拒绝无实体门禁运行”，随后玩家会话观察者报NullReference，最后入口基线缺失导致提交失败。失败时未绕过门禁或创建假基线。

复现：本批新关使用静态Box/Polygon实体地板，视觉TilemapCollider关闭；进入带Profile且有连接的关卡。WindwardRoomChapterParticipant.CreateAbilityGates原实现只在启用TilemapCollider中查找与玩家可碰撞的层，没有考虑已存在的静态Box地形。它保护性停止玩家，因此后续Player入口Snapshot已经不存在；不能把后者误判为保存ID损坏。

项目侧最小修订：同场景中选择已启用且active的非Trigger Collider2D，要求无刚体或Static刚体，并保持玩家层碰撞矩阵检查。仍无有效静态地形时保留原拒绝运行；不选动态载具或危险触发器，也不兜底手填层。资格、解锁与出口开关条件未修改。

修订位于Windward项目源码，修改前快照为`.utmp/forest-flag-path-20261031/before-gate-static-floor.cs`。没有修改PackageCache、通用Player/Motor、手感、体积、存档或旧场景。此为消费项目门禁接线缺口，不作为框架接口缺陷上报。

测试驱动同时补充启动自行失败后的失败回执/清理分支；第二轮首次因原驱动缺该分支而由只调用测试器Finish的诊断收束，原错误及无输入事实保留。最新源码须编译并复跑；本说明不宣称修订已运行通过。
