# Mountain 原工程截图与三关荆棘恢复

[全部场景对照](index.html) · [荆棘修改前后](index.html#thorns)

2026-12-14 从 G:/d.UnityProject/Mountain 创建临时隔离副本，使用原版本 Unity 2021.3.23f1c1 读取场景。导出后核对全部 7 个 .unity 文件与原项目 SHA-256 一致。原项目和原静态示意图未改写。

## 图集取景

- native/ 下的 32 张图取自原项目主相机，按原虚拟相机的序列化位置、正交尺寸渲染 1920×1080。根目录的 32 张编号图为同一场景按旧图集房间范围另行取景，每格 40 像素。08、16 建议查看全景。
- 主菜单和结尾将副本中的叠加画布临时交给相机，分别采样 Idle 0.25 秒及 Move 45% 处。DemoLevel、SampleScene 使用原相机。未运行玩家流程或模拟跟随、动态机关与存档状态。
- source.tsv、native.tsv 保留原工程直接读取的场景、虚拟相机、荆棘格与精灵数据。adjusted/ 为当前 Windward 32 个对应房间的编辑器静态预览，包含共享背景。旧示意图和修改前截图使用项目内的相对路径引用。

## Windward 修改

按原危险层 0.6 × 0.6 格距、格索引和精灵名称恢复，保留主体后方排序。以当前地形支撑面为基准平移，不改变地形、机关、房间边界或蓝图连线。

| 房间 | 瓦片数 | 旧世界坐标至当前制作坐标 | 范围 |
| --- | ---: | --- | --- |
| 05 FirstStep | 30 | (−8.5, −6.25) | 中柱左右两坑，保留可站立柱顶 |
| 07 JumpMushroom | 43 | (−8.5, −7.25) | 中柱顶部、两侧及柱脚两侧 |
| 09 StandOnMantis | 50 | (+4.5, +10.75) | 中段横向刺床 |

05 保留六个伤害对象及其参数，按刺图非透明像素和地板范围重排六组多边形。水平像素条上下各内收 0.001 格，避免相邻共边导致多边形合并误判。独立跌落触发器不变。07、09 保持原有伤害盒。三个现用缩略图已更新。

Unity MCP 普通刷新后重新打开三个预览场景，逐格复核 123 个位置、精灵、变换和图层排序。05 在坑底及上方检查 4620 个像素中心，其中 727 个应触发，其余不触发，均符合预期。Windward Console 最终无错误和警告。未改 Windward C#，未进行 Play 角色接触、死亡恢复和通关验证。检查结束时 FrameworkScene 有未保存修改，未保存或重载该场景。

## 2026-12-14 第二轮关卡校正与妙搭对照

[单关对照](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/comparison.html#PrologueC) · [序章组合](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/comparison.html#prologue) · [森林组合](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/comparison.html#forest) · [山顶组合](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/comparison.html#summit)

| 房间 | 调整范围 |
| --- | --- |
| 03 PrologueC | 木牌向左、向上各移动一格，接长立柱，清理左侧台阶的枝叶并调整四块内部泥土。保留地形格与出入口。 |
| 06 BrokenRoad | 停用中央 FRouteStep_2 和 FRouteStep_4 整组物件，含六块木板与两处单向碰撞。 |
| 09 StandOnMantis | 移除左侧竖井第 14 行的四块木板，停用对应 MantisFlagStation_3 至 6。 |
| 10 BounceOtherWay | 取 Mountain 原图两个下坑的 63 格荆棘，网格 0.6，平移 (+5.5, +6.75)。保留上层平台与机关。 |
| 11 StickerBehind | 恢复原图 94 格荆棘，网格 0.6，平移 (+5.5, +7.75)。清空重建时重复的坑底装饰层。 |

10 和 11 的坑底多边形沿用既有伤害对象，保留参数，按贴图透明度和可见地面截取。保存前 Unity 逐像素核对命中。保存后读取场景位置、导出多边形与 ci.png 再核验，10 的两个坑共 1411 个像素，11 中间两坑共 577 个像素，均无差异。11 的竖井和右台阶沿用原伤害盒。普通刷新完成后 Console 无错误。未进行 Play 跳跃和死亡测试。

妙搭唯一基准 unity-baseline.json 同步 03、05、06、07、09、10、11 的修改，关联机制、伤害、贴纸及死亡区文件同步场景校验值。未改冻结的 rooms.json。原生 validateUnityProgress 通过 33 条记录。编辑器仍保留旧过渡房和原草稿房框。unityGraphs 使用正式三章图的 32 个节点与 32 条连接。组合图的 Windward 房框来自 WindwardRoomLayout.Solve，Mountain 使用 source.tsv 的原房框。截图按各自坐标拼接，老版画框可能有少量重叠或空隙。

在仓库根目录运行 node docs/implementation/mountain-capture-20261214/build-comparison.cjs 可使用 sharp 从本目录截图和唯一基准重新生成妙搭图片与展示清单。清单只供静态展示。浏览器检查了 96 张图片、三章切换、组合图点选单关、缩放及工作台打开与关闭。未执行妙搭平台完整构建或线上发布。

## 妙搭发布回执 2026-12-14

[线上工作台](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3) · [森林组合线上截图](online-forest.png)

已发布到原应用 app_17hb7jtcyk3，分支 sprint/default，提交 08e9b6dd04a18470eed561f232780884978600d1，release 7718918146719910939。通过 apps +release-get 回读 finished，提交一致，error_logs 为空。未改分享范围、数据库、云端草稿或 Unity 主仓库历史。

当前 Windows 用户 31307 使用独立配置 windward-miaoda。先用 lark-cli --profile windward-miaoda apps +get 确认目标，再用 apps +git-credential-init 初始化原应用仓库。当前源码目录没有独立 Git 元数据，因此本次从远端克隆独立副本到 Temp/miaoda-release-1214。Git 拉取和推送时按仓库 URL 为单次命令指定 lark-cli --profile windward-miaoda apps git-credential-helper --app-id app_17hb7jtcyk3，避免沿用默认账号。提交并推送后用 apps +release-create 指定 sprint/default，按返回的 release_id 轮询 apps +release-get。下次以远端最新代码为准。

未登录 Edge 验证公开页 HTTP 200，打开关卡对照，序章 8 张、森林 36 张、山顶 20 张组合图均加载并具有有效尺寸。三章均可点击首间房打开单关双图。未测试线上草稿写入。
