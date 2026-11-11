# 37份历史构建的逐包决定

37份完整包和剔除符号/顶层说明后的运行载荷均无相同指纹组；字节不同不等于37套不同玩法，但不能据此认定其中一包可无损替代另一包。当前源码/依赖/关卡已变化，重建不保证复现旧包。**本轮不提出直接丢弃任何独有版本**。建议保留完整去重归档后再清除展开目录；全部未执行。

完整用途/引用/指纹/符号/必要文件检查见[CSV](build-decisions.csv)及build-decisions.json.gz。下面缺项是静态完整性线索，不是运行测试；缺项版本也作为可能的失败原件保留。

|构建目录|MiB|文件|符号文件|引用行|必要文件缺项|决定|
|---|---:|---:|---:|---:|---|---|
|Builds/Windows64/B02-0242|272.45|429|166|7|无|先保留完整档案，再删展开副本|
|Builds/Windows64/E05-0241|270.17|422|166|2|无|先保留完整档案，再删展开副本|
|Builds/Windows64/E05-20261027|270.14|419|166|1|无|先保留完整档案，再删展开副本|
|Builds/Windows64/E05-20261027-Final|270.16|419|166|2|无|先保留完整档案，再删展开副本|
|Builds/Windows64/E05-Closeout|272.17|426|166|5|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-01|186.17|253|4|203|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-02-Development|251.14|415|164|3|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-03-Prepared|251.14|416|164|204|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-04-Delta|234.05|403|164|2|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-06-Scenes|250.96|414|163|0|无|先保留完整档案，再删展开副本|
|Builds/Windows64/S8-20261026-07-DeltaFixed|251.16|415|164|8|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-0243-20261028|277.50|429|166|3714|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-0243-20261028-r2|277.50|429|166|9|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-0243-followup-20261028|277.51|429|166|2897|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-0243-followup-20261028-r2|277.51|429|166|5|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-AllThemes-R2-20261030|277.45|490|166|11|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestBranch-20261029|218.85|395|165|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestCanopy-20261029|219.09|396|166|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestCrown-R1-20261030|219.16|395|165|3|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestEntrance-20261028|218.98|396|166|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestFork-R1-20261029|275.37|441|165|7|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestHub-R1-20261029|275.58|445|165|5|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestHub-R2-20261029|275.58|445|165|5|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestJunction-R1-20261029|275.75|449|165|9|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestJunction-R2-20261030|275.75|449|165|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestRidge-R2-20261029|275.22|437|165|6|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestRidge-R3-20261029|275.22|437|165|3|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestStartup-20261029|219.09|396|166|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestStartup-R2-20261029|275.25|434|166|6|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestWest-R1-20261030|208.35|290|4|2|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-ForestWest-R2-20261030|276.09|454|166|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-RoomCoverage-20261028|275.00|432|166|3|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-RoomCoverage-20261028-r2|274.80|431|165|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-RoomProduct-20261028|274.90|428|166|2|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-RoomProduct-20261028-r2|274.90|428|166|4|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-RoomSizedPorts-R1-20261030|219.32|396|166|5|无|先保留完整档案，再删展开副本|
|Builds/Windows64/Stage2-TravelUpper-R1-20261030|219.12|395|165|4|无|先保留完整档案，再删展开副本|

引用类型包括说明、构建生产代码、启动/复现脚本和历史记录，不把每条提及都等同现行运行依赖。完整行号/文件见[引用动作表](build-reference-actions.csv)。当前Tools/Start-WindwardS8Prepared.ps1等脚本若输入被归档，必须先还原原包路径；不能擅自将它改指另一个exe。目录里的DoNotShip符号也纳入归档，不单独作为垃圾删除。
