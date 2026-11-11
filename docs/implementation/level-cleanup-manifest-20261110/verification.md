# 本轮核查与接续记录

本轮是只读盘点和删除提案，写入范围仅docs及.utmp审计/文档备份。未删除/移动/重命名或改Unity资产、未改C#、JSON设计、正式路线、布局/碰撞/机关/能力/连接，未启动Play、恢复存档、提交、推送、发布或升级。

- Unity MCP实时导出17,472个资产的GUID/直接依赖、6,702份业务配置的加载序列化字段；Level/Room场景字符串另补依赖。当前实际菜单/三章/33房/Build登记见current-roots.json。
- 33 RoomDefinition及33实际内容Scene唯一白名单。候选9,274资产及其meta不与白名单相交；全项目191份Room减158候选后正好33份。346张Scene减263候选后83张：33房内容＋3Host＋47张基础/通用/第三方Scene；47张已逐项说明，不能误称项目只会剩33张Scene。
- 实际保留入链10项，来自SummitFwCandidate检查Trial.graph；精确引用方案尚未执行。以11项等价资产别名在内存重绑后，保留闭包到候选边0，额外Room/内容Scene0。这是静态只读预演，不是删除后验证。
- 17,472个资产及其meta前后SHA一致：变化0、缺失0、重复资产GUID0。长路径用Windows扩展绝对路径读取，不把MAX_PATH失败误判为缺失。两次指纹保存asset-fingerprints-before/after.json.gz。
- 222项共享迁出目标无现有冲突、无重复；源码整路径/前缀引用另扫出1,716条、38个文件，shared-path-reference-actions.csv/JSON.gz保留映射。尚未移动，不能只修改4条直接整路径就执行全部迁移。
- 旧工具210条字面路径线索来自109文件；静态类型引用另2,424条。宽泛枚举不是确定硬依赖，源码拼接/反射/外部调用不能被这份静态表穷举，执行前须按方法/入口复核。完整方案保留当前共用API、停用旧生成/恢复/验收入口，不整类误删。
- 文档consumer严格审计前后均2,445项既有问题，新增0。strict返回1来自既有问题，本轮没有扩张修复历史证据。CSV与gzip JSON的9,274项集合一致，导出gzip哈希复核通过；3份分析Python语法通过。只读报告无Unity重编译要求。
- Unity最终状态见unity-state-final.json：Edit、FrameworkScene干净、Play/切换/编译/更新/Trial/清理均false。本轮未执行32房玩法验证，不重玩Flying/Travel或代签Jump。

文档实际整理：新增本目录完整清单、引用动作、共享迁出和回退方案；4个现有盘点/整理入口只前置最新链接与Approach断配说明。原件和前后SHA在document-edits.json，备份位于.utmp/level-cleanup-manifest-20261110/document-before。历史正文/证据没有删除。

下一轮先读README→approval-batches→reference-actions→shared-dependencies→old-tools→完整CSV。确认前不执行资产/源码修改、迁移或删除。确认后先按当前SHA重新核查并做本批工作区备份；当前清单不是能无条件重复执行的脚本。报告脚本只生成审计输出，重新运行须在新的审计目录保留旧指纹，不覆盖本批历史核查证据。

来源边界：OriginalRoomReferences20261109的33房索引/97图/源记录、Migration/Mountain和Mountain原工程、网页冻结JSON及采用/失败/成功证据继续保留。资源迁移与正式32房接入已经在上一轮完成；本轮不重做。
