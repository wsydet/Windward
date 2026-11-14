# 资源长路径缩短 · 2026-11-11

用户授权：扫描并缩短项目中过长资源文件名，保留 GUID 和引用。

## 范围与结果

扫描 Assets 下全部 17,166 个文件（含 .meta），以完整绝对路径达到 240 字符为处理阈值，给 Windows 传统路径限制留出余量。共发现 4 个 .asset 及其 .meta；最长路径 260 字符。

通过 Unity AssetDatabase.MoveAsset 改名，保留目录及原 GUID。4 个资源的新 .meta 完整路径长度分别为 155、156、154、154 字符。改后整个 Assets 最长文件路径 235 字符，达到 240/260 字符的文件均为 0。

4 份 .meta SHA-256 与改前相同；Unity 同步更新资源 m_Name，除此之外序列化内容不变，包括 _id、贴图引用、碰撞等字段。MushroomForest_Content.unity、StandOnMantis_Content.unity 的字节和 4 个 GUID 引用保持不变。Unity 加载 4 个资源成功，依赖集合与改名前一致（只替换资源自身路径）。

## 历史路径兼容

冻结 UnityProgress.json 的嵌入记录仍带旧 AdoptedArt20261105 路径。保留冻结数据，在现有 WindwardArchivedMapInputs.RelocateCurrent 路径解析末端补 4 个精确改名映射；旧目录和改名前现行目录均可解析到新路径。历史回执中的旧路径是当时证据，保留原文，通过 rename-map.json 对照当前路径。

## 证据

- rename-map.json：旧路径、新路径、GUID、原文件与 meta 的 SHA-256。
- guid-references-before.json / static-verification.json：引用场景字节校验、资源差异和改后扫描。
- unity-before.json / unity-after.json：Unity 资源加载和依赖集合；增量预览同一 ComputeTemplateContentHash 扫描完成，hash 为 84ba815d8238c3c0831e072429a562d2（代码兼容映射追加前的时点值）。
- historical-path-references.json：非归档目录检索中发现的历史路径记录。冻结数据内转义路径另经旧文件名检索发现。

校验和备份位于 Temp/WindwardPathShortening；持久化 GUID 和原始 SHA-256 已保存在本目录。未执行 Play、全量测试、模板升级或补丁应用。本次只验证资产路径与引用、编译及引擎扫描，不代签关卡通行或完整模板升级。

## 最终编译与兼容验证

补齐路径兼容代码后，通过 Unity MCP 显式请求刷新和脚本编译。确认新域重载时间为 1794397378758，编辑器非编译、非更新，外部改动已清除；实际调用新解析逻辑成功，项目程序集 MVID 为 17bce88b-9cc7-4a77-8510-e667e24d2b23。随后读取 Console，error/warning 均为 0。

alias-validation.json 记录 12 个具体路径用例（4 个资源各自的改名前路径、历史目录路径和新路径）全部通过，并确认解析目标仍为原 GUID；null、空字符串和无关路径继续原样返回。

首次 wait_for_ready 刷新等待超时，但后续已取得域重载证据；内容 hash 调用也曾超过 MCP 等待窗口，未重复调用，之后取得原调用写出的 unity-after.json 确认完成。以上均不以刷新请求成功或一次 idle 状态代替完成证据。
