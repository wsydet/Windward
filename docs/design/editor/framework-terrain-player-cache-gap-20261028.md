# B03：Player首次加载规则瓦片不可见与退出异常

2026-10-28实际复验更新：0.24.3在Windward真实B02Candidate/AuthoringSecretWall Variant上，Player自动首载、原位恢复、卸载重载及有效画面已通过，Editor连续两轮域重载无回退。该范围B03关闭；历史失败正文保留。**退出问题仍单独开放**：可见带截图/不截图各退出0，隐藏不截图两次正式退出超时，未据此关闭历史AV。字体源保护亦未闭合。见[完整消费记录](../../implementation/stage2-0243-acceptance-20261028.md)，阶段2尚不整体签收。

2026-10-28接续：用户已更新框架，Windward磁盘引用/缓存静态核对为0.24.3；其交付声明新增Runtime场景加载恢复，尚未在本项目执行消费复验。三个问题及证据分界、接续要求见[0.24.3交接](../../archive/stages/stage2-0243-handoff-20261028.md)。下文保留0.24.2失败原貌，退出与字体警告须分别判断。

2026-10-28 · Windward消费端0.24.2定向构建回归。**编辑器B02域重载路径已通过；本页记录独立Player加载路径的失败，不能由Editor通过推导Player通过。** 不在消费端复制通用运行时刷新系统，不重做编辑器。

## 实际环境与失败

Unity6000.5.4f1；Ember0.24.2、commit `baf06869256ebe295667875b3f266a93142a4d22`；活动模板platformer-2d0.13.0，未重部署。Windows64 Development、D3D11，同一构建两次独立隔离根。

构建 `Builds/Windows64/B02-0242/Windward.exe` 成功，0错误1条共享动态字体警告。既有正式Framework/Main/产品参与者入口进入B02Candidate，玩家正常运行；两次移动均6.14、跳高1.80、秘密墙触发1次并淡出、返回Menu，业务错误为空。**但是规则瓦片显示与进程退出均失败。**

1. Player首次加载后，普通Unity Tile有Sprite且可见；同图的两个EmberTerrainTile（命中规则与fallback）及秘密墙EmberTerrainTile的GetSprite均为null，画面缺失。
2. 两次运行各14份观察回执中，规则Sprite一直为null，普通Tile一直非空。秘密墙仍15格、1个Composite轮廓；非方形对照仍3格、Grid=(1.5,0.75,1)、Anchor=(0.2,0.7,0)。持久fallback有效，读取sourcePacked=false；项目原有SpritePackerMode就是Disabled。
3. Editor中同资源正常，连续两次真实域重载自动恢复，正式试玩画面也可见；Player对照图中仅普通Tile小色块保留。不是Alpha淡出造成：首次观察Revealed=false、Alpha约0.878时就已GetSprite=null。
4. 两次进程退出码均为 `-1073741819 / 0xC0000005`。第一次可见窗口并截图，第二次隐藏窗口且不截图，故截图不是该退出异常的必要条件。两次均已返回Menu，日志显示正式关闭、输入系统关闭等清理后结束；**退出异常与瓦片失显是否同根尚未确定，不预设因果。**

证据：[player-comparison.json](../../implementation/evidence/b02-20261028/player-comparison.json)、[Player首次画面](../../implementation/evidence/b02-20261028/player-b02-player-baseline.png)、两份 `player*-b02-render-history.jsonl` 与 `player*-player.log`。未用“READY”或脚本completed替代画面、退出验收。

## 可直接复现的最小资源

- `Assets/Game/Development/Windward/LevelAuthoring/B02Validation/CacheFixture.unity`：3格混合Tilemap，(0,0)为右邻居命中规则，quarterTurns=1/mirrorX=true；(1,0)为fallback；(3,0)为普通Tile。规则与普通Tile共享自有持久 `AtlasSource.png`，与实际SpriteAtlas打包无关。
- `NonSquare.asset`、`Ordinary.asset` 及上述PNG/meta均在同目录。实验 `SourceAtlas.spriteatlas` 已排除构建，不启用或更改项目SpritePacker设置。
- `Candidates/B02Candidate.unity`：包含同一混合图，另含原12格秘密墙Variant的15格制作更新实例。该候选完整保留既有玩法装配，稳定ID为 `windward-candidate-99bb37f7ee1648538f165518fc902c16`，Scene GUID `07195d605d2dfb940811ac30ec5ce766`。
- `Candidates/B02BuildBoot.unity`：独立构建入口，引用同一个B02CandidateLevel；既有 `WindwardAuthoringBuildProbe` 启动正式产品生命周期，既有S8入口在Init前安装新的隔离根。
- `B02BuildObservation.cs`：只在显式 `-windward-b02-observe` 或Editor中显式Initialize时观察；不改Tile、不刷新、不调用触发回调、不拥有存储或启动生命周期。首次查找两个目标图后缓存引用，仅12秒内低频读取小夹具。

用新隔离根启动开发构建，参数使用既有 `-windward-authoring-probe -windward-s8-root <新的绝对路径> -windward-s8-driver`，再加 `-windward-b02-observe`。启动后先读 `b02-render-history.jsonl`，不要先调用任何刷新；可用现有增量键盘驱动实际移动／跳跃／返回。复现辅助在 `.utmp/b02-20261028/`，不作为框架新通用系统。

## 已核对的公开能力与最小修复需求

`EmberTerrainEditing.Refresh(Tilemap,BoundsInt)`在Editor程序集，不能用作Player通用接线。原生 `Tilemap.RefreshAllTiles()` 是已有运行时手动能力；本轮没有在Player调用它来掩盖首次加载失败。

当前Runtime `EmberTerrainTile.OnEnable`准备HideAndDontSave渲染Sprite缓存，GetTileData交付Sprite；0.24.2新增的恢复类在Editor程序集。对包内LevelAuthoring Runtime检索未找到对应sceneLoaded／StartUp／RefreshAllTiles自动接线。这些是源码线索，尚不把源码推断当作最终根因。

请先确认框架是否已有正式支持的运行时加载／缓存恢复扩展点：有则给准确API、调用时机、示例及消费端支持边界；没有则在框架侧最小修复Player首次加载Tilemap取得有效渲染Sprite的生命周期保证。保留正式Scope／参与者流程，不要求Windward在GameInit、每帧或每个关卡手工遍历刷新，不重铺／烘焙所有旧地图，不修改PackageCache。无需重做工作台或增加一个同义手动刷新函数。

退出AV单独定位：请先用同资源和正式退出流程复现，确认是否由临时Sprite清理、渲染资源、引擎环境或其他原因导致；不能未经验证就归因B02，也不能因已返回Menu而忽略退出失败。

## 回归验收

- Windows Player首次加载（包括该混合图与真实Variant）、同场景重入／卸载再加载及退出：先读取GetSprite，命中规则、fallback非空，普通Tile保持；Scene／Game图像各有证据，不先手动刷新。
- 持久源Sprite／spritesheet UV、规则旋转镜像、自定义尺寸、颜色／矩阵、排序、Grid、Anchor、占格、碰撞、Prefab来源及原磁盘资产保持。未启用的SpriteAtlas打包另列适用边界，不擅自改消费设置。
- 正式Lifecycle进入、实际键盘、真实秘密墙触发和Alpha淡出、返回Menu、正常进程退出码0分别验收；观察代码仅采样，不代行行为。
- Editor连续两轮真实脚本域重载与制作—保存—重开—试玩—停止恢复继续通过，不回退0.24.2已验证的修复。
- 临时Sprite按所有权释放，无重复销毁或持续增长；不引入每帧全场扫描或更改玩家／镜头业务。

此处不扩展成新玩法、模板重部署或编辑器重做。B03及退出异常未关闭前，阶段2不整体签收，第三阶段不启动。
