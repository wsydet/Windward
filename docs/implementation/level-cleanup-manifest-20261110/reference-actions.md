# 删除前的精确引用改动（尚未执行）

[CSV](reference-actions.csv)和[JSON](reference-actions.json)逐项给出源资产、字段、旧/新GUID及fileID。

1. SummitFwCandidate/Trial.asset及ReverseReviews20261109/R1至R9/Trial.asset，共10份Trial.graph，改指当前Summit_Graph。10个候选RoomDefinition已逐份核对本次导出的全部业务序列化字段相同；候选Graph在Room引用规范化后全部业务字段相同。因此可保留现有隔离配置/证据，删除1张重复Graph和10份重复Room，而无需改能力、连接或Scene。正式Route不变。这10个实际保留入链处理完才能删重复Graph。
2. Approach的IntegerGridV6 ReviewTrials/Forest/FallingMantisApproach/Trial.asset.graph当前指不含Approach的Forest主图，CreateEntry只读预检报`Sequence contains no matching element`。先拟建同目录ReviewGraph.asset，单节点引用原Room、无连接、原稳定身份及原场景保持；再仅绑定该Trial.graph，以原Profile和authoringReview做独立检查。不接正式路线，不借主图新增边。独立图的坐标/入口参数实施前从现有Room与源记录取证，不凭空创建新的玩法数据。

第2项不能视为本轮已修复：文件尚未创建、GUID未生成。其现有场景保护组件引用另一个共享Graph，该引用**保留**；不要借修复查看入口顺便清空sharedGraph。若独立查看需要更多改动，停止该部分并另列方案，不改布局和碰撞。

当前10个保留资产到候选集合的入链均有上述精确动作。虚拟重绑后闭包无删除项；实际资产还没重绑，所以当前不能直接执行删除。Graph重复等价证明在classification-input.json的equivalence/aliases，原始字段证据在business-assets.json。所有.meta/GUID保留，不手写YAML。

等价判断只比较business-assets导出的全部业务序列化字段和对象引用（Graph先规范化Room引用），没有用文件名、修改时间或像素相似度判定。Unity编辑元数据如m_Name/HideFlags不在该业务字段比较内；资产文件和GUID本来就不同，不声称文件字节相等。
