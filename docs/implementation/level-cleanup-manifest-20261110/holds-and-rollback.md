# 保留、归档、待确认与回退

**保留**：33房Room/实际Scene、3个正式Host与4个流程Scene、当前Graph/路线/配置、实时依赖与工作台登记库、Approach全部布局及稳定身份、Mountain33房对比索引/97图及来源、设计JSON、网页源码/冻结采用数据、成功/失败证据。完整资产白名单见retained-scope-assets.csv；项目外Mountain和PackageCache不修改。

**归档而不抹除**：旧Unity地图/Level/Trial/Config在从Assets删除前，按原相对路径连同.meta保存本批不可变备份及SHA；旧失败原件、历史生成/验收脚本、源图来历、旧采用记录保留来源含义。docs与.utmp历史证据不是本次删除项。旧路径的纯来源文字可以留，实际文件链接需转本批备份或权威入口；source-record-references.csv列3,651项路径线索，不应整体改写历史。归档备份在Assets外，避免导入成第二套可玩版本；同盘备份不等于释放同量磁盘。

**候选删除**：只限delete-assets.csv的逐项Unity资产/meta，以及temporary-output-candidates.csv的具体构建/缓存文件。212个空目录仅在列出的文件删完、现场再次确认真正为空后移除其目录meta。不能递归清空目录。临时项沿用此前提案并重新取指纹，不含源脚本、原截图、原输入、真实存档或本轮前后备份。dist先确认没有服务使用。

**待确认/执行门槛**：本清单整体尚未获删除确认；10个Trial重绑、Approach独立入口修复、222项共享迁出均未执行。旧工具109文件含直接/前缀/泛用线索，按逐文件表处理，类型调用表只是静态线索，不等于完成运行覆盖。2个B02/B03历史观察器脚本另列U5，已查自有C#无外部类型调用，但RuntimeInitialize/启动参数与历史复现仍需停用/保留来源，并主动编译。47张非Windward场景另列non-windward-scenes.csv，其中第三方示例、通用验收/手感实验室、SampleScene不混入旧地图；通用示例是否另清需要独立范围，不能承诺项目总共只剩33张Scene。

执行顺序：

1. 确认本次具体表和版本指纹。重新核对Unity Edit/Play/Trial/编译/清理/未保存Scene、运行服务及最新Git状态；任何文件SHA已变就退出该项重审，不覆盖后来改动。
2. 将所有将改/删/迁文件及.meta、相关源码/ProjectSettings/本次清单、历史证据原件按当前未提交状态备份至`.utmp/level-cleanup-approved-<时间>/before/`。逐项校验SHA和可还原性，不能用Git HEAD替代工作区。
3. 先处理共享资源位置及当前路径转译、旧工具入口、精确Trial引用及Approach查看修复；本轮不授权改正式Route绑定、布局/碰撞/机关/能力/事件/连接。经MCP核对引用后，再删除精确旧关卡和旧配置，最后删其专属美术/预览。工具未解除的项目保持阻塞。
4. Unity文件通过AssetDatabase处理，.meta成对且GUID不变。涉及C#按包内unity-validation规范主动请求编译，等真实编译/域重载完成再读Console；资产刷新成功不代表编译完成。核对当前33房、3章CreateEntry、39个Build场景、画笔、缺失引用、显示/碰撞必要抽检；不重玩暂缓两房、不冒签Jump或32房通关。人工入口前完成编译门槛。
5. 留执行后指纹、操作日志、缺失检查与测试范围。不得提交、推送、发布、升级、改框架/外部Mountain或清空存档。

回退：停止本批会话，按Move表逆向AssetDatabase.MoveAsset，恢复删文件及原meta至原路径；先比对后续修改，冲突逐项处理。只还原本批明确源码/配置，不整仓回滚、不恢复旧真实存档。刷新后复核原GUID、子资源fileID、场景与工作台入口；若有源码恢复则按正式规范主动编译。历史复现同时取回配套依赖，不能只恢复一张Scene。
