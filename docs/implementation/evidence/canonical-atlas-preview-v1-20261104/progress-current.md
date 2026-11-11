# Windward 主体地形美术整理临时接续记录

## 最新：按系列合并来源图集候选，讨论渲染分层（2026-11-04）

用户要求：先将现有新版瓦片按规则／系列整理为图集，给出预览后再写Unity；同时制定游戏图层规则。本轮已生成图集候选和引用替换计划，**未写入Unity、未改TagManager／C#／Prefab／场景／网页，未改关卡或冻结rooms.json，未删除旧素材**。

图集结果：**15张规则配色图集＋19张手动系列图集＋1张公共共享片，共35张PNG**。每套规则主形、变体与特殊图放在本套图内；手动物件按系列装箱，边饰／悬垂／围栏／彩旗集中杂物图，目前未分类0。公共图只存跨库共用的黑色内部填充和透明占位，避免重复存像素。每个图形保持原尺寸、PPU10、透明边与声明锚点，预留2px透明间隔，不旋转或缩放。

932份不同RGBA图形只存一次，958条逻辑引用全部有图集／rect／Sprite键映射；932矩形裁回逐像素差异0、无重叠、未映射0。Sprite键按逻辑身份稳定生成；实际Unity GUID/fileID在首轮正式导入后记录，不伪造。Multiple、Point、无压缩、无Mipmap、Clamp、FullRect、NPOT None列为未来导入设置；当前没有实际导入。

[图集审阅入口](evidence/canonical-atlas-preview-v1-20261104/index.html)、[35张总览](evidence/canonical-atlas-preview-v1-20261104/previews/all-atlases.png)、[完整切片映射](evidence/canonical-atlas-preview-v1-20261104/atlas-manifest.json)、[逐像素验证](evidence/canonical-atlas-preview-v1-20261104/verification.json)、[Unity替换计划](evidence/canonical-atlas-preview-v1-20261104/unity-replacement-plan.json)、[交接说明](evidence/canonical-atlas-preview-v1-20261104/handoff.md)、[图集映射包](evidence/canonical-atlas-preview-v1-20261104/canonical-atlas-preview.zip)。正式接入时仅重绑新版候选规则／手动Tile／装饰材质Sprite，保留其GUID；旧SourceTile、正式关卡和旧PNG/meta不动。应先检查候选GUID是否已被正式关卡引用，不能绕过保护边界。

图层核对：TagManager当前仅Default Sorting Layer；GameObject Layer另有WindwardPlayer索引8。33个已保存场景1046条显式Renderer排序均为Default，Order混用-5～500；玩家Prefab精灵Order0，主体通常2；风线4、烟尘5等有运行时硬编码。本轮为磁盘和源码核对，不是未保存Editor现场或Play验证。

用户已明确选择：**普通装饰在主体上、玩家下；明确指定的遮挡装饰才盖住玩家**。同一素材可以有两种放置用途，不复制图片。建议世界Sorting Layer从后到前：Backdrop、Background、Terrain、TerrainDecor、WorldObjects、Actors、ForegroundOcclusion、WorldHints；UI保持框架Canvas体系。物理Layer／Mask不与渲染排序混用，也不在本轮改碰撞矩阵。

[图层规范草案](../design/editor/windward-render-layer-rules-20261104.md)记录已确认原则、建议名称与Order、素材角色映射、运行时效果及实施验证。**分两类的原则已确认，具体Sorting Layer名称及子Order仍为提案，未应用。** 当前枝叶工具要求背景与主体同Sorting Layer，正式采用独立层前需更新此校验并通过Unity编译验证；不能只改TagManager。

2556项保护文件变化0。待用户审阅图集和图层方案后，再进入Unity导入／候选引用重绑；本次不重铺关卡、不升级框架、不提交或推送Unity主仓库。全部关卡迁移后再整理并删除无引用旧素材的计划保持。

## 最新修正与汇总：手动分段v2，全部新版图库列图（2026-11-04）

用户指出上一张手动物件示例的切分问题，已修正候选：前景藤蔓为10×20／10×20／10×8三个原像素段；下方枯木仅树木整体为背景，原21／22两片从合并物件拆出为独立前景；原27×4暖色边饰拆为9×4三段。旧合并物件退出当前候选选择表，拆分按原坐标重建均RGBA差异0。原PNG／meta、代码和关卡均未改；此节覆盖下方历史里“21／22随枯木作为背景”的分类。

[修正版分段预览](evidence/remaining-material-production-v1-20261104/segmentation-v2/corrected-segments.png)、[分段与重建记录](evidence/remaining-material-production-v1-20261104/segmentation-v2/changes.json)。源切片处理结论与对象引用已同步更新，当前手动物件／补片记录150项，仍不是150个完整大物件；未替用户在关卡中放置。

新增[全部新版素材总目录](evidence/all-new-art-catalog-20261104/index.html)，逐套展示29形主板、实际十字支路、内角／复合角位置、所有变体和特殊图；手动图库也全部列图。统计按实际catalog读取：**15套29形配色图库＝8主体＋5背景＋2主体覆盖，共435个主形槽位**。紫／粉墙面为同一类的两种配色，因此共14个逻辑规则系列。435不是独立PNG数，像素相同的素材在总目录中共用一个PNG。

- 主体8套：森林Ⅰ、灰绿森林岩石、棕色实心土石、黑底深棕土壁、灰褐土石、冷灰森林岩石、紫灰山顶岩石、walls21暗褐泥土。
- 背景5套配色：枝叶背景、深色森林背景、紫色墙面、粉色墙面、暖色风化。
- 主体覆盖2套：明亮苔草、森林草边，主体＜覆盖装饰＜玩家。
- 前7主体及枝叶背景共8套规则已接入网页／Unity；新增泥土、4套背景配色、2套主体覆盖共7套规则尚为候选。手动森林三装饰与top6已接入；告示牌、14号和本轮剩余物件／补片待接入。

总目录的手动部分包含森林三装饰、top6、5告示牌＋3支杆、14号前置碎屑／独立木块、藤蔓三段、两片前景叶片、枯木、背景根须／枝叶／光点、树木木桩、石头、杂草、边饰／悬垂／围栏／彩旗、主体其他3片、森林12／27特殊片。26及其他重复片复用不重复列图；蘑菇不列新版选择库；平台危险工具与贴纸原用途保留。

逐套数量、接入状态与全PNG见[完整catalog](evidence/all-new-art-catalog-20261104/catalog.json)、[全部新版预览包](evidence/all-new-art-catalog-20261104/all-new-art-catalog.zip)。上轮34张瓦片原图／1487切片与旧Tile／Sprite的处理结论仍全覆盖；本轮只改变物件分段及前后层分类。2556项保护文件变化0，未改关卡、已发布图库或Unity资产；美术人工审阅及候选接入仍待后续。

## 最新完成：剩余候选制作＋全部来源处理结论核查（2026-11-04）

用户授权按既定分类处理尚未处理图片，并在全部处理后核对所有瓦片是否有结论。本轮已完成剩余**候选素材、离线预览及逐片映射**，未改网页／Unity代码、原PNG/meta、关卡、冻结数据或已发布图库，不接入、不发布、不试铺、不Play、不删除旧素材。

新增三套29形候选：**明亮苔草主体覆盖、森林草边主体覆盖、walls21暗褐泥土主体**，各22种真实PNG拼接，共66图案缺形0。覆盖装饰位于主体上、玩家下，无碰撞，内部透明露出底层；29图形＋原始特殊斑块／草边手动共库，未确认的原片不强塞随机池。泥土原11／16为内部变体，其余13原片保留手动；边纹／角部从本材质原方向像素与调色板补绘，保持10×10／PPU10。新增图仍为待人工审阅候选，不能等同无接缝问题或实机通过。

4号grass22全部57片与16号grass1逐像素相同，16号还多10片；本轮统一以16号制作，4号不重复引用或导出。16号43个连接装饰原片、13号30原片全部保留；复杂特殊片不擅自归到自动池。26号9片仅引用现有森林候选；12号3片、27号6片保留独立手动特殊图。

手动物件／补片制作：9号前景藤蔓1、背景光点4、背景枯木／树桩3；10号背景根须3、主体其他3；11号背景枝叶按连通枝叶及小叶尖保留完整像素和源位置；25号上部树木／草边／木桩按原位置组合；20号按石头、杂草、边饰、悬垂、围栏和彩旗分组，与16号石头／杂草汇入同系列。跨类别原切片逐像素分组、完整源位置组合保留；9／10／11／20／25的可见RGBA物件重建差异0。尺寸、PPU、源GUID/fileID、源坐标、透明边与锚点均记录；小补片不当作独立大物件数。

**覆盖核查已闭合：34张瓦片原图、1487个原切片／单图，全部有处理结论；原目录1230个Tile条目（包含187个旧规则登记）均已追溯。1562个Sprite中，1561项来自这批原图，另1项来自既有贴纸图集Stickers/World/export.png，按原样保留处理。包括该图集35片在内，合计35张来源、1522条逐片结论；未匹配／未分类0。** 结论包括候选已制作、已有图库、复用去重、手动特殊片、机关／平台／工具原样保留、蘑菇未来停用。1487不是独立物件数；该范围是当前工作台真实来源及延后片段，不包括全Assets无关美术。

17号蘑菇471原片仅标记后续关卡迁移时停用，原素材、现有关卡和蘑菇机关不改；平台危险工具原用途保留。2556项保护文件变化0，34张源PNG/meta的SHA亦核对未改。素材候选处理结论齐全不表示全部美术已确认、所有新库已接入或关卡已迁移；这些步骤继续按既定阶段执行。

交付：[本轮完整审阅页](evidence/remaining-material-production-v1-20261104/index.html)、[全部34原图覆盖表](evidence/remaining-material-production-v1-20261104/all-source-coverage.json)、[1522项逐片结论（含贴纸保留）](evidence/remaining-material-production-v1-20261104/all-source-slice-decisions.csv)、[1230项旧Tile去向](evidence/remaining-material-production-v1-20261104/legacy-tile-coverage.csv)、[物件映射](evidence/remaining-material-production-v1-20261104/manual-objects.json)、[主体叠加预览](evidence/remaining-material-production-v1-20261104/previews/body-overlay-composition.png)、[待审阅与接续](evidence/remaining-material-production-v1-20261104/handoff-and-issues.md)、[完整素材映射包](evidence/remaining-material-production-v1-20261104/remaining-materials-v1.zip)。上轮三类背景、告示牌、14号候选仍见各自审阅页，原有7套主体／枝叶／top6的已接入状态不变。

下一步以美术审阅及尚未接入的候选库登记为主，全部类别完成后才进入关卡迁移。不能因本次覆盖检查通过就自动重铺关卡或删除旧资源。

## 最新核对：25号拆背景装饰与独立泥土主体（2026-11-04）

用户判断25号walls21一部分背景装饰、一部分泥土主体；已读取真实60×50原图、26个10×10切片／PPU10及全部七套当前主体候选PNG核对。

- **原0～10，共11片：背景装饰。** 包含树冠、草边、树干／枝杈及小木桩等，按完整物件和必要补片整理，主体后方手动放置，无自动29规则；不要把整张混合图集登记成一个物件或一种地形。完整裁切、锚点与补片组合待制作阶段核对。
- **原11～25，共15片：独立的棕色泥土主体材质。** 包含填充与局部边缘，与现有七套主体候选没有RGBA完全一致项，不去重，也不混入已有棕色土石或深棕土壁的随机池。后续建议单独核对连接部位、同部位变体和特殊边缘，再补齐29形候选；当前15片不能宣称已组成完整29套件，不能直接套近似图。
- 泥土原片中的透明缺口先保留，逐一判断外缘／过渡用途后才在候选中处理；不批量填实或改碰撞。旧图、GUID、既有引用与关卡继续保持。正式碰撞和工具接入只在相应实施阶段按实际资产核对。

[用途拆分预览](evidence/final-material-classification-20261104/walls21-role-split.png)、[逐片像素审计](evidence/final-material-classification-20261104/walls21-pixel-audit.json)、[分类与处理建议](evidence/final-material-classification-20261104/walls21-classification.json)。本轮仅核对和记录，不制作新泥土29素材、不改代码、关卡或原图。新增一类泥土的29形为后续建议，尚未制作或接入。

至此此前原图清单的**大类用途已梳理完毕**，但仍有多张混合图集的逐片边界、物件组合、规则补绘、人工审阅及双端接入未完成；不能把分类闭合等同全部素材工作完成。下方“25号未分类”是此前历史，以上述最新记录为准。全部类别制作完成前仍不修改关卡。

## 最新分类：剩余总览①用途确定，12／26／27像素核对（2026-11-04）

用户明确本图素材分类，并停用17号蘑菇装饰。已记录并按原PNG/meta核对森林片段；本轮只分类、去重核对与出对照，不制作新图库、改代码或关卡。

| 原图编号 | 已确认用途与后续处理 |
|---|---|
| 17 mushroom | 不再制作或使用该装饰图集。未来关卡迁移时取消其旧底图用途；现在不删素材／引用，不扩大到蘑菇机关。 |
| 12 forest8 | 3片与forest2及现有七套主体候选均无RGBA完全相同项，保留为独立森林特殊片，不冒充重复图。 |
| 26 forest9 | 9片全部与forest2及当前候选逐像素相同，只复用已有资源，不增加引用副本／随机权重。 |
| 27 froest5 | 6片均非完全重复，保留底边／苔藓特殊片。 |
| 20 top2 | 装饰层；与4／16的石头部分共同整理“石头系列／杂草系列／其他”，按完整物件及零散片区分。 |
| 4 grass22、16 grass 1 | 明亮植被部分归主体装饰层，可覆盖主体、仍在玩家下方，无碰撞。连接型覆盖按29形工作流整理；可独立放置的杂草仍手动，不烘焙到每格；石头拆入石头系列。两图是否重复、配色或变体后续逐片核对。 |
| 13 froest4 | 同为主体装饰层，按29形整理，主体＜覆盖装饰＜玩家；连接按自身层占格，透明内部不改成实体地形填充。 |
| 11 forest12 | 背景装饰，主体后方。 |
| 9 forest10 | 大部分为背景装饰；左侧藤蔓单列前景装饰（原4／6／12／14／20；随枯木悬垂的21／22仍归背景），完整物件边界后续制作时提取。 |
| 10 forest11 | 右上方3片即原0／1／2为主体“其他”，仅手动指定、不加29；其余3～11为背景装饰。当前不自行改变其碰撞或行为。 |

排序只记录相对关系，不写死Sorting Layer／Order；前景藤蔓的玩家遮挡关系在正式接入时按实际层核对。分类确认不等于这些新图库、物件切分和双端接入已完成。

森林片段审计：以forest2全部原切片及七套当前候选PNG进行原生RGBA比对，不旋转镜像、不缩放。26对应forest2原53／50／59／54／51／60／55／52／61，均存在当前候选精确匹配。12最近片仍有28～29／100像素差异；27最近片仍有7～19／100差异，不能按相似风格删除。详见[逐片核对](evidence/final-material-classification-20261104/forest-fragment-pixel-audit.json)、[非重复片对照](evidence/final-material-classification-20261104/nonduplicate-fragment-comparison.png)、[分类记录](evidence/final-material-classification-20261104/classification-decisions.json)。

**本张总览的用途已明确；仍有上一张总览②的25号walls21混合图集未明确分类**（土层／树木／草边等），不能记成所有原图均已分类完成。其余已分类项目的实际制作、审阅、双端登记按后续阶段继续，全部类别完成前不改关卡。蘑菇当前仅标记未来停用，删除仍按“全部关卡迁移并核对引用后再清理”的既定阶段执行。

## 后续阶段计划：全部关卡迁移后整理正式素材并清理旧素材（2026-11-04 用户补充）

用户计划：**关卡全部换用新的瓦片规则后，按照瓦片规则重新处理原素材，再删除老素材。** 此项作为后续执行顺序保留，不因上下文接续而遗漏。

1. 先完成当前各类新瓦片／背景／装饰的整理与审阅，以及需要的网页、Unity工具接入。
2. 后续进入关卡迁移阶段时，以Unity为唯一关卡基准，将全部关卡逐批换用已确认的新规则与对应素材；网页副本保持与Unity一致。迁移应保留roomId、机关、碰撞和玩法布局等约束，记录旧资源到新资源的替换关系及尚未迁移项。
3. **全部关卡完成新规则迁移后**，再按最终规则图形、变体、特殊图和物件分类重新处理原素材，形成正式图集／切片／命名／目录与资源映射。完全相同的像素只保留一个正式资源引用；不同配色、不同图形和仍需手动使用的特殊片继续保留，不为压缩图集而删掉有效素材。
4. 正式素材整理并接入后，核对Unity场景、Prefab、Tile／Sprite、规则资产及网页数据等实际引用，完成旧→新引用迁移和相应验证，再清理已被替代且无剩余引用的老素材。删除前保留可恢复备份与明确清理清单；尚有引用或用途未确认的素材不纳入删除范围。

**当前仅登记计划，不执行关卡迁移、原素材重组或删除。** 当前“先完成所有类别、暂不改关卡”的边界继续有效。实际进入清理阶段时依据届时确认的范围执行，不能把本条未来计划当作现在批量删除老素材的授权；也不扩展为清理草稿、缓存或备份。

## 最新去重规则：相同像素仅排列不同，只引用一个主来源（2026-11-04）

用户明确要求“像素相同，只是排列不同的就不重复引用”。覆盖下方历史“双源引用／别名登记”的计划：

- 深色背景5／7只使用 `bg2-Sheet.png` 主来源；`bg2-Sheet-2.png` 34个重复切片不进入候选资源引用、手动列表、变体权重或后续登记。已从本轮manifest移除aliases，重复源坐标仅保存在独立审计记录，不视为资源引用。
- 枝叶6／15继续共用已有图库；后续新增只用 `froest8 1.png` 主来源，不再为 `froest8.png` 建立重复引用。此前已发布包的历史来源记录不在本轮迁移，不改已采用素材与关卡。
- 14号25～27只保留已有三个candidate ID，移除候选条目内重复源的GUID/fileID；原来源仅放入独立审计记录，不重复导出或登记PNG。
- 21／23颜色不同，不能按“同形状”去重，保留紫／粉两个配色池。

本轮仅修正候选映射、素材包和文档，原PNG/meta、Unity资产、网页代码及关卡均不改，不删除旧素材或迁移旧引用。[去重规则](evidence/backgrounds-signs-wood-v1-20261104/deduplication-policy.json)、[完整候选包](evidence/backgrounds-signs-wood-v1-20261104/backgrounds-signs-wood-v1.zip)。

## 最新制作：三类背景29形、整体告示牌及14号拆分候选（2026-11-04）

按用户确认分类完成本轮**素材候选与映射**，证据入口：[完整审阅页](evidence/backgrounds-signs-wood-v1-20261104/index.html)。没有接入这批新素材到网页／Unity代码，没有改关卡、原图／meta、已发布图库或冻结数据。本轮不发布，待审阅后再按后续要求接入。

| 背景类别 | 原图与配色 | 29主形组成 | 额外保留 |
|---|---|---|---|
| 深色森林 | 5／7同组，两图34切片为同一RGBA集合的不同排列 | 13原生主选＋16补绘；端口修整可追溯 | 17同部位变体、4手动特殊片，共50款；双源GUID/fileID映射 |
| 紫粉墙面 | 21 top3紫色／23 top5粉色，alpha结构逐片相同，保留两套配色池 | 各15原生主选＋14补绘；端口修整可追溯 | 各27同部位变体，共56款／配色，不跨色随机 |
| 暖色风化 | 22 top4 | 1原生内部＋28补绘，原方向轮廓在10px格内组合平移、不缩放 | 43原生局部／双边特殊片全保留，只手动，共72款 |

三类共4套配色图库，原生10×10／PPU10、各自原调色板；透明PNG、29图集、16格图板、原切片、主选／变体／特殊图、CSV及GUID/fileID／坐标／Pivot／调整像素记录均已输出。每套22种实际拼接（四向阶梯／L／T、整块、横竖条、独立、十字、孔洞等），共88图案缺形0，连接中央通路无透明断点；十字四端各10像素RGBA与支路一致。完整边界差异仍记录为美术问题，不能声明所有接缝无色差。29仍非47全覆盖，其余18种明确列出。

暖色原图多为碎片轮廓，补绘比例高，作为重点待审候选，不假称已有原生29套件。源0～43全保留；原2／3／5／6提供四向边色与轮廓。新增内角收口、窄条风化起伏及长边重复感需用户看图反馈。所有原片original目录可对照，candidate修整与新绘分开标记。

18／19告示牌系列：**5个完整牌子＋3支杆原片**。从真实PNG的5个独立连通区域裁切，尺寸40×32／49×32／34×24／49×32／49×32，PPU10，不统一凑格；整体PNG重建原图逐像素相等。映射保留88个原Tile部件引用、源坐标、底部锚点与两支杆接口。3个高差离线预览以两侧10／30px补杆，原post0与6处牌脚接缝颜色一致。3张支杆均保留手动选择；不改文字、不套地形规则。资源注册和场景交互验证尚未执行。

14号拆分：前置碎屑0～5共6张、木块6～24共19张（顶缘5／端面4／木纹10），全部原样透明PNG；背景25～27分别复用已有 `forest-foliage-29.variant.11`／`variant.18`／`interior`，只输出别名映射，不另造重复PNG或增加随机权重。木块物理用途尚未赋值，不擅自设置碰撞；现有Unity／网页catalog未改。

[交接与待审阅问题](evidence/backgrounds-signs-wood-v1-20261104/handoff-and-issues.md)、[背景汇总](evidence/backgrounds-signs-wood-v1-20261104/background-summary.json)、[全部边界检查](evidence/backgrounds-signs-wood-v1-20261104/seam-audit.json)、[整体告示牌](evidence/backgrounds-signs-wood-v1-20261104/sign-family/whole-signs-and-posts.png)、[高差补杆](evidence/backgrounds-signs-wood-v1-20261104/sign-family/height-extension-preview.png)、[14号拆分](evidence/backgrounds-signs-wood-v1-20261104/froest7-split/split-preview.png)、[完整素材映射包](evidence/backgrounds-signs-wood-v1-20261104/backgrounds-signs-wood-v1.zip)。2556项保护文件变化0，另备份本轮8张源PNG/meta并保留SHA；不接触关卡／场景、Play或正式回写，不提交／推送Unity主仓库。

本轮8张原图的候选整理已完成，美术审阅及双端正式接入待后续；剩余待分类制作仍有12张：4 grass22、9 forest10、10 forest11、11 forest12、12 forest8、13 froest4、16 grass 1、17 mushroom、20 top2、25 walls21、26 forest9、27 froest5。全部类别完成前继续不使用新图库修改关卡。

## 最新核对：14号froest7拆为前置补充／木块／枝叶背景别名（2026-11-04）

用户提出14号前几块是前置装饰补充、中间是独立树木块、底部是背景补充。已读取真实froest7.png与meta并按28个原生10×10／PPU10切片核对：

- 原0～5：暗绿色零散碎块，可作为top6同类用途的前置手动装饰补充；与top6没有逐像素相同片，保留自身颜色和来源，不自动混色或改成地形。
- 原6～24：独立木块／树干系列。其中6～10是苔色或风化顶缘，11～14是年轮端面，15～24为横竖木纹。这些顶缘应随木块系列整理，不能只因位于图集上方就全部归到前置碎屑。完整物件边界及是否需碰撞待后续确认，不据此新建主体29套件。
- 原25～27：确实属于前面已制作的枝叶背景；RGBA逐像素匹配froest8 1原11／18／24，分别是已有内部变体／主选。它们不是3个新连接形，也不是3个独立新变体；后续保留froest7来源引用并映射已有图形，不重复增加自动随机权重。

[逐片用途核对](evidence/remaining-art-after-foliage-20261104/froest7-role-audit.json)、[原28片预览](evidence/remaining-art-inventory-20261104/slices/14-1.png)。本轮只核对并记录建议，原图／meta、代码、正式关卡均未改；没有据此执行拆图、接入或发布。

## 最新分类确认：三类背景29形与告示牌系列（2026-11-04）

用户标注剩余总览②并说明“3种背景层的29瓦片”，本轮按图中分组理解并记录为：

| 类型 | 原图编号与来源 | 后续整理方式 |
|---|---|---|
| 深色森林背景 | 5 bg2-Sheet-2.png＋7 bg2-Sheet.png | 一类背景29形，先逐片核对重复、连接部位及表现差异 |
| 紫／粉色墙面背景 | 21 top3.png＋23 top5.png | 一类背景29形，保留两份配色与来源；核对后再确定主选／变体或独立配色模式 |
| 暖色风化背景 | 22 top4.png | 单独一类背景29形，核对已有部位与缺失部位 |
| 告示牌系列 | 18 sigh.png＋19 sign2.png | 18内每块完整告示牌整体手动放置；高度差处用19补接同系列支杆 |

上述背景位于主体后方、无碰撞，按背景自身占格连接；不转成普通主体或使用主体碰撞流程。三类背景不跨类混图。同类原图也不能仅凭相似轮廓直接混入随机池，尤其21／23配色不同，先做真实切片对位、主选／变体及接缝核对，保留全部原特殊图。自动与手动共用后续确认的图形库。

告示牌的“整体”指18图集里的每块完整牌子，不是整张图集作为一件，也不是88个切片各当一块牌子；19是可接长的支杆补片。后续核对完整牌子边界、原有短支杆、锚点、支杆衔接点及高度差组合，不烘焙成地形、不套29形自动规则；具体前后遮挡与支杆组合细节尚待实际素材核对。

本轮仅更新分类记录、清单和审阅页；尚未制作这三类背景的新29形、补绘或接入，不改代码、原素材或关卡。20张未完成原图数量不变，其中这7张已明确分类，其他13张继续待判断。[分组决策记录](evidence/remaining-art-after-foliage-20261104/background-sign-decisions.json)。5／7、21／23的同类分组来自对用户“三类”与图中圈选的对应理解，不等同已经验证两图是逐像素变体。

## 最新：枝叶／top6已发布回读，剩余20张原图待用户判断（2026-11-04）

用户已明确允许推送 `f27c05a` 至现有妙搭网页仓库origin的sprint/default并发布现有关卡工作台；上轮自动审批阻挡已由本次明确授权解除。推送成功，无额外源码修改。发布 `7704279600495086783` **finished**，commit精确匹配 `f27c05a55cd3ece583258fb8231df459fd9eb5be`，error_logs空，线上入口仍为 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 ，没有调整既有访问权限。首次推送连接停滞，中止后对同一目标设置网络停滞超时重试成功，没有改远端或绕过发布链路。

[发布回执](evidence/foliage-layered-v1-20261104/release.json)、[线上核对](evidence/foliage-layered-v1-20261104/online-validation.json)、[线上截图](evidence/foliage-layered-v1-20261104/online-selector.jpg)。新开线上页面确认枝叶29形16＋1＋12、内部4款、4特殊图、top6五款；背景／顶层分别选中各自独立层，自动笔刷和手动选择切换正常、缺图0、浏览器无error。只展开与选图，没有画布绘制、云端草稿保存或导出；进入页面前后的修改数保持一致。资源包仍为原有5包＋本次49项包，不更改冻结rooms.json。

**网页发布与入口核对完成；不代表关卡实机或美术人工验收通过。** Unity没有新修改或操作，继续沿用上轮已验证的候选资产与编译结果；没有Play、场景绘制、回写或Unity主仓库提交／推送。

本轮已从剩余23张中排除完成的6／15枝叶与24顶层，得到 **20张原图、1147个原切片**；平台／危险／工具另5张27片保持，不参与后续普通素材整理。切片数不是独立物件数。范围仍为此前真实Tile/Sprite追溯清单，不声称全Assets无关资源都扫描完成。

- 第一张总览（11原图）：4 grass22(57)、9 forest10(25)、10 forest11(12)、11 forest12(48)、12 forest8(3)、13 froest4(30)、16 grass 1(67)、17 mushroom(471)、20 top2(78)、26 forest9(9)、27 froest5(6)。
- 第二张总览（9原图）：5 bg2-Sheet-2(34)、7 bg2-Sheet(34)、14 froest7(28)、18 sigh(88)、19 sign2(3)、21 top3(42)、22 top4(44)、23 top5(42)、25 walls21(26)。froest7／walls21混合图集继续逐块待判断，不能统归装饰；top3／4／5用途待用户确认。
- [当前剩余原图审阅页](evidence/remaining-art-after-foliage-20261104/index.html)链接每张原图与全部编号切片；[总览①](evidence/remaining-art-after-foliage-20261104/remaining-1.png)、[总览②](evidence/remaining-art-after-foliage-20261104/remaining-2.png)、[当前清单](evidence/remaining-art-after-foliage-20261104/manifest.json)。只读取原PNG生成整数倍最近邻预览，未制作这20张的新素材，也未替用户决定用途。

下一步等用户根据编号判断这些原图的用途和处理顺序。全部类别完成前继续不修改任何关卡。下面“线上待确认／未推送”是上轮历史，以上述finished回执为当前状态。

## 最新：枝叶背景29形与top6顶层装饰完成本地接入（2026-11-04）

本节覆盖下面分类阶段的“待整理／未接入”。用户授权制作和双端图库接入，继续要求先完成所有素材再改关卡。**本轮没有绘制任何关卡、创建场景对象、Play、导出冻结数据或保存云端草稿。网页本地接入已完成，线上推送／发布待明确确认。**

- 两张枝叶图 `Level/Level-Forest/froest8 1.png` 和 `Tile/froest8.png` 的整体PNG不同，但27个切片RGBA逐一相同，排列不同；已按真实像素对位，共用一套背景图库，双源GUID/fileID均保留，不能算54个独立变体。
- 背景 `forest-foliage-29`：29主形＝13原生主选＋16新增；10个原生同部位变体；4个额外局部片段仅手动，共43款。内部主选24，变体7／11／18；顶部变体23；底部15／22；左边20；右边8／25；右下内角16；特殊片段17／19／21／26。原27切片全部保留。
- 新图保持10×10、PPU10、中心Pivot及原调色板，只组合原方向像素；不旋转镜像、不模糊缩放。补齐8种细条／独立／十字与8种复合角。十字mask15与内部mask255不同，十字中心接上四条支路实际拼接；8处连接80对RGBA边界像素一致。叶尖和边缘透明保留，不能用实体漏点统计误判枝叶。
- `top6.png`原5片：顶层手动装饰，原Sprite引用，固定外观，无自动规则／碰撞／旋转镜像，不与背景随机池混用。
- 网页背景按独立层同组占格求29形并稳定随机；手动指定同库主形、变体和4特殊图。顶层只手动。虚拟空图层读取实际主体排序再分前后，不改rooms.json或既有item；旧装饰默认目标排除这两个专用层，旧索引及7主体组不变。
- Unity菜单 **Windward/关卡/枝叶背景与顶层装饰**；新增候选根 `Foliage29_20261104`／`TopFragments_20261104`。枝叶64自动种子＋43固定手动，顶层5固定Tile＋5装饰材质。绘制默认关，显式绑定独立目标Tilemap，核对同Grid、无碰撞、格尺寸／中心锚点与实际排序，不自动改场景。
- 明确回写入口为 `WindwardLayeredDecorations.ResolveDraftTile`，支持背景及顶层TileBase；旧主体入口的EmberTerrainTile返回类型不支持top6，须显式分流，详见接续说明。当前未做任何关卡回写。
- 22种实际PNG离线拼接含四向阶梯／L／T、整块、横竖条、十字与孔洞，缺形0。网页16384规则检查、Unity16384自动／11008手动检查、1856组JS/C#一致，旧数据及主体／碰撞隔离检查通过。Unity重复登记保留ID／GUID；主动MCP编译已确认MVID `d991f89d-4865-42fe-90f6-5d0991b7ad1e`，编译／导入结束、Console无error，FrameworkScene无脏标记。
- 网页type:check、precommit、Nest／Vite生产构建通过，本地UI确认16＋1＋12、内部4款、顶层5款、缺图0／浏览器error空；只选图。独立网页提交 `f27c05a55cd3ece583258fb8231df459fd9eb5be`，工作区干净。49项素材包已上传（43枝叶＋1诊断＋5top6），SHA256 `63e5da58efaefb434ad0fc50687d89f8122f92874590d31dc27cdc1ea8af11f5`。
- 推送 `origin sprint/default` 被自动审批拒绝：要求核实远端、分支及发布授权；没有重试或绕过。远端为既有妙搭Git `https://miaoda-git.feishu.cn/apaas4.0/-/t_TWds4TOW/code_FwFDYYIIT9mZ.git`，应用 `app_17hb7jtcyk3`。**未推送、未创建新发布，线上仍为上一版本。** Unity主仓库无提交／推送。
- 2556项旧资产／原图及meta／正式场景／冻结数据保护核对，变化0。美术人工审阅仍待反馈：细条重复感、复合角剪影与原边缘变化可微调。29形不覆盖47形，其余18种保持诊断。实际Unity绘制、Undo、相机遮挡和回写验证遵照“不改关卡”约束延后，不能声明实机验收完成。

交付：[完整审阅页](evidence/foliage-layered-v1-20261104/index.html)、[双端接续说明](evidence/foliage-layered-v1-20261104/integration-notes.md)、[完整素材／映射包](evidence/foliage-layered-v1-20261104/foliage-layered-v1.zip)。证据包含原PNG/meta备份、双图27对引用、逐片映射、29位置图、变体／特殊图、22拼接、分层叠放、top6五图、本地UI、编译与双端检查。下一步先审阅本套，再继续其余装饰与片段；全部类别完成前仍不改关卡。

## 最新用户确认：枝叶为29形背景装饰，top6为前景装饰（2026-11-04）

用户圈出原图编号6、15、24，明确上下层用途。本节覆盖下方盘点中的“待确认”分类；目前只更新分类与接续，不代表已完成素材或双端接入。

| 原图 | 原片 | 已确认用途 | 连接／放置方式 | 渲染位置／碰撞 |
|---|---:|---|---|---|
| `Level/Level-Forest/froest8 1.png`（编号6） | 27 | 枝叶背景装饰 | 按29形整理；自动与手动共用图形，主选／变体关系待对位核对 | 主体后方；无碰撞 |
| `Tile/froest8.png`（编号15） | 27 | 枝叶背景装饰 | 同上；核对两图同部位后决定主选和变体，不按文件名直接合并或删图 | 主体后方；无碰撞 |
| `Tile/top6.png`（编号24） | 5 | 暗色碎屑顶层装饰 | 手动指定放置，无自动连接规则 | 主体前方；无碰撞 |

这里的29形是**背景装饰自己的连接规则**：按背景装饰图层的同组占格选图，不按主体占格强制生成，也不调用主体自动补实体碰撞的流程。保留独立图层、独立放置／擦除和手动指定外观；背景可被主体自然遮住，top6在主体前覆盖显示。正式接入时读取实际Sorting Layer／Order再映射此相对顺序，不凭空写死层号；不自动放置到任何关卡。

本轮同步更新[素材清单](evidence/remaining-art-inventory-20261104/manifest.json)、[三项分层决策](evidence/remaining-art-inventory-20261104/layer-decisions.json)、总审阅页与6／15／24详情、CSV；原PNG、GUID、Sprite引用、代码和关卡均未改。更新前记录保留于 `.utmp/decoration-layer-classification-20261104`。

## 最新：剩余图集全部列图审阅（2026-11-04）

用户要求“我们来看剩下的图是什么，都列出来看看”。本轮仅盘点和生成预览，不制作新艺术、不接入规则、不修改Unity或网页代码、不修改或试铺关卡。

范围为冻结工作台目录的Tile/Sprite引用追溯到真实PNG／meta，取各同源原图全部切片，再加froest5／forest9／forest8三组已延后的片段；排除已完成主体和forest2三套装饰。**23张待审阅原图，1206个原切片；另列平台／危险／工具5张原图27片只作保留，共28张／1233片。切片格数不等于独立物件数。** 本清单是当前工作台素材范围，不声称扫描全Assets所有无关图。

- A：剩余边缘片段与top2，4张／96片：froest5(6)、forest9(9)、forest8(3)、top2(78)。
- B：草皮、枝叶、枯木与蘑菇，9张／764片：grass 1(67)、grass22(57)、froest4(30)、froest8(27)、froest8 1(27)、forest10(25)、forest11(12)、forest12(48)、mushroom(471)。froest8与froest8 1两张并非逐像素相同，不直接去重；mushroom是大蘑菇组合切片，不能把471个小格当471个独立物件。
- C：告示牌及支杆，2张／91片：sigh(88)、sign2(3)，后续按完整物件与锚点整理。
- D：混合图集，2张／54片：froest7(28)、walls21(26)。含土层、木纹、木块、树木等，**尚待逐块核对主体／物件／背景用途，不能统称装饰，也不能因前面主体套件完成而漏掉潜在地形部分**。
- E：背景、岩壁与暗色片段，6张／201片：bg2-Sheet(34)、bg2-Sheet-2(34)、top3(42)、top4(44)、top5(42)、top6(5)。前两张为深色背景；top3～6先列待用途核对，不直接归为新的主体材质。
- F／G：平台platform(7)、危险ci(10)／danger(8)、工具Whitebox(1)／tempTile(1)，原用途、引用与行为保持，不改造普通地形。

[全部原图与逐片审阅页](evidence/remaining-art-inventory-20261104/index.html)、[23张原图总览](evidence/remaining-art-inventory-20261104/all-remaining-overview.png)、[原图清单](evidence/remaining-art-inventory-20261104/sources.csv)、[1233项逐片坐标与来源](evidence/remaining-art-inventory-20261104/slices.csv)、[完整manifest](evidence/remaining-art-inventory-20261104/manifest.json)。每张原图有独立详情页、完整原图预览及全部编号切片页（共38张切片预览）；复制原PNG/meta作只读对照，原文件SHA核对未变。旧1079号为top6_1的派生裁剪，不另算一张新原图。

前一轮“七套主体候选完成”仅指已识别的完整主体套件，不表示上述混合素材或背景候选中的每格用途已全部确认。接下来依据这批原图审阅决定拆分，继续不动关卡。

## 当前执行顺序：先完成剩余4张原图中的主体（2026-11-04）

用户明确要求先完成 `rocktile1.png`、`froest6.png`、`top1.png`、`top2.png` 四项主体，**最后再处理装饰和零散片段**。按此顺序逐项核对真实切片、制作29形及变体／特殊图、离线拼接和双端图库接入。`top2.png` 中混有的装饰先保留并列入后续清单，不在本阶段制作装饰套件。`froest5.png`／`forest9.png`／`forest8.png` 等零散片段同样延后。全部类别完成前继续不改任何关卡、不试铺候选场景、不覆盖冻结数据。

本阶段开始前进度备份：`.utmp/remaining-four-terrain-20261104/progress-before.md`。四张原图已核对，实际得到三套完整主体候选；`top2.png` 的旧主体分类需要纠正，不能为凑第四套而把装饰重新设计成地形。

### 本轮素材与接入进度

证据目录：[本轮审阅入口](evidence/remaining-four-terrain-29-v1-20261104/index.html)。所有原图／meta备份、原切片、GUID/fileID、有效Pivot、原登记编号及新切片映射均保留。94张主体原切片在候选中的RGBA逐像素与源图一致。

| 原图 | 新图库 | 主形与原片保留情况 | 可选总数 |
|---|---|---|---:|
| rocktile1.png（25片） | 灰褐土石 `grey-earth-29` | 21原生主形＋8补绘复合角；4双内角仅手动 | 33 |
| froest6.png（25片） | 冷灰森林岩石 `cool-forest-rock-29` | 21原生主形＋8补绘复合角；4双内角仅手动；不混入已完成灰绿岩石的随机池 | 33 |
| top1.png（44片） | 紫灰山顶岩石 `purple-summit-29` | 25原生主形＋4补绘；15同部位变体；4双内角仅手动 | 48 |
| top2.png（78片） | 本阶段不新建29形自动图库 | 旧规则登记的9片均为透明紫色悬垂片；余为草植、散石、边饰、旗帜等，全部保留到装饰／片段阶段 | — |

紫灰山顶已有的7张复合角直接复用：mask39→原42、27→19、141→39、78→29、139→28、77→40、23→41；只补mask46右侧外露＋左下内凹。另补原黑色内部填充、四边封闭独立块、四支路十字。4双内角原14／15／23／24只进手动特殊图，不作为单侧边缘变体。15个变体分属顶部、底部、左壁、右壁、右下角、竖中、横中。

三套均为原生10×10、PPU10、有效中心Pivot。20张新增图仅使用各自原调色板与原方向像素，无旋转、镜像或模糊缩放。每套22种真实PNG离线拼接，共66种，缺形0、内部透明漏点0；另有紫灰山顶84格稳定随机变体拼接图。边缘颜色差异仍在verification中记录，不能当作美术人工通过。

`top2.png` 的9项旧登记是原4／5／6／7／8／9／19／20／21，每片不透明像素仅17～38／100；原62虽为不透明石块切片，也不构成完整连接套件。见[逐片分类核对](evidence/remaining-four-terrain-29-v1-20261104/top2-audit.json)、[原78片审阅](evidence/remaining-four-terrain-29-v1-20261104/top2-source-review.png)。旧地形分组、引用和已采用关卡保持，不在本轮迁移其用途；装饰阶段再整理手动图库。

Unity新增候选目录 `GreyEarth29_20261104`／`CoolForestRock29_20261104`／`PurpleSummit29_20261104`；共用选择器扩为七套。主动MCP编译已确认revision `terrain-suites-20261104-r4`、新MVID `75b436fb-4f93-43c9-a994-e369cddb396d`加载，编译／导入结束且Console无编译错误。[资产验证](evidence/remaining-four-terrain-29-v1-20261104/unity-validation.json)：192个自动种子、114个固定手动资产，49152次自动、29184次手动求值通过；5568组JS／C#结果一致；114张Sprite为10×10／PPU10／中心Pivot／Point。各套代表自动与手动资产重复Upsert保持ID／GUID。三个长登记调用曾未返回结果，但后台生成完成后已核实97／97／112资产及规则，不盲目重跑；Console的8条warning均为MCP WebSocket传输提示，当前连接恢复、无error。只打开图库，FrameworkScene未脏、无关卡试铺或Play。

网页按已发布四套和三装饰之后追加三套，旧索引和旧套件输出保持。三个新套件各16384组规则／种子检查通过，变体可达、跨套手动拒绝、JSON回读稳定；隔离UI三组16＋1＋12、缺图0、山顶上沿4款可选，未画关卡或保存草稿。type:check、precommit、nest／vite生产构建通过。117项独立素材包（114可选＋3诊断）已上传；原1896／92／34／79项包不变。独立网站提交 `7c165bbc25f4bcb992ec58e6590f2397630841ec` 已推送，发布 `7704257693690744080` finished、commit匹配、error_logs空，见[发布回执](evidence/remaining-four-terrain-29-v1-20261104/release.json)。[线上回读](evidence/remaining-four-terrain-29-v1-20261104/online-validation.json)确认三套16＋1＋12、缺图0、上沿4款与4额外图可选、指定14号切manual且选中、browser error空；[截图](evidence/remaining-four-terrain-29-v1-20261104/online-selector.jpg)。只选图，没有绘制、导出或保存云端草稿；公开权限保持。Unity主仓库没有提交推送。

本轮四项核对及可用主体制作／双端接入完成，共计七套主体候选图库。**美术人工审阅仍待用户反馈**，规则求值通过不等于接缝颜色或重复感已被采纳；29形依旧不是47形全覆盖，其余18种连接保持明确诊断，不近似兜底。[1700项保护核对](evidence/remaining-four-terrain-29-v1-20261104/protected-files.json)变化0，涵盖旧图库、正式场景、冻结数据及本轮四张原图／meta。

审阅入口：[三套概览](evidence/remaining-four-terrain-29-v1-20261104/three-main-terrain-overview.png)、[完整29形与拼接页](evidence/remaining-four-terrain-29-v1-20261104/index.html)、[完整像素素材包](evidence/remaining-four-terrain-29-v1-20261104/remaining-four-terrain-29-v1.zip)。下一阶段整理装饰和零散片段（含top2全78片、froest5／forest9／forest8等），**在这些类别完成之前仍不使用新图库修改关卡**。

## 历史：rocktile2 两种主体表现（2026-11-04，候选素材及双端接入、修正版上线回读完成）

继续遵守：**全部类别完成后，才尝试新规则修改关卡；当前不试铺任何关卡。** 本轮原图为 `Assets/GameResource/Levels/Mountain/Tile/rocktile2.png`，90×70、60张原生10×10切片、PPU10、中心Pivot。按实际像素分开整理两组，禁止跨组随机混图，全部60张保留。

- **棕色实心土石 `earth-stone-29`**：原片0～23及26～30共29张；21张原生主形＋8张新增复合角，另8张原特殊过渡只手动指定，共37张可选图。原片4在内角用途下的(0,0)透明漏点仅在候选副本修为原内部棕色；原PNG／meta不改。
- **黑底深棕土壁 `dark-earth-29`**：原片24、25及31～59共31张；20张原生主形＋1张新独立块＋8张新复合角，另11张同部位变体，共40张可选图。左壁42主选、24／31变体；右壁44主选、25／32变体；内部43主选、40／41／54／55／57／58／59变体。黑色是原生不透明填充，不能当透明装饰。逐像素复查已纠正窄条：十字39、竖中47、竖下56、横中50、横右49，原39不能误归竖中；新增的是四边封闭独立块。原错误映射素材包与发布仅留历史，不作为当前入口。
- 两组均按29种共用图库语义：自动按连接形状稳定随机，手动固定同库图形／变体；额外特殊图不自动随机。29种仍不等于47种规范化邻域全覆盖。
- 候选目录：[审阅入口](evidence/rocktile2-29-v1-20261104/index.html)。各组有完整29使用位置图、原片角色表、变体／特殊图、四向阶梯、L／T转折，以及22个真实PNG拼接图。44个离线图形缺形0、内部透明漏点0；不代表接缝色差／重复感已获美术确认，也不代表关卡实机验收。
- 新图只组合本组原方向边纹／内角像素，保持原调色板；无旋转、镜像、模糊缩放。原图及meta备份、每张来源GUID/fileID、逐像素修整、切片坐标见各组manifest与CSV。
- Unity只新增 `EarthStone29_20261104`／`DarkEarth29_20261104` 候选目录，通用选择器扩为四组；网页在已发布森林Ⅰ／装饰／森林岩石之后追加，保护旧索引。
- [Unity验证](evidence/rocktile2-29-v1-20261104/unity-validation.json)：两组各64自动种子资产，手动37／40资产；32768次自动求值、19712次手动固定求值、3712组JS／C#稳定随机结果一致。PPU10、10×10、中心Pivot、Point均核对；代表Upsert保持ID/GUID。主动MCP编译后已加载MVID `1d67f583-7164-409e-af58-d4d81882ae2d`，编译／导入结束；Console无error，登记期间4条MCP WebSocket连接警告，连接已恢复。修正PNG后再次MCP资产刷新和土壁16384次求值通过，场景无脏标记。
- [网页检查](evidence/rocktile2-29-v1-20261104/web-validation.json)：旧索引／旧套件输出不变，两组所有变体可达、跨套手动拒绝、保存回读稳定；隔离UI确认16＋1＋12、土石8张特殊图、土壁内部8款可选、指定40号切手动，未点画布／保存云端草稿。type:check、precommit、nest／vite生产构建通过。
- [保护核对](evidence/rocktile2-29-v1-20261104/protected-files.json)：1118项包含既有三套资产、正式场景／冻结数据、原图／meta，变化0。[修正版素材上传](evidence/rocktile2-29-v1-20261104/upload.json)为79项（77可选＋2诊断），SHA256 `1579e3caf173b4781841165cefc349ade6cadcecfda03a24dab08849ae78d496`；原1896／92／34项包保留。
- 修正版网站提交 `8fe5a795a5be3f062589aae91dd27f19ea8a44ca`，发布 `7704252082953850105` 已finished、commit匹配、error_logs空；[发布回执](evidence/rocktile2-29-v1-20261104/release.json)。线上回读确认两组16＋1＋12、土壁内部8款、土石额外8张、缺图0、浏览器error空，[线上验证](evidence/rocktile2-29-v1-20261104/online-validation.json)及[图库截图](evidence/rocktile2-29-v1-20261104/online-selector-top.jpg)。只选图／变体，没有画布绘制或保存云端草稿；现有公开入口及权限保持。前次发布 `7704250998588050707`／提交 `5659d70` 为窄条映射纠正前历史，不作为最终交接版本。没有提交或推送Unity主仓库。
- 本轮候选制作与工具接入完成，**美术人工审阅仍待用户反馈**。29形不会自动近似替代其余18种邻域；原特殊图均保留。完整[像素素材／预览包](evidence/rocktile2-29-v1-20261104/rocktile2-29-v1.zip)，新增图、窄条重复感和接缝颜色差异可继续按反馈微调。

下一类预定 `rocktile1.png`（25张），之后核对 `froest6.png`、`top1.png`、`top2.png` 及零散片段。不得因本轮制作而修改正式房间或冻结rooms.json。

当前总计：**四组29形主体候选图库（森林Ⅰ、灰绿色森林岩石、棕色实心土石、黑底深棕土壁）及森林Ⅰ三套独立装饰均已接入网页／Unity。先完成所有瓦片类别，之后才尝试修改关卡。本轮没有关卡试铺或布局替换。**

## 历史：上一类灰绿色森林岩石的完成记录（2026-11-04）

用户最新要求：“继续下一类瓦片，我们完成所有瓦片后才会尝试使用新规则的瓦片来修改关卡”。此约束覆盖下方历史里逐类还原房间的计划。**全部主体类别、各自独立装饰／特殊片段完成前，不试铺、还原或替换任何网页／Unity关卡；本轮也不在Unity候选场景试铺。** 当前只做像素候选、离线拼接、图库／规则资产登记及编辑入口。

下一类选定 **灰绿色森林岩石**，旧组 `5259c224`，真实来源 `Assets/GameResource/Levels/Mountain/Tile/froest6 1.png`（原生90×30，25个10×10切片，PPU10，alignment0有效中心Pivot）。旧登记20张，另5张未登记，但25张全保留。之所以没有照旧编号直接处理“森林地形2/3”，是因为原froest5只有6张细苔藓底边、forest9只有9张竖向片段；它们不构成完整基础地形，独立保留待后续整理，不合并进森林Ⅰ或本套。

本套内容：

- 29种主选 = **21张原片直接复用＋8张新增复合转角**。基础17（按图板顺序）对应原片 `1,2,3,0 / 10,11,12,9 / 19,20,21,18 / 22,23,24,8`，十字中心为原片17，100像素不透明，与内部填充原片11明确区分。
- 4单内角原片 `14/13/5/4` 对应左上／右上／左下／右下缺斜角，不重新绘图。
- 8复合转角从本套原方向边纹和原方向内角的石纹／阴影像素组合补绘，保留外露边最外2像素，不旋转或镜像图片、不新增颜色、不从森林Ⅰ借图。
- 原片 `6/7/15/16` 是额外双内角，分别保留为手动特殊图（诊断mask63/207/111/159），不挤进29种自动规则。
- 总可选图 **33张**，目前每个主选形状只有一款，没有已确认的同部位变体，不以不同连接部位冒充随机变体。自动仍保留稳定种子语义，未来可增加真实同部位变体。
- [完整29使用位置索引](evidence/forest-rock-29-v1-20261104/previews/full-29-use-index.png)、[原25张](evidence/forest-rock-29-v1-20261104/previews/source-25.png)、[新增8张](evidence/forest-rock-29-v1-20261104/previews/new-8.png)、[4张额外手动图](evidence/forest-rock-29-v1-20261104/previews/manual-specials.png)。
- [四向阶梯](evidence/forest-rock-29-v1-20261104/previews/stairs-four-directions.png)、[四向L转折](evidence/forest-rock-29-v1-20261104/previews/l-bend-four-directions.png)、[四向T转折](evidence/forest-rock-29-v1-20261104/previews/t-bend-four-directions.png)。22个离线图形均按真实邻域选PNG拼接，缺形0、内部透明漏点0；原边纹颜色变化作为诊断保留，不能据此声称所有接缝颜色完全一致或美术已人工通过。
- [尚需审阅与待追加变体](evidence/forest-rock-29-v1-20261104/issues.md)：窄条只有原生单款，长条重复感及8张复合角观感留作美术审阅；不把规则求值通过等同关卡实机验收。
- [审阅页](evidence/forest-rock-29-v1-20261104/index.html)、[原图到新图映射](evidence/forest-rock-29-v1-20261104/source-to-candidate.csv)、[29项切片映射](evidence/forest-rock-29-v1-20261104/manifest.json)、[原生PNG包](evidence/forest-rock-29-v1-20261104/forest-rock-29-v1.zip)。

双端接入已完成并上线回读。图库ID `forest-rock-29`，版本 `forest-rock29-20261104-r1`，Unity目录 `Assets/Game/Development/Windward/ForestRock29_20261104`；通用窗口切换森林Ⅰ／森林岩石，两套同库自动／手动选择语义一致。网页新套件在已发布森林Ⅰ及三套装饰**之后**追加，避免改变已有新稿数字索引；同时保留稳定suite/shape/variant身份。新34项存储包含33张可选图＋红叉诊断，作为独立补充包，旧1896及92项包不变。

验证入口：[Unity本轮编译](evidence/forest-rock-29-v1-20261104/compilation.json)与[资产求值](evidence/forest-rock-29-v1-20261104/unity-validation.json)，MVID `992d459b-4def-4090-ae12-602b056ada62` 已加载，非编译／导入状态后Console无error/warning；64自动资产×256=16384输入、33手动×256=8448固定输出均通过，代表资产Upsert保持ID/GUID。新33张Sprite全部10×10、PPU10、中心Pivot、Point。窗口 `Windward/关卡/森林岩石·29种瓦片` 已打开，场景绘制关闭。

[网页多套兼容检查](evidence/forest-rock-29-v1-20261104/web-validation.json)：旧已发布地形／装饰数字索引保持，森林Ⅰ输出不变，跨套手动选择拒绝，新套件保存回读及特殊图固定通过；[本地UI](evidence/forest-rock-29-v1-20261104/ui-validation.json)确认16＋1＋12位置、4额外图和两套切换，图片缺失0、browser error空；只选图没有绘制。[保护检查](evidence/forest-rock-29-v1-20261104/protected-files.json)确认第一类资源和344项正式场景／冻结数据无变化。type:check、precommit及生产nest/vite构建通过。

34项独立素材包已上传，[回执](evidence/forest-rock-29-v1-20261104/upload.json)，旧1896及92项包均保留；新增包SHA256 `108f661886d12707cbbc4123fc346b9bf7e4ddc01da78b6c01eca8cdcc707603`。后端只追加补充包，原包指纹与路径不变。

网页独立仓库提交 `7888c857d0ebe8339ec7c1ad3d5e12b4c9767324`、发布 `7704243165444230421`，release-get返回finished、commit一致、error_logs空，[发布回执](evidence/forest-rock-29-v1-20261104/release.json)。线上已确认16＋十字1＋12转角、4额外手动图、无缺图，特殊图6号可切manual、浏览器error空：[线上验证](evidence/forest-rock-29-v1-20261104/online-validation.json)、[截图](evidence/forest-rock-29-v1-20261104/online-selector.jpg)。入口仍为 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 ，选择“森林岩石 · 29种（新版）”。只选图，没有绘制或保存云端草稿。

线上初次载入曾等待较久，最终完成；相同生产构建在隔离本地读取1896＋92＋34三包及全部目录通过。此初载等待保留观察，没有把空日志当成功，也没有改框架加载逻辑。

下一类默认先整理 `rocktile2.png` 的全部60张真实切片，区分主体、装饰与特殊图后再制作；**不改关卡**。森林岩石的8张复合角观感和单款窄条重复感仍可按用户反馈微调，不把资源接入当作美术最终采纳。

本轮检查仅限：离线PNG拼接、多套目录和旧索引兼容、Unity编译及规则资产求值。**没有关卡试铺／碰撞现场改动／Play**。Unity和网页关卡应用验收按用户新顺序延后。

后续类别跟踪（按真实素材套件判断，旧10组不等于10套完整基础材质）：

| 来源 | 当前状态 |
|---|---|
| forest2.png | 森林Ⅰ及三套装饰已完成、双端已接入 |
| froest6 1.png | 本轮灰绿色森林岩石：29＋4特殊图；双端接入及上线回读完成 |
| rocktile2.png | 本轮已分两组完成29形候选及双端接入；60张原片全保留，见顶部最新接续 |
| rocktile1.png | 本轮完成灰褐土石29形＋4额外图，33可选；双端已接入 |
| froest6.png | 本轮完成冷灰森林岩石29形＋4额外图，33可选；25原片全保留，双端已接入 |
| top1.png | 本轮完成紫灰山顶29形＋15变体＋4额外图，48可选；双端已接入 |
| top2.png | 分类核对完成：旧9项为悬垂片，78原片保留，留到装饰／零散阶段；不强行制作主体29形 |
| froest5.png | 6张细苔藓底边，保留独立片段，待整理 |
| forest9.png | 9张竖向岩壁片段，保留独立片段，待整理 |
| forest8.png | 3张局部片段，待整理 |

## 已完成：森林Ⅰ与三套装饰（历史接续）

**CLI最新纠正：凭据没有缺失，也不需要重新扫码。** 在沙箱外执行同一profile的 `lark-cli auth status --json --verify` 后，bot/user均available且verified；原授权含spark:app:read/write、offline_access，允许自动刷新。之前沙箱读不到Windows凭据管理器，所以误报token_missing／missing client_secret。后续涉及CLI凭据的业务命令使用获准访问Windows凭据管理器的执行环境，不创建新应用、不切身份、不重置Secret、不把密钥写入日志。用户无需补配置或发Secret。

92项素材包已上传成功，[回执](evidence/forest1-decorations-v2-20261104/upload.json)，bucket/path已填入后端。独立网站提交 `29822f9d722404051c01476a6d54d5e07dc6cbb7` 已推送sprint/default；发布 `7704236506596019456` 返回finished且commit匹配、error_logs空。[发布回执](evidence/forest1-decorations-v2-20261104/release.json)。Unity主仓库没有提交／推送。

线上入口：https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 。保持原公开免登录设置。独立浏览器回读确认基础16＋十字1、新增12目标、5个使用位置布局，三装饰24/6/5，图片缺失0，灰绿43号可选并切手动装饰，浏览器error空。[线上验证](evidence/forest1-decorations-v2-20261104/online-validation.json)、[线上截图](evidence/forest1-decorations-v2-20261104/online-decorations.jpg)。只选图和切模式，未在正式线上画布铺设或保存云端草稿。

**当前阶段已完成：森林Ⅰ29图形套件＋17变体＋10手动特殊图＋三套35张装饰，以及网页／Unity编辑入口。** 后续如用户明确要求，再用它还原已有森林关卡并逐关做美术与实机验收；这次没有采用或重铺任何正式关卡。29图形覆盖范围仍按前轮说明，不等于47形状全覆盖。


用户要求原35张装饰拆为亮绿、较暗绿碎苔、灰绿三套，仅手动放置，无自动规则。已完成网页上线和Unity接入；29种地形与三套装饰已一并发布并线上回读通过。

- **亮绿色苔藓与叶纹：24张**。`forest2_2,14～36`，包含大块叶纹配套暗部，不能再把这些暗部拆成另一材质。
- **绿色碎苔：6张**。`forest2_37～42`，原第一类下方的独立小苔藓。
- **灰绿色悬垂碎片：5张**。`forest2_43,44,47～49`。
- 合计35张，不增删、不重绘、不改色；从真实 `Assets/GameResource/Mechanisms/Windward/Secret/forest2.png` 和Sprite元信息核对，35张RGBA与原贴图对应矩形逐像素一致。10×10、PPU10、原有效中心Pivot；Unity直接引用原GUID/localFileID，不复制或改原贴图。
- 共用目录schema `windward-forest-decorations/v1`，版本 `forest-decorations-20261104-r1`。权威映射 `Assets/Game/Development/Windward/ForestDecorations_20261104/catalog.json`，网页副本 `client/src/pages/terrain-studio/data/forest-decorations.json`。稳定setId为 `forest-moss-bright/forest-moss-fragments/forest-moss-grey`，各图ID仍用forest2原切片名。
- Unity菜单 `Windward/关卡/森林Ⅰ·三套装饰`（29种窗口也有按钮）：三套独立选图，默认关闭场景放置，启用后单击放一张Sprite对象；无Collider、默认排序3，原比例、不旋转、不镜像。正式框架工作台也能发现35个Decoration材质。另有35个Collider.None的固定Tile，供网页装饰Tilemap写回明确引用。
- Unity登记走正式guard及 `SaveMaterial/Configure`，Place/Duplicate/Delete/ConfigureRenderer用于候选验证。新目录Materials/Tiles稳定路径，不触碰旧资源GUID。回写可调用 `WindwardForestDecorations.ResolveTile(setId,variant)`；网页导出保留 `decorationSet/decorationVariant/unityDecorationTile/unityDecorationMaterial`，不能按新增数字索引直接查冻结旧目录。
- 网页“森林Ⅰ · 三套装饰（仅手动）”独立选择区，24/6/5三组，选择后切手动装饰模式与装饰层；不加入任何terrainGroup，不追加自动规则，碰撞意图none。旧房和旧目录保留，不自动迁移旧稿。

证据：

- [三套对照图](evidence/forest1-decorations-v2-20261104/three-decoration-sets.png)、[真实切片和来源映射](evidence/forest1-decorations-v2-20261104/catalog.json)、[像素完整性](evidence/forest1-decorations-v2-20261104/integrity.json)。
- [Unity登记与原GUID映射](evidence/forest1-decorations-v2-20261104/unity-assets.json)、[本轮编译及候选验证](evidence/forest1-decorations-v2-20261104/unity-validation.json)：新API/MVID `a82caf45-ec22-454c-9237-3b771612f2d4`已加载，非编译／导入状态，随后Console无error/warning；35张放置，无物理组件、Tile无碰撞；复制、删除撤销／重做36→35、禁止旋转、更新ID/GUID不变，保存重开35张及排序3保持。
- [Unity相机实际截图](evidence/forest1-decorations-v2-20261104/unity-decoration-camera.png)：只在新候选Validation.unity放35张并拍摄，已关闭候选并恢复FrameworkScene，原场景无脏标记。不代表正式关卡中对玩家／机关的遮挡已经验收。
- [网页逻辑验证](evidence/forest1-decorations-v2-20261104/web-validation.json)：35手动项可选，自动规则零增加，旧瓦片索引保持，分类及写回身份可保存。脚本 `.utmp/forest-decorations-20261104/verify.mjs`。
- 网页隔离UI实际切换三组、选择37号自动转装饰模式／装饰层、放置1张新增后Undo回0，灰绿组5张，浏览器error空；[选择区截图](evidence/forest1-decorations-v2-20261104/web-decoration-selector.jpg)。只动8819隔离origin，不动用户原网页草稿或云端草稿。
- 网页type:check/precommit通过，生产Vite构建按Windows方式执行；既有框架告警保留。未升级框架、未提交推送Unity主仓库、未改正式关卡。

**本轮已上传包**为 `.utmp/forest-decorations-20261104/forest29-and-decor-assets.zip`，**92文件 = 地形56＋红叉诊断1＋装饰35**，SHA256 `a6f647d93b7f8705a794784f23ad994dfce8cd8cdd392d1bf211481749aac686`。旧57文件包仍保留，下面上一轮“上传57项”的步骤已被此92项包取代。后端 `forest29-assets.ts` 已按真实上传回执填入bucket/path及hash/files，已随本轮上线。原1896项素材包不变。

用户原要求完成装饰后提供CLI授权二维码；实际检查发现原有授权已有效，因此无需再次发起device flow。已向用户解释沙箱凭据读取问题并直接完成原授权范围内的上传发布，不生成无效或多余二维码。后续CLI按本段纠正流程执行。

## 历史：森林Ⅰ29种接入初稿（原阻塞已由上方本轮解决）

用户最新授权：“可以，就按这个排布，把这套29种瓦片接入网页和Unity。自动铺设按连接形状选择并稳定随机变体，手动可以指定同一图库里的图形和变体，额外的特殊瓦片也能选。先不替换正式关卡，记得更新临时文档。”此授权覆盖此前“先不改代码”，不覆盖重铺或采用任何正式关卡。

已完成：

- 共用目录ID `forest1-29`，版本 `forest29-20261104-r1`。29主选＋17同部位变体＋9原特殊片段＋1十字上接局部过渡，共56张可选图。原生10×10、PPU10、中心Pivot、Point、无压缩。复制原v5 PNG，未重新绘图。
- 新Unity目录 `Assets/Game/Development/Windward/Forest29_20261104`；64个自动种子规则资产、56个固定手动资产。通过正式 `EmberLevelAssetService.Upsert` 和 Configure 生成，没有改框架包。规则可在运行时由现有 EmberTerrainTile 求值。
- Unity菜单 `Windward/关卡/森林Ⅰ·29种瓦片`：基础16＋十字、围孔4内角、四向阶梯8复合角、所选形状变体、额外特殊图。绘制默认关闭，可从所选主体自动绑定或明确指定主体和原碰撞层。左键铺设，Shift左键擦除，碰撞跟随、可撤销。当前窗口已打开，FrameworkScene无未保存修改。
- 网页在原10种材质旁新增“森林Ⅰ · 29种（新版）”，采用同样的位置索引。选择图形或变体进入手动；切“自动边角”恢复自动。旧材质与既有房间不自动迁移。新增目录在内存追加瓦片索引，冻结rooms.json和原规则JSON均未改。
- 稳定随机：每格显式种子0..63，种子与形状共同经UTF16 FNV-1a选择该形状的变体；刷新、JSON保存重开和移动保持种子。Unity用持久Tile资产代表种子，手动用持久固定资产。网页导出保留 `terrainSuite/terrainShape/terrainVariant/terrainSeed`；Unity ResolveDraftTile识别新图库并验证稳定身份。
- 原特殊9张及十字上接伴片只进手动菜单，不参与自动随机。29并非47形状全覆盖；尚缺 `3,6,7,9,11,12,13,14,31,47,63,79,95,111,143,159,175,207`。自动遇到这些形状显示红叉诊断，导出带 terrainUnsupportedMask，Unity回写拒绝未处理的该类自动格；必须手动明确选择或后续追加美术，不近似兜底。

验证及证据：

- [Unity本轮编译回执](evidence/forest1-29-integration-20261104/compilation.json)：新API可调用、MVID `1e7564e9-24db-4524-9455-9128e51e319c`、编译／导入结束，Console无error/warning。无Play或长／全量测试。
- [Unity候选验证](evidence/forest1-29-integration-20261104/unity-validation.json)：64×256=16384求值通过；绘制、擦除、Undo/Redo、手动固定、保存重开通过。只创建新目录中的 Validation.unity，检查后关闭并恢复原FrameworkScene。
- [碰撞复核](evidence/forest1-29-integration-20261104/collision-validation.json)：原物理Tile为Sprite碰撞，9格各占1×1、总范围3×3、中心被覆盖，原物理资产未改。原验证的 solid=false 是特指Grid类型的过严断言，不代表无碰撞；保留原始记录并另附真实复核结果。
- [重复登记检查](evidence/forest1-29-integration-20261104/upsert-validation.json)：自动／手动代表资产重复Upsert后GUID及ID不变，规则无错误。
- [网页逻辑检查](evidence/forest1-29-integration-20261104/web-validation.json)：16384规则组合、1856个JS/C#变体结果逐一一致、56手动项、固定覆盖、保存／刷新／移动稳定，以及旧房items不变。脚本 `.utmp/forest29-integration-20261104/verify.mjs`。
- [Unity Sprite及资产GUID映射](evidence/forest1-29-integration-20261104/unity-assets.json)；[344项正式场景／冻结基准指纹核对](evidence/forest1-29-integration-20261104/protected-files.json)，变化0项。
- 网页type:check、precommit通过；Windows下直接设置NODE_ENV后分别运行nest build及vite build成功。原npm build:prod脚本使用POSIX环境变量语法，Windows cmd不能直接运行，未为此改框架或构建脚本。保留既有bundle体积等提示。最终重复Vite构建遇到Windows已有输出index.html的rename EPERM，已将该生成文件移至 `.utmp/forest29-integration-20261104/previous-build-index.html` 保留后重建成功；没有清理缓存或备份。
- 隔离网页验证入口 `http://127.0.0.1:8819/`，从当前网页模块及同一PNG包构成，只用于本地UI验证；该独立origin不触及用户原站草稿。此入口没有云端后端，不要用于云端保存。截图 [位置与变体面板](evidence/forest1-29-integration-20261104/web-variants.jpg)。原8794本地服务未覆盖。

尚未完成／下一轮必须继续：

1. 最新阻塞：上传返回 token_missing；发起auth login又返回 `missing required parameter: client_secret`，所以本轮未生成授权链接／device_code。auth status确认当前飞书CLI应用 `cli_aa6341990378dd1a` 无可用用户令牌、未配置应用Secret。需用户在本机安全补齐该既有CLI应用凭据，不把Secret发到对话、不创建新应用、不改应用身份。修复后重新发起最小scope授权。随后用户完成飞书最小范围 `spark:app:write` 授权后，按本轮auth回执完成device-code登录。上传 `.utmp/forest29-integration-20261104/forest29-assets.zip`（57项，56张图＋诊断图）到现有 `app_17hb7jtcyk3`；保留原1896项基准素材包。
2. 将真实上传回执bucket/path填到独立网站 `server/modules/terrain-drafts/forest29-assets.ts`。当前两字段故意留空，后端会明确拒绝该待发布版本的素材请求，防止漏素材上线；**不得在上传及填表前发布**。
3. 客户端／共享契约／后端已实现supplemental素材包及SHA256/文件数量校验。填完后针对性验证双包，运行网站precommit和构建，独立网站仓库按既有流程提交并发布 `sprint/default`，轮询确认finished并线上回读。**Unity主仓库不提交推送**。现有公开免登录权限保持，不新建应用。
4. 更新本段状态和发布回执。完成线上回读后，才可称“第一类图库与双端工具接入完成”；正式森林关卡还原、美术微调和实机验收另需后续用户明确指令。

保留：Unity唯一基准 `unity-471018768bd2719d20b9`，旧GUID/Tile/Sprite/roomId/正式关卡布局、原碰撞与机关、用户草稿／缓存／备份均不清理。接入前文档完整备份为 [progress-before-integration.md](evidence/forest1-29-integration-20261104/progress-before-integration.md)。

## 历史预览排布v5a：按实际使用位置查找新增12块

用户反馈新增12张单独平铺不容易看出用途，希望像左侧基础17格一样便于找块。已仅重新安排预览，不改任何原生PNG、mask、shapeId或变体资格。

- 4个内角嵌入一块带单孔的实际拼接地形，目标位置按金框编号1至4标出；名称仍按空缺斜角方向命名，因此目标块位于孔的相应对侧，不重命名或更改mask。
- 8个复合转角嵌入四个方向的最小三阶梯，每个示例恰好含两个复合连接点，金框编号5至12对应它们。12个新增目标各只标一次。
- 未编号地块是重复的拼接参照，不新增规则或素材。四个示例及内角环每格均从现有29项按真实邻域mask选取，不改图像来凑示意。
- 完整29索引保留左侧基础17排布，新增内角环与四向阶梯位于旁边。网页审阅页有29个可点击目标，点击后打开原v5对应单块说明；百分比定位随图片缩放。
- 编号、金框、文字和棋盘只在预览中，不进入实际素材。当前只是静态审阅图和本地HTML，不代表已改Unity／网页工作台的正式选择界面。

当前预览入口：

- [可点击的使用位置索引页](evidence/forest1-29-layout-v5a-20261104/index.html)。
- [完整29种使用位置索引图](evidence/forest1-29-layout-v5a-20261104/full-29-use-index.png)。
- [新增12块使用位置索引图](evidence/forest1-29-layout-v5a-20261104/new-12-use-index.png)。
- [目标位置与原shapeId对应](evidence/forest1-29-layout-v5a-20261104/layout.json)。
- [原素材未变及目标数检查](evidence/forest1-29-layout-v5a-20261104/verification.json)。

候选素材仍为v5，原29张PNG的SHA256均未变。前轮文档已备份到[v5a更新前记录](evidence/forest1-29-layout-v5a-20261104/progress-before-v5a.md)。下一步用户通过此索引审阅和选图，后续实现时仍共用同一29图形目录。

## 历史：接入前的美术制作授权边界

用户最新要求：“那就按29种来，把4个内角和8个复合转角补齐，保持现在的像素风格，出完整对照图和四个方向的阶梯、转折拼接预览让我看看。自动和手动共用这套图形，记得更新临时文档，先不改代码和正式关卡。”

- 当前核心为29种连接图形，不继续把21或25作为当前目标，不自行扩大到47种全量。
- 用户此前已明确允许脚本按原调色板逐像素补绘，当前延续这种方法。新增12张均原生10×10，不把高分辨率生成图缩小当像素素材，不新增颜色，不旋转或镜像图片来凑方向。
- 主体仍是一套，原上方／下方地块可以共同构成本套。绿叶、苔藓及灰绿悬垂碎片独立归档，不烘焙进主体。
- 自动和手动共用同一图形与变体目录。自动依邻域选图；手动可从同目录指定图形或具体变体，固定覆盖自动结果；恢复自动后再参与规则求解。手动不是第二套规则。
- 原9张特殊片段仅手动，不进入通用自动／随机池；v4c新增上接十字过渡也仅手动。当前没有擅自将它们改成自动形状。
- 原有“先空着”已由后续补3张和本轮补12张的明确授权覆盖。没有对应形状的其他情况仍不得近似兜底。
- 本轮只制作候选素材、映射、审阅图和文档；不改网页／Unity代码、C#/asmdef、现有规则资产或正式关卡。

## 当前交付入口

目录：`docs/implementation/evidence/forest1-29-v5-20261104/`。

- [完整审阅页](evidence/forest1-29-v5-20261104/index.html)。
- [完整29种对照图](evidence/forest1-29-v5-20261104/previews/full-29-board.png)。
- [新增12张近看](evidence/forest1-29-v5-20261104/previews/new-12-board.png)。
- [阶梯四方向实际拼接](evidence/forest1-29-v5-20261104/previews/stairs-four-directions.png)。
- [L形转折四方向实际拼接](evidence/forest1-29-v5-20261104/previews/l-bend-four-directions.png)。
- [T形转折四方向实际拼接](evidence/forest1-29-v5-20261104/previews/t-bend-four-directions.png)。
- [原10类诊断重新拼接](evidence/forest1-29-v5-20261104/previews/baseline-ten-patterns.png)。
- [29项及原生切片定义](evidence/forest1-29-v5-20261104/manifest.json)。
- [同部位变体目录](evidence/forest1-29-v5-20261104/variant-groups.json)。
- [全部56图样来源对应表](evidence/forest1-29-v5-20261104/all-56-mapping.csv)。
- [原生PNG和映射打包](evidence/forest1-29-v5-20261104/forest1-29-v5.zip)。
- [逐格拼接及像素检查记录](evidence/forest1-29-v5-20261104/verification.json)。

29种各有单独审阅图，位于parts目录，审阅页表格逐项链接。核心图集80×40，按8列4行排29项，尾部3格是图集布局空位，不是缺少3个核心图形。原16格图集40×40仍保留。PPU意图为10、有效Pivot沿用Center；没有创建Unity导入器资产。

## 29种构成和身份

### 既有17种

既有17张从v4c逐字节保留：左上7、上边9、右上4、左边53、内部0、右边52、左下3、下边66、右下5、竖条中段59、竖条下端62、横条左端68、横条中段69、横条右端74（数字均为forest2_后缀），以及此前补绘的竖条上端、独立块、十字中心。

十字中心是mask15，100像素不透明，不扣角点；与mask255内部填充不同。v4c的左右接点色差修正保留。十字预览如使用紧贴上方一格的专用手动过渡，必须在逐格记录中说明，不能隐藏修改预览。

### 新增4个单内凹角

按空的对角方向命名，四个正交方向均连接，只有对应一个对角为空。

| 图形 | mask |
|---|---:|
| 左上内凹角 | 223 |
| 右上内凹角 | 239 |
| 左下内凹角 | 191 |
| 右下内凹角 | 127 |

### 新增8个复合转角

每种同时包含一条外露边和一个内凹角。39、139属于两种镜像手性，各自四向共8种，不能将它们仅画成4种。

| 图形 | mask | 旋转轨道分组 |
|---|---:|---|
| 下边外露＋右上内凹 | 39 | 39组 |
| 左边外露＋右下内凹 | 27 | 39组 |
| 上边外露＋左下内凹 | 141 | 39组 |
| 右边外露＋左上内凹 | 78 | 39组 |
| 左边外露＋右上内凹 | 139 | 139组 |
| 上边外露＋右下内凹 | 77 | 139组 |
| 右边外露＋左下内凹 | 46 | 139组 |
| 下边外露＋左上内凹 | 23 | 139组 |

本轮只旋转测试布局，不旋转图像。各方向采用原本对应方向的顶边／侧壁／下边像素和原调色板进行补绘；复合图保留所用原外露边的完整边缘。新增12张内部全部不透明，不在内凹交点挖alpha缺口。

## 变体与手动扩展延续

已认可的17张同部位变化款继续保留：上边1／8／10／11，左边54／55，右边50／51，下边65／67，竖条中段60／61，竖条下端46，横条中段70至73。这里46是原Sprite后缀forest2_46，与新复合形状的mask46不是同一编号，必须用稳定shapeId／Sprite身份区分，不拿数字互相替代。

原9张仅手动额外：forest2_6、12、13、45、56、57、58、63、64。v4c另有vertical-middle-cross-up专用手动过渡。它们仍在同一候选素材目录的扩展选择中，不擅自混入29种的普通随机池。

当前独立图样总数56＝29主选＋17同部位变体＋9原仅手动项＋1十字上接手动过渡。新12种目前每种只有主选，无额外随机变化款。随机权重、网页菜单和Unity选择面板均未实现。

## 实际检查结果与限制

- 新增12张均10×10，仅使用原PNG调色板，alpha仅255；没有渐变、抗锯齿、模糊缩放或高分辨率细节。
- 原17张文件与v4c字节一致；原forest2.png和.meta与备份字节一致。
- 阶梯四向、L形四向、T形四向共12张测试：所有占格有精确canonicalMask来源，未映射数为0；全部自动按29项选择，手动覆盖数为0，不用近似兜底。
- 连同原10类测试共22张图，内部接边非端点alpha采样漏点为0。每格的mask、shapeId、实际PNG路径、选择模式均在verification.json中记录。
- 原十字测试延续v4c上方专用手动过渡，并显式记录。没有把这张手动过渡混入本轮阶梯／L／T预览。
- 色差像素对另作诊断记录。使用原有纹理不意味着所有接边颜色逐点相同；目前只是缺图和alpha检查通过，美术的轮廓、色调及重复感待用户审阅，不能宣称全套无缝美术验收通过。
- 29项只覆盖本轮选定连接形状。标准47拓扑中仍有18项不在目录：3、6、7、9、11、12、13、14、31、47、63、79、95、111、143、159、175、207。细L、多内角等遇到这些情况继续显式缺项，不假称任意布局全覆盖，不自行扩大本轮制作范围。
- 仅离线图像组合和像素核对，没有Unity导入、碰撞、运行时或网页读写／双端一致性验证。

## 历史后续顺序（已由“全部类别完成后改关”取代）

1. 用户审阅v5完整29图形和四向拼接，按反馈修整新增12张；先不还原或替换正式关卡。
2. 检查同形变化款的边缘兼容性，再设计稳定随机与手动固定覆盖。不能仅因是同shapeId就假定任意变化款可无缝随机混用。
3. 用户确认样板后，按明确房间在独立候选中还原已有森林关卡；保持布局、接口、碰撞、机关身份，记录外观差异。
4. 正式网页／Unity接入前列出明确资源与替换清单；两端共用同一套29图形、来源映射与手动覆盖语义。

## 原始来源与保护规则

接续先读[根AGENTS](../../AGENTS.md)、[17瓦片原规范](../design/editor/windward-terrain-17-tile-art-spec.md)、[写回最新状态](room-web-writeback-handoff-20261102.md)、[cross纠正入口](cross-tile-20261104.md)，再读本文件。17规范作为原布局语义来源，本任务新增的29范围以用户最新指令和本记录为准，不擅改原规范。

- Unity是关卡唯一基准；当前本任务沿用已认可副本unity-471018768bd2719d20b9，正式操作前重新核对接续最新状态。
- 不重新导出或覆盖冻结rooms.json；旧导出器不读取Tilemap每格矩阵，不能盲目回读已写回关卡。
- 不覆盖原贴图、删除旧切片或现有变体，保留GUID、roomId、Tile/Sprite引用、机关、碰撞和布局；平台、危险、背景和装饰不转普通地形。
- 不升级框架，不提交或推送Unity主仓库，不清网页草稿、缓存或备份，不自行全量或长测试。
- 若后续操作Unity，先读相关技能、官方guard和当前包内完整验证规范，查询并保护未保存现场。修改C#/asmdef须主动Unity MCP请求并确认本轮编译／域重载完成，再读Console；人工Play遵守根AGENTS编译交接门槛。

旧规则目录为docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/terrain-rules.json和Assets/Game/Development/Windward/TerrainRules20261102，旧187项分组不是新套件边界。[原始盘点](evidence/terrain-inventory-20261104/index.html)继续作为来源证据，不代表旧主体／装饰分类始终有效。

## 历史与状态

v0早期候选、v1两套拆分、v2统一17基础、v3部位变体、v4补3张、v4b取消透明角点、v4c接点色差修正均保留证据，当前以v5为主。完整前轮接续及用户决定保存在[v5更新前备份](evidence/forest1-29-v5-20261104/progress-before-v5.md)，不能重新将21／25提案当当前制作范围。

| 事项 | 状态 |
|---|---|
| 主体为一套、装饰独立 | 用户已明确 |
| v3原有部位与变体分类 | 用户已认可 |
| v5新增4内角＋8复合转角 | 已出候选，待用户美术审阅 |
| 完整29对照及四向阶梯／转折 | 已出图，22张诊断无缺图 |
| 自动随机、手动覆盖UI | 未实现；只完成候选目录和语义定义 |
| 正式关卡还原／替换 | 未开始 |
| Unity／网页正式接入 | 未开始 |

本轮仅新增候选PNG副本、映射、审阅图和文档，没有修改项目代码、正式资源或关卡，没有提交／推送。
