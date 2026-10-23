# P06 产品白盒观察器修正

原始失败保留，不回写测试报告。

- `s3-mushroom-20261020-125127.txt`：7 通过、8 失败。七个运动组在接触地面时仍套用自由飞行积分；owner 组把立即返回 false 的 `lease.IsActive` 当作下一更新已经 prune。
- `s3-mushroom-20261020-125538.txt`：第一次将落地判断改为 Sensors.Ground + Shape.IsTouching 后，上弹 20ms 组通过；侧弹和 1/60s 组仍失败。对应 TSV 最后一步的中心 Y≈0.89、速度0，地面传感器尚未发布本次接触。下一次定向修正使用真实 Rigidbody2D.GetContacts 的朝上接触法线，并继续要求下一更新释放尾段，不能仅按速度0跳过断言。
- owner 修正等待 `VerticalMotion.LaunchTail==null` 后再启用，第二轮已通过；这是契约明确的 next-player-update 清理相位。
- 第二轮运动组还在接受后把来源组件改成另一套 80/80/12 策略，已接受请求仍必须逐步符合原先 120/60/20，验证冻结。不会改写候选 Prefab 或认可 PlayerScheme。

发生错误的两次只读动态查询没有写入项目：错误地查询不存在的 FSM `CurrentStateId`，以及使用错误的 MainState 命名空间。工程脚本编译后 Console 错误为0；编译域重载期间曾暂时返回 MCP ping not answered，随后正常恢复。
