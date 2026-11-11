# 共享依赖与迁出提案

只保留33份内容地图，不等于只剩33个文件。当前范围内保留5310个导入资产，包含Room/Scene、角色/机关资源、规则瓦片、画笔素材库、正式/隔离配置、来源图与记录。[逐文件清单](retained-scope-assets.csv)列GUID、用途和直接保留引用方。

当前采用目录CanonicalArt20261104、AdoptedArt20261105、ConnectionClosure20261031里的有效资产继续留原位；不能因目录日期旧而搬走。之前已经迁移的1,318份美术/共享瓦片位于GameResource/Windward，本轮不重复迁移。

[共享迁出逐项提案](shared-extraction-plan.csv)共222项。每项列source/meta、target/meta、原GUID/SHA和保留引用方；目标采用短GUID目录避免冲突及长路径。已核对目标不存在、目标互不重复。全部未移动。该表是未来AssetDatabase.MoveAsset方案，不能作为手工移动或目录删除命令。现用登记/源JSON不改；先改当前读取常量或路径转译，再核对加载同GUID。直接源码路径/GUID命中另见[表](shared-direct-source-references.csv)，拼接前缀仍需按old-tools逐方法复核。

|依赖|保留原因|处理方案|
|---|---|---|
|ForestAbilityMigration20261031/Profiles/F、W、FW|当前33房能力/正式起始F引用|提议迁至Shared/WindwardAbilityProfile，GUID不变；只换位置，不改能力值|
|ForestAbilityMigration20261031/Forest_AbilityMigration_Graph.asset|Approach Content.unity的WindwardRoomProtectionPiece.sharedGraph实际引用|作为保护组件共享数据单独保留/迁出；不作为旧路线入口。不清空、不换主图，避免改变保护/碰撞编辑行为|
|S4/Life/Scheme及其必要子资源|当前PlayerConfig仍使用角色装配|保留依赖闭包；提议迁出共享部分，不删Scheme所在父目录|
|NewTileScenes20261105/PrologueA/Tiles|采用关卡仍用的59份原生Tile|保留59份Tile及依赖；旧预览Scene可列删；Tile迁出时保留GUID/碰撞数据|
|CollapseSources、Carriers、SecretWalls等存活Prefab/素材|当前Scene与机关真实引用|共享资源保留，绝不因名字带Candidate/Original删掉；迁出不改Prefab内容|
|当前TerrainRules与各29种规则素材库|工作台可动态选取，未摆入地图也有效|按保留表保护完整登记库；图库源码和当前分支保留|
|FW分支Continuation Graph|引用同一批当前Room，用于现有隔离检查|保留为测试拓扑，不复制另一套地图，不当正式路线|

现有保留Graph为3张正式Graph＋FW隔离Graph＋Approach保护数据Graph。拟新增Approach单房ReviewGraph仍须确认。旧目录不能全部消失的原因已逐项列出；等共享迁出后才可能清理空壳。只删除清单文件，不递归删父目录。

共享迁移的完整路径/前缀调用另见[共享路径动作表](shared-path-reference-actions.csv)，精确目标映射在shared-path-reference-actions.json.gz。旧目录前缀经拼接形成路径时，不能只改4条直接整路径命中；222项逐文件迁移映射必须完整支持，冻结JSON原内容不改。
