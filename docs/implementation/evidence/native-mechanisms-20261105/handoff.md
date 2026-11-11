# 其余原生机关网页接入（2026-11-05）

用户授权补接其他遗漏机关的显示、选择、整体移动、撤销、导出及身份/行为保真的Unity写回；不改各关布局和右侧出口。

## 真实来源及范围

通过Unity MCP在33个内容Scene的独立PreviewScene中读取真实活动组件，139个对象已全部登记：蘑菇19、蒲公英19、消失平台17、螳螂5、云6、秘密墙32、检查点40、解锁区1。原目录4个编辑对象的editorId保持，新增135个。每个对象包含Scene SHA、完整GameObject/组件GlobalObjectId（含Prefab实例）、StableId或原路径、根世界位置、行为JSON/指纹、全部非Transform子组件身份/指纹及真实引用。源证据native-source.json，目录在独立网页data/mechanisms.json；不按Prefab源fileID去重。

从真实贴图/切片提取30个PNG，原尺寸、PPU、Pivot和透明像素保持，364个视觉片段使用原生世界仿射变换组合绘制，消失平台多块视觉和蒲公英子图不会拆成可独立移动的普通瓦片。独立素材包已上传同一应用并追加引用，不覆盖旧包，见asset-receipt.json与sprite-sources.json。CLI回下载遇transport失败，不把该尝试称为回读成功；网页实际加载仍强制SHA/数量验证。

26个秘密墙原Tilemap为空，网页标“空视觉”，只显示根定位参考，不新造地形/碰撞。其余6个有视觉的秘密墙显示原Tilemap组合。检查点无Sprite，显示真实触发区及恢复十字；解锁区Mesh/Text展示受运行条件控制，网页显示原触发参考范围，不模拟解锁事件。不可将编辑框当作新美术写入Unity。

## 编辑及写回

沿用机关层的选择、整体平移、Undo/Redo、真实导出；禁止复制、删除、旋转、缩放或在草稿中修改行为字段。导出resolvedMechanisms及显式unityMechanismMoves，图片Blob地址不进入机关导出绑定。各图片和风探头/实体/恢复净空等子范围跟随同一个根对象位移。

当前写回工具为独立网页tools/unity-native-mechanism-writeback.cs.txt（通过MCP内存执行，不是Assets C#）。默认saveToScene=false，先校验整个清单，再按Scene预检全部目标，核对身份、来源、Scene/行为/子组件指纹及引用，之后平移原对象。变化后比较原组件身份、引用、子局部位置、旋转缩放与全部非Transform配置。检查点唯一派生坐标变更为_recoveryPosition加相同世界位移，ID与其他行为参数保持；导出来源/目标恢复位置并由可信本地目录重新推导核对。蒲公英风探头、载具/动画/复归、秘密墙视觉和触发、解锁事件/content引用保持。运行行为尚未Play验收。

BrokenRoad旧3组平台的网页来源选择坐标早于已采用的1.5格补偿。保留旧editorId和旧草稿坐标，sourcePatchOffset明确已消费补偿；原图和探头绘图抵消来源补偿，再跟随patch，写回delta减掉已消费部分，默认采用副本没有待写回位移。未重铺或移动平台来解决坐标差异，旧稿不删除/清空。

## 验证与保护

Node用网页真实模块逐一核对139个登记项的选择层、平移、反向撤销、图片片段数、导出世界轴/完整身份/检查点恢复值、禁止复制删除/参数修改、其他内容不变、Blob不泄漏。Unity MCP对8类代表加有视觉秘密墙与同Prefab另一实例，共10个对象在PreviewScene试移，原身份/关联/参数保持，未保存。错误实例组件、陈旧行为指纹、错误恢复目标均在打开场景前拒绝，见writeback-preview.json、negative-checks.json。

本机真实浏览器实测检查点、蒲公英、整组消失平台、螳螂、云、秘密墙和解锁区选择/移动/撤销；检查点真实导出Downloads中(3).json后，在Unity预览写回再次通过，error0。见browser-check.json、browser-export-check.json、browser-writeback-preview.json及local-*.png。试移全部撤销，未保存云端草稿。

3201份保护文件SHA全部保持，包括33个正式Scene、房间资产与GUID、UnityProgress/ResourceMapping和冻结rooms.json。当前Unity快照仍unity-31d265cd9c80060d48cf；上轮确认的JumpMushroom位置(37,30,0)保持，Right/2及其他端口均未动。Unity FrameworkScene保持原干净现场，Console error0。没有Assets C#/asmdef修改，不触发项目编译；无Play、全量/长测试、主仓库提交推送或框架升级。

## 发布接续

最终类型检查、Vite构建与precommit通过。独立网页提交8b6a6b2已推送origin sprint/default，发布7704530499554233594已finished、提交一致且error_logs为空；线上核对通过，见下文。发布仅更新编辑能力/真实登记，不采用任何机关位移，不改云端草稿或缓存。


## 发布后线上复核

发布7704530499554233594已finished，commit_id为8b6a6b24bfae33084dbc2ae55fd8f639196fb273，error_logs为空。独立检查页初次导航超时/空白，原页重载后正常初始化；没有反复新建页面、清缓存或修改用户草稿。加载流程完成即通过素材包SHA和数量校验。线上第7关已列出秘密墙、蘑菇、三检查点和解锁区，坐标与登记一致。MoveWithCloud原云图正常显示并可选择，右移1格后真实导出Downloads中的(4).json，再撤销回11.75/14.55。导出只有该云的一个原实例移动，完整身份和世界位移核对通过；Unity MCP直接用线上导出在PreviewScene写回再次通过，未保存，见online-export-check.json、online-writeback-preview.json和online-cloud.png。蒲公英接力线上列出6蒲公英及整组平台并显示真实原图，可选中，Console error0。未保存云端草稿，正式文件全部保持。
