# P3 真实模块关闭与Skill恢复计划

用户已同意本阶段继续，性能工作后置。当前活动业务模板platformer-2d0.13.0，技能源0.13.1，包com.ember0.25.1；不执行业务Apply/升级。

真实模块启用声明位于WindwardFlowModule.cs的EmberModule特性，本项目没有另一个模块JSON开关。项目scope要求WindwardFlow和Player均启用，本轮只把WindwardFlow的Enabled=true临时改为false，不改Player或扩展组合，不用反射注销scope伪装模块关闭。

阶段前18,568份Skill、源码、候选资产/meta、隔离库文件与部署/扩展/包记录逐字节备份并SHA核对，清单`.utmp/module-skill-lifecycle-20261031/before.json`。模块源码关闭后显式经MCP编译，确认完成/域重载及实际特性，再读Console。保存新官方预览并审阅撤回影响，仅允许预期项目Skill退出发现；通过官方SyncCurrentTemplateSkills事务同步，保留维护源与备份，不手写发现副本/hash。

关闭时检查guard非空，制作入口必须在参数校验/目录创建前拒绝；不会真正创建测试房间。随后恢复本轮前原文件字节，主动编译并确认真实模块重新启用；审阅恢复预览并官方同步，核对原Skill正文、场景/GUID、存档、模块配置与部署身份。最终无Play、原场景不脏、无编译失败且Console检查完成。

本轮不进入Play、不跑旧矩阵、不改玩家参数，不迁移资产/存档、不采用正式路线、不提交发布。任何故障保留当前证据并优先恢复原模块，不能用旧Git版本覆盖用户改动。盘点存量资产作为后续独立小阶段，只读先行。
