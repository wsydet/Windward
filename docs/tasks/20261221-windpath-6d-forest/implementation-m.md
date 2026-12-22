AC2 031 玩法实施。新增 Assets/Game/Module/WindwardFlow/WindpathForest.cs 及 meta，任务内 mechanics.csx 在 core 完成后、entry 前安装。Unity 由 build 统一编译、安装和验证。本记录仅说明实施，尚无实际通过结论。
逐房依据 WindpathTrial.json、WindpathTrial.Forest.json、WindpathTrial.Branches.cs。F1/4/5 沿用弹射参数、花心分区和停弹。F2 使用修订版各升 7，中台落稳可接续左蹬，井底留出向左回程。F3 上墙需强右风贴身、双风且风速为零，在墙跳起始展开虚线台，跌回中台复位。FA/FD 树皮 0.65 秒，FB 须吃菇并落地，FD 须菇花接蹬且落地，FC 透光缝。支房重试与回廊由 entry 调用，支房 y2 实底和主房实体由 build 配置。为兼容连续房口，增加主房逆行台阶和左口挡干。右侧逆向进入 F2/F3 自动开门。
待验重点为主房端口上下往返、F2/F3 实际输入时序、FACD 回廊净空和 FB/FD 贴纸门控。无构建、提交、推送。
