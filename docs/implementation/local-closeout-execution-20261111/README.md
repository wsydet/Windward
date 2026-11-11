# 收尾执行：小残留与20份文档归档

2026-11-11。依据用户“可以，按照这个来”执行此前具体清单中的C1和20份文档归档，并保全停止维护的旧网页来源。使用ember-doc-maintenance consumer流程；所有原件按本轮开始时的工作区字节独立备份，不使用Git HEAD覆盖本地修改。

## 已完成

|内容|实际结果|
|---|---|
|C1缓存|删除两份Python字节码，21,836字节；对应源码保留，删除前原字节/SHA备份读回一致|
|C1目录|非递归删除19个确认空目录：Miaoda/dist目录树17项、Tools/__pycache__一项，以及两份字节码移除后的旧站__pycache__一项|
|历史正文|20份正文按批准的具体目标归档至docs/archive/historical-entries及docs/archive/stages；不是删除历史内容|
|旧地址|14处保留短导航，6处无冻结引用/附件需求的旧地址移除；可维护文档的链接直接改指归档|
|历史工具|仅修复Tools/Update-ConnectionClosureProgress.py输出的两处相对链接；只做Python语法解析，未运行该历史状态写入脚本|
|历史恢复入口|restore_web.py把旧Sites依赖/dist的恢复目标转到归档根，避免日常目录重新生成已退役工程；妙搭恢复目标保持。仅解析及测试纯路径函数，没有解包、安装或运行旧服务|
|旧网页保全及归档|旧Sites完整源码、现存文件及嵌套Git共5,999文件；几何工具5文件；独立ZIP逐文件SHA读回通过，两套工作区再整体移入docs/archive/web-sources，Git身份和文件字节保留（几何README仅重算4个链接）|
|公共启动入口|原启动器按原字节复制到[妙搭Start-Lab.cmd](../../Tools/RoomTerrainLabMiaoda/Start-Lab.cmd)，当前规范入口改指它；旧启动器随旧源码归档，未执行任何启动器|
|冻结数据比对|旧Sites与当前妙搭8类JSON只有rooms和decorations两类同字节；其余6类保留各自身份，没有覆盖当前数据|

历史正文从[归档索引](../../archive/README.md)进入；当前内容仍从[当前状态](../current-state.md)和[规范入口](../current-workflows.md)进入。32房正式路线、独立Approach、97张老项目参考和来源、玩法/布局/碰撞/稳定身份均未修改。

## 为什么保留14个短入口

冻结evidence和完整旧进度索引原文不能改写。它们仍引用部分旧地址，另有7个旧报告目录保存着原JSON/图片/清单；只移走README会让资料失去说明。因此完整正文已归档，必要旧地址保留约数百字节的明确导航，不留两套“当前方案”。14项及原因见[执行前检查](preflight.json)和[逐文档归档日志](archive-journal.json)。

其他可维护正文中的入链、以及归档正文自身的本地相对链接已重算。原段落、结论、代码块、标题和失败不删，仅记录的URL改写；归档前原字节保存在回退根。程序验证归档正文恰等于原字节加已记录URL替换，不将移动当业务重新签收。[链接动作](link-rewrites.json)

53份其他文档/工具参与链接处理（其中工具1份）；随后9份入口/回执追加本批完成导航，部分与前者重合。确切去重路径、动作和原/新SHA见[文档动作](document-actions.json)，不能将动作条数直接相加为唯一文件数。历史证据Markdown和完整旧索引保持原字节。

## 网页范围与归档结果

当前仅维护飞书妙搭公共网页及其源码，范围见[网页决定](../web-maintenance-scope.md)。公共启动器已独立放进现行妙搭工程；本轮未打开浏览器、验证线上权限、安装依赖、构建或发布。

[旧网页保全结果](web-preservation.json)记录两个ZIP及核验状态。旧Sites保全约51.31 MB原文件、20.33 MB压缩包，含嵌套Git；几何工具约41.5 KB。ZIP是本机回退原件，不上传、不打印环境文件内容。记录分别见[旧Sites逐文件清单](RoomTerrainLab-source-manifest.json)、[几何工具清单](RoomOverlapLab-source-manifest.json)。这是C1后的完整现存源快照；已删除的两份字节码另在本批before中。

[八类数据比较](web-shared-data-comparison.json)保留旧/新SHA。当前JSON、素材和legacy编辑器未改；新版机制/危险区/基准与旧版不同，不能因旧站停用就用旧源覆盖新源。旧源有独立历史价值，先保全并停止维护。

完成保全、公共入口拆出后，追加逐项检查发现：只有6处可维护正文链接到旧网页目录，共4种目标，没有冻结证据的直接文件链接；当前妙搭程序源码未发现读取旧工程名称/路径。随后按同一收尾方案把两套旧工作区完整移入[旧Sites档案](../../archive/web-sources/RoomTerrainLab)和[几何工具档案](../../archive/web-sources/RoomOverlapLab)，保留嵌套Git；没有删除这些历史源文件。

实际移动共6,004文件，额外的1,999个旧Sites文件来自完整Git内部，已补入实际清单并逐文件核对。现在docs/Tools只剩RoomTerrainLabMiaoda。6处入链和几何README自身4个外部相对链接均修复，更新5份Markdown，运行资源/冻结JSON/脚本和Git字节不变。[移动日志](web-move-journal.json)、[链接日志](web-link-rewrites.json)、[原引用及冻结资格](web-remaining-markdown-references.json)、[当前妙搭源检查](miaoda-old-source-readers.json)

旧源JSON的逻辑名称和历史证据中的文本路径保留，不用新数据覆盖旧数据；未来按归档目录或ZIP复现对应历史版本，不能把“已归档”当作旧脚本可在当前正式路线直接运行。本批检查是本地路径和已知消费关系核对，不声称已经穷举一切动态输入；线上旧站点仍未下线、删除或发布。

原构建/网页回退工具仍保留原包身份和SHA。为避免恢复命令重建旧日常目录，仅给restore_web.py增加旧Sites目标根映射；三项旧Sites/妙搭路径纯函数校验通过，见[恢复目标核验](recovery-target-verification.json)。旧源码中的服务/导出脚本本身按原字节保留，不在新归档位置直接运行，也未重建常驻服务。

本轮保留C2的990字节生成类型文件、28份IDE项目、当前日志、Library与PackageCache、所有.utmp旧回退包、GamePages.cs.bak和模板基线。没有恢复旧服务或操作私有云端应用。

C2随旧Sites目录一同归档，文件内容仍在；它不是被删除后重建。网页源ZIP保存了移动前完整原字节，归档源码也可直接阅读。

## 备份、验证与回退

[状态与备份根](state.json)指向`.utmp/ember-doc-maintenance/before/closeout-execution-20261111-144220`。[备份清单](backup-manifest.json)包含每份改动前原件、大小和SHA；所有拷贝均读回核对。旧网页ZIP和构建去重档案不是本次可清理缓存。

[删除日志](deletion-journal.json)只记录已批准两文件和19空目录；删除均校验绝对路径留在项目内、文件SHA不变或目录完全为空，使用逐文件unlink及非递归rmdir，不递归扫父目录。C2未执行。

[最终验证](verification.json)记录：文档consumer前后差异、保护Markdown、归档URL完整性、原始内容/身份文件及网页ZIP核对；不把历史strict非零说成全项目链接无误。没有修改C#/Unity资产，因此不触发Unity编译或Play，也不调用旧测试/制作器；本轮不是运行验收。

回退前核对当前文件仍等于document-actions中的最新SHA，避免覆盖后续工作。按archive-journal将20份旧文档从before恢复原地址，恢复本批改动文档/工具的原字节，再检查入链；归档目标只有确认没有后续编辑/引用后才移除。两份字节码可按原SHA恢复或从对应源码重建；19个目录按原路径恢复空壳。新公共启动器与归档索引若需撤回先查后续引用，不能整仓回滚或动其他批次备份。

网页回退按web-move-journal逆序移动两个完整根回docs/Tools，再恢复几何README原字节与5份链接改动；根路径有后续内容时停止，不覆盖或合并。完整ZIP可作为同源逐文件校验/恢复依据；Git目录随源目录一起恢复，不另造仓库、提交或清理历史。

## 最终核验结果

- 20份正文的历史内容、标题和代码块全部保留，仅有日志列出的URL调整；14处兼容导航、6处旧路径移除符合清单。
- 207份证据Markdown和完整旧进度索引（共208份）字节保持；其他未列文档无意外变化。90份改动前原件备份全部读回SHA通过。
- 19,470份项目文件中仅获准的Tools历史链接修正产生预期差异，其余资源、代码、配置一致。恢复辅助脚本的改动另在docs中记录并校验，不属于Unity业务代码。
- 6,004个旧网页源/Git文件完整归档，除几何README的4个链接调整之外无字节变化；公共启动器与原件相同，docs/Tools仅保留妙搭工程。
- 本批101份新建/修改/归档Markdown的1,979个本地文件目标有效；consumer前后均2,445条既有问题，新增0、消除0，strict因既有问题返回1。未宣称历史链接全部修复或线上访问已验证。
- C1两文件/19目录清理完成，C2内容保留；无Unity操作、玩法或正式路线变化，无安装、构建、提交或发布。
