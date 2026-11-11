# 两套网页工具：源码、依赖、产物与日志

当前本地维护源为RoomTerrainLabMiaoda；RoomTerrainLab保留旧Sites源码和冻结基线，其Start-Lab.cmd现只打开妙搭网址。依据两仓package/build脚本、Miaoda/MIGRATION.md及docs/implementation/miaoda-migration-20261103.md的后续发布闭环，未访问线上、未安装/构建/启动服务。

|工程|lockfileVersion|锁内包检查|缺少非optional包|版本不符|根依赖声明|
|---|---:|---:|---:|---:|---|
|docs/Tools/RoomTerrainLab|3|893|0|0|一致|
|docs/Tools/RoomTerrainLabMiaoda|3|1585|0|0|一致|

版本匹配只证明包元数据一致，未与远端registry逐文件校验，不能据此保证node_modules从未手工补丁。完整目录SHA/逐文件SHA已记录；D1确认后先备份当前安装目录。恢复使用原package-lock及原环境，不升级依赖；旧站有npm run install:ci脚本，Miaoda按原锁安装。未实际验证重装成功，不保证无网络/私有依赖凭据时可立即恢复。

旧RoomTerrainLab/dist共1,982文件：1,929项在web/public等保留区有同SHA原件（含部署标识副本），其余53项是框架编译/打包输出。未发现local-progress/draft数据库路径线索；未查询、清理云端或浏览器草稿。dist-source-copy-check.json.gz逐项列源副本。D2只删输出，保留web、public、app、worker、cloud、脚本、锁和所有平台身份。

Miaoda/dist当前无文件，仅有空目录；上轮已删除批准产物，本次不重复列为待删文件。旧站logs目录不存在，.git/logs是版本历史，排除。Miaoda/logs有8份、63.39 MiB，关键词统计含EBUSY/连接失败/错误，不导出日志正文。migration-server.log含EBUSY，与迁移记录中Windows SDK日志轮转限制对应；所有8份尚无已知同SHA副本，按原始证据先归档。

[保护根表](protected-web-roots.csv)及protected-web-files.json.gz列7,297个范围外文件：自有源码、frozen rooms/unity-baseline、规则/素材与资产包、package/lock、.env/.env.local/.npmrc等环境配置、嵌套.git、.openai/.spark/.sites-runtime、.wrangler/草稿存储、部署来源全部保留。只读统计未输出环境值或日志正文，不执行任何发布、数据库或草稿操作。

本次进程采样见process-snapshot.json；采样未发现可识别的目标进程不能保证未来无服务使用。确认执行前还须核查本机/WSL等实际使用者、活动构建、打开的exe/日志。文件变化或占用时停止相应项，不强制结束用户会话。
