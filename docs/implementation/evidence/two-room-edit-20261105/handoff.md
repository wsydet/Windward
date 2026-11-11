# 两份草稿：第一关采用，第二关候选待确认（2026-11-05）

用户上传(8)/(9).json，均基于unity-7e95ecc48bf1071cf0ad。33房草稿不能全量重放。(8)只比已采用JumpMushroom多3检查点和1解锁区平移，所有非机关视觉逐项相同（忽略已登记的unityRuleAsset补正字段）；(9)另含MushroomForest修改。

## JumpMushroom 已保存

官方guard通过、FrameworkScene干净非Play。在独立PreviewScene验证4次平移后，保存正式Scene再重开。检查点恢复位置随根平移，原身份/行为/关联受原生writer保护。18张Tilemap、3个SpriteRenderer逐项相同；地形、两蘑菇、100格隐藏墙、各Portal/Room/Right/2不动。当前快照unity-32752c786775c679d73f。UnityProgress、JumpMushroomResourceMapping、网页baseline/catalog已更新，消费位移，不重放旧稿。

证据：jump-move-preview.json、jump-move-saved.json、jump-before-native.json、jump-after-native.json、jump-native-source.json、jump-adoption.json。其他六关采用JSON不变，23671份其他既有保护资产未变，详见preservation.json。无Unity C#/asmdef修改，无Play或运行通行验收。

## MushroomForest 仅候选，必须先获用户确认

42×48，世界框[63,-2,42,48]。候选candidate-draft.json、candidate-plan.json、candidate-resolved.json与comparison.png。正式Scene未保存，SHA见preservation.json。

- 原框外0.5格定位框实际是空视觉隐藏墙，复用原身份，将逻辑覆盖放到左侧x1/y0、宽6高29，视觉含主体接缝236格；不删原机关再造。
- 候选移除24个远在框外x144.5～151.5/y-90.75～-88.75的临时装饰碎片。它们不是正式新放置。
- 原4个蘑菇保持，候选新增2个向上蘑菇，触发底部中心网页(30,8)/(22,18)，根世界(93,38)/(85,28)，独立稳定ID。用户确认“向右两格”单向平台：网页x13～15/y9，共2格，复用当前原生木平台图。platformCreation仍是候选计划，正式采用必须实例化真实Effector/Collider和登记，不能当纯图块写回。
- 旧mushroom装饰两层不恢复，不影响真实弹射机关。原枝叶与深色森林背景轮廓按整格重建，补单格洞/凹缺，836格主选/变体；10个29形之外的原生特殊片保留指定，不强套错误图。为避免邻域再计算覆盖特殊连接，候选按计算后的manual图形冻结。
- 297个全包围/画外连通内部单格用规范黑填充，保留表面纹理、危险、草皮与玩法布局。碰撞占用不改。

静态预览用真实原生PNG、最近邻与真实尺寸拼接，不是Unity运行截图。隐藏/揭开对照：mushroomforest-candidate.png / mushroomforest-revealed.png。

注意：原空隐藏墙的WindwardSecretWall._visual=null，Composite触发器存在、_fadeTime=1。正式采用时需通过现有公开入口/正常序列化绑定原Tilemap为_visual，检查触发几何和消隐，不能声称空引用已可运行。MushroomForest未采用，不能重放JumpMushroom旧4位移。

## 网页

补齐空视觉隐藏墙的主体融合模式：仍从受信主体图库取图，保留原ID，支持覆盖/移动/Undo/导出；没有原图时原生九宫仍拒绝。未将第二关候选放进采用baseline，未覆盖云草稿。模块定向回归、空墙身份/往返/拒绝检查、typecheck、precommit、Vite构建通过。发布结果待追加。


## 网页发布等待重新授权

本机网页提交2bbe74d已完成（precommit通过），尚未推送或发布。git push提示当前登录与既有credential不匹配；按官方流程执行apps +git-credential-init仍返回token_missing/not logged in。未改remote、未复制token、未切bot或换仓库。下一步走lark-shared split-flow：用户扫码后在下一轮用本轮device code完成登录，再credential-init、push同一提交、release-create并核对finished/commit及线上显示。当前线上仍为86b9f88，不要称第一关网页已同步。

第二关没有写入正式Scene；预览使用真实原PNG，但未运行Unity新机关或新平台，不称触发/单向通行通过。details.png为隐藏/揭开与两处新增机关的细节图。
