# 本轮整理验证与接续回执

2026-11-10。仅文档/索引整理，未执行关卡规范化、Unity资产修改、路线替换、移动、删除或发布。Unity只读查询与源文件静态审计不构成试玩或编译通过结论。

## 已实际完成

- Unity AssetDatabase只读导出4516份业务资产的GUID、序列化字段和直接依赖；静态扫描301931个文件路径/大小并建立GUID和字面路径引用索引。
- 核对32份Graph、191份RoomDefinition、2145份Level、2129份Trial、8份Profile、9份拾取目录、1份ChapterRoute、1份MenuCatalog。当前森林18/20、隔离FW子图14/15、山顶FW候选10/9。
- 追踪主菜单MenuCatalog→原三章Level/Scene、候选ThreeThemeRoute→三个Chapter、各Trial→Graph→Room→内容Scene/Profile/预览。12个共享内容Scene独立列出，不把隔离Room误作隔离Scene。
- Mountain参考33项/97图及索引中的来源文件共194次SHA核验一致，见source-reference-verification.json。没有重开或修改Mountain。
- 新增四类文件分类账、逐资产/预设表、1958张预览筛查表、140段检查点/拾取/章节/内容组件记录、33份批准/采用记录路径索引、C1/C2/A1/A2逐文件计划。
- 修改7份既有自有文档：4份入口增加权威/历史提示，2处过期PackageCache规范链接改为根AGENTS稳定入口，progress追加本轮接续。修改清单及修改前备份见document-edits.json。

## 未执行和限制

最终核对：4861份场景/资产SHA无变化；4516份.meta GUID无变化；191份Room→Scene路径/GUID问题0。97图片及97来源文件SHA全部匹配；208个批准文件SHA全部匹配。新增报告4755个本地链接目标存在；全库严格审计既有问题2447→2445，修复2处、本轮新增问题0，严格命令因剩余2445个既有问题返回1，不报告全库通过。Git状态与初始状态对照，新增报告目录之外无状态条目变化；7份原文档的内容变更及备份另有独立账。

最终Unity直接只读查询成功：Edit、play=false、trial=false、cleaning=false、ready=false、非编译/更新；旧恢复失败状态仍在。末次较复杂只读查询曾返回success=false/message=null，等待超过30秒后资源恢复，再用原已验证的直接查询成功；没有重发任何写操作。最终结果见unity-state-final.json。

未测试Play、未重跑通行/编译/Graph.Validate；纯文档无需Unity编译。既有最新通过、失败、暂缓、用户自测资格按原证据保留，本轮没有增加验收通过数。

Unity读取时为FrameworkScene编辑态，非编译/更新，无活动Trial或清理；状态栏仍保留“编辑现场恢复失败；已保存内容保留：This cannot be used during play mode.”，本轮未清除、重启或恢复旧档。首次内存只读查询误用Ember.Level命名空间导致该段查询编译失败，随后按源码核对正确Ember.LevelAuthoring.Editor命名空间并成功读取；没有写入C#文件或触发项目脚本编译，不作为产品编译错误。

静态资产GUID未发现重复；未引用不代表无用，来源字段中的Mountain旧路径不当运行缺失。全量文件分类是保守分组，尚未逐张判废美术候选或穷举浏览器/云端草稿。Library/Temp/node_modules/.next/.git及外部Mountain未纳入文件遍历，不能据此批准删除这些目录。

全库Markdown严格审计包含既有历史快照链接问题；本轮仅修与当前入口明确相关的两处规范链接，不覆盖失败/来源快照，不把全库审计结果冒称全部通过。最终前后对照与本轮新增链接检查结果记录在validation-results.json。

## 交接及回退

后续先读README.md与cleanup-plan.md；C1/C2/A1/A2都未执行，需要用户对具体编号确认，且仍须满足各自前置条件。Flying/Travel不可通过并暂缓，Jump留用户自测；不要重放位移或恢复旧档。

本轮文档回退仅处理document-edits.json列出的7文件及本轮新增索引；使用.utmp/map-inventory-20261110/docs-before当前工作区备份，不能用Git HEAD覆盖用户未提交内容。业务资产没有本轮回退需求。当前源码/包版本为工作区事实，Unity 6000.5.4f1、Ember 0.25.1，未升级或部署。
