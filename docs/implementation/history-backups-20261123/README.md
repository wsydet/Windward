# 关卡修复前快照与现场证据归档

2026-11-23 按用户授权归档 2026-11-15／16 两批关卡修复留下的 69 份材料。这里保存历史原字节，当前业务状态及后续升级仍以现行项目和[当前状态](../current-state.md)为准；旧快照不构成重新执行历史修改脚本或覆盖当前项目的指令。

## 内容与来源

|来源|修改前备份|临时现场证据|合计|
|---|---:|---:|---:|
|[九图问题修复](../screenshot-issues-20261115/README.md)|28|2|30|
|[后续关卡同类问题修复](../later-room-defects-20261116/README.md)|39|0|39|
|合计|67|2|69|

- [rollback-snapshots.zip](rollback-snapshots.zip)：保留原项目相对路径的 ZIP，沿用仓库 Git LFS 规则。
- [manifest.json](manifest.json)：每项的 archivePath、用途、原始字节数与 SHA256，以及归档总大小和 SHA256。
- 原批次的 [all-backups.json](../screenshot-issues-20261115/all-backups.json)、[backup-manifest.json](../screenshot-issues-20261115/backup-manifest.json)、[后续批次清单](../later-room-defects-20261116/backup-manifest.json) 和 [transient-cleanup.json](../screenshot-issues-20261115/transient-cleanup.json) 保留其当时的语境。两批 67 份备份均与原清单的 SHA 一致。

归档原始合计 **108,628,896 bytes**，压缩后 **6,827,519 bytes**。归档 SHA256：

```text
0662f27ef4659fe6942cd666c8f9eb7e1399161b111c267b11be01a15ad9cb58
```

67 份修改前备份中，63 份在正式 main 历史中存在对应 Git 内容（按 Git 文本换行规则核对），1 份对应已校验的历史 LFS 实体。另三份旧网页数据未在正式 main 历史中找到同内容，位于本包 later-room-defects-20261116/backup 下的 RoomTerrainLabMiaoda 数据目录：hazards.json、mechanisms.json、unity-baseline.json。保留完整备份组及两份观察证据，便于复核原清单和按文件恢复；本次没有删除展开原件。

五份重复的地形烘焙对照快照、45 份测试存档／锁文件／菜单采样等运行产物未纳入本归档。当前三份字体的动态缓存差异、EditorSettings Play 选项及这些展开材料继续保留在本地，未作为本次业务改动提交。

## 隔离解压与完整性核对

以下 PowerShell 在仓库根目录执行，只解压到一个新的临时目录，不写入当前 Assets、ProjectSettings 或网页源目录。需要本机 Git LFS 提供归档实体；若 ZIP 当前只是文本指针，先取得该归档的 LFS 内容。

```powershell
$historyDir = Join-Path (Get-Location) 'docs/implementation/history-backups-20261123'
$historyManifest = Get-Content -LiteralPath (Join-Path $historyDir 'manifest.json') -Raw | ConvertFrom-Json
$historyZip = Join-Path $historyDir $historyManifest.archive.file
if ((Get-Item -LiteralPath $historyZip).Length -ne $historyManifest.archive.bytes) {
    throw '归档大小不符，请检查是否已取得 LFS 实体。'
}
if ((Get-FileHash -LiteralPath $historyZip -Algorithm SHA256).Hash.ToLowerInvariant() -ne $historyManifest.archive.sha256) {
    throw '归档 SHA256 不符。'
}
$historyExtract = Join-Path ([IO.Path]::GetTempPath()) ('wwh-' + [guid]::NewGuid().ToString('N').Substring(0, 8))
Expand-Archive -LiteralPath $historyZip -DestinationPath $historyExtract
foreach ($entry in $historyManifest.entries) {
    $historyFile = Join-Path $historyExtract $entry.archivePath
    if ((Get-Item -LiteralPath $historyFile).Length -ne $entry.bytes) {
        throw "原件大小不符：$($entry.archivePath)"
    }
    if ((Get-FileHash -LiteralPath $historyFile -Algorithm SHA256).Hash.ToLowerInvariant() -ne $entry.sha256) {
        throw "原件 SHA256 不符：$($entry.archivePath)"
    }
}
$historyFiles = @(Get-ChildItem -LiteralPath $historyExtract -File -Recurse)
if ($historyFiles.Count -ne $historyManifest.archive.entryCount) {
    throw '解压文件数量不符。'
}
Write-Output "69 项校验完成，隔离目录：$historyExtract"
```

解压后的路径例如 docs/implementation/某批次/backup/Assets/...，对应的是历史文档副本的位置；它不会自动恢复到当前 Assets。manifest 中的 archivePath 也不能当作自动写回产品资产的指令。

## 定向恢复边界

1. 先读对应批次的回执、修改清单和后续记录，确定目标文件及需要撤回的具体变化。两份 observed-transient 是当时临时资格／动态字体现场的观察证据，不是应采用的正式产品版本。
2. 对当前目标文件另存原字节、SHA 和相关 meta。场景、Prefab、字体与稳定身份须结合后续编辑复核；此包没有提供每项资源的配对 meta，不得据文件名重建 GUID 或覆盖现有 meta。
3. 在隔离目录比较历史快照、后续版本与当前文件，只合并需要的部分。文件位于 backup 根下、无法直接映射到当前项目路径时，先从原回执确认来源，不猜测目的路径。尤其不能整树覆盖、Git reset，或重跑具有位移／补高等非幂等行为的历史修改脚本。
4. 若要把历史文件重新写回 Unity 项目，先遵守根 AGENTS 指向的当前验证规范和当前用户授权，再进行相应导入、编译或局部验证。此次归档没有改动活动资源或代码，没有新增 Unity 编译、Play 或功能验收。

本次归档在提交前核对 ZIP CRC、全部成员大小及 SHA，并实际隔离解压复核 69/69。原历史验收边界、已知问题和后续升级决定保持原记录。
