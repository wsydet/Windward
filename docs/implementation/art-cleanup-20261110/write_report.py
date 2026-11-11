"""Render the completed read-only audit into reviewable docs. No asset writes."""
from pathlib import Path
from collections import Counter,defaultdict
import json,gzip
O=Path(__file__).resolve().parent;R=O.parents[2]
def read(n):
 if n.endswith('.gz'):
  with gzip.open(O/n,'rt',encoding='utf-8') as z:return json.load(z)
 p=O/n;j=json.loads(p.read_text(encoding='utf-8-sig'))
 if isinstance(j,dict) and 'compressed' in j:
  with gzip.open(p.parent/j['compressed'],'rt',encoding='utf-8') as z:return json.load(z)
 return j
def write(n,s):(O/n).write_text(s,encoding='utf-8')
def link(p):return '['+p+'](../../../'+p.replace(' ','%20')+')'
labels={'D1-unused-art':'旧版/试排美术资源','D2-intermediate-map':'中间地图、图、定义、配置与预设','D3-obsolete-preview':'非保留入口使用的工作台预览','D4-python-cache':'Python字节码缓存','D4-typescript-cache':'TypeScript增量缓存','D5-web-build-output':'妙搭前端/服务端构建输出'}
statuses={'isolated-candidate':'独立候选，待确认','batch-only':'只可成组处理，待确认','conditional-not-ready':'有代码/保留资产/网页引用，暂不能删','conditional-service-check':'先查服务占用和完整备份','evidence-linked-hold':'证据直接引用，保留'}
s=read('summary.json');entries=read('delete-manifest.json');holds=read('evidence-linked-hold.json');kept=read('kept-art.json.gz');usage=read('scene-art-usage.json')
text='# 美术与中间版本具体删除提案\n\n2026-11-10；**本表全部未执行，须用户确认具体范围后再删除。** 每行资产与.meta成对处理，目录.meta及其他未列文件不在授权范围。纯目录名称、时间或无Build引用不作为删除依据。\n\n'
text+='| 组 | 资产/普通文件数 | .meta数 | 合计MiB | 状态 |\n|---|---:|---:|---:|---|\n'
for g,d in s['groupStats'].items():text+=f"| {g} {labels[g]} | {d['files']} | {d['metaFiles']} | {d['bytesIncludingMeta']/1048576:.2f} | "+'；'.join(statuses[k]+f' {v}' for k,v in d['statuses'].items())+' |\n'
text+='\n判定字段和完整引用见 [delete-manifest.json](delete-manifest.json)。`isolated-candidate`表示本轮未发现保留依赖，不表示已获删除授权或已做删除后运行验证。`batch-only`必须连同它的incomingWithinProposal处理，不能单选叶子。`conditional-not-ready`不能凭确认整个D组直接执行，需先解决所列代码/外部/网页引用并另列修改与验证范围。\n'
for g in labels:
 rs=[r for r in entries if r['group']==g]
 if not rs:continue
 text+=f'\n## {g} · {labels[g]}（{len(rs)}项）\n\n| 完整路径 | 配套meta | GUID | 状态 | 引用/阻塞摘要 |\n|---|---|---|---|---|\n'
 for r in rs:
  info=[]
  for k,l in [('incomingOutsideProposal','提案外资产'),('incomingWithinProposal','提案内资产'),('codeUsers','代码路径/特定目录线索'),('documentRecordUsers','文档/记录'),('webSourceUsers','网页源')]:
   if r.get(k):info.append(l+': '+str(len(r[k]))+'；'+ '<br>'.join(r[k][:2]))
  if r.get('source'):info.append('可重建源：'+r['source'])
  text+=f"| {link(r['path'])} | {link(r['metaPath']) if r.get('metaPath') else '无'} | `{r.get('guid','—')}` | {statuses[r['status']]} | "+'<br>'.join(info or [r.get('reason','本轮未发现保留引用')])+' |\n'
write('deletion-candidates.md',text)

text='# 保留资源与逐房引用结果\n\n根为当前三个ConnectionClosure Graph的32个节点/内容Scene；包括Flying/Travel暂缓房和Jump用户自测房。Approach不在32房内，但按先前决定另行保护。无Play/无视觉等价判定。\n\n## 逐房实际依赖\n\n| 当前内容Scene | 依赖资产数 | 美术资产数 | 主要美术类型 |\n|---|---:|---:|---|\n'
for u in usage:text+=f"| {link(u['scene'])} | {u['assetDependencies']} | {len(u['artAssets'])} | "+'；'.join(k.split('.')[-1]+f' {n}' for k,n in u['typeCounts'].items())+' |\n'
text+='\n完整各房美术路径在 [scene-art-usage.json](scene-art-usage.json)，每份保留美术的GUID、SHA和一条可复核引用链在 [kept-art.json.gz](kept-art.json.gz)。Texture/Sprite以真实文件为清理单位；同图集只要一个切片仍被引用，整张PNG及.meta保留，不按未用切片删源纹理。\n\n## 容易误删的真实保留项\n\n'
prefixes=['Assets/Game/Levels/Windward/Tiles/','Assets/Game/Development/Windward/TerrainRules20261102/','Assets/Game/Development/Windward/Forest29_20261104/','Assets/Game/Development/Windward/NewTileScenes20261105/','Assets/Game/Development/Windward/CanonicalArt20261104/','Assets/Game/Development/Windward/AdoptedArt20261105/','Assets/GameResource/Mechanisms/Carriers/Original/']
for pref in prefixes:
 rs=[r for r in kept if r['path'].startswith(pref)];live=[r for r in rs if 'latest-scene' in r['keepReasons']]
 text+=f'### `{pref}`\n\n保留美术文件{len(rs)}项，其中{len(live)}项在当前32内容Scene的依赖链中。'
 if live:
  example=live[0];text+='例如：\n\n'+' → '.join('`'+p+'`' for p in example['exampleChain'])+'。\n'
 else:text+='当前无内容Scene引用的部分仍可能属于保留编辑素材库/正式路线/测试依赖，理由逐项见kept-art。\n'
text+='\n## 当前编辑器仍使用的素材入口\n\n- `WindwardCanonicalArt.Catalog()`读取CanonicalArt20261104/catalog.json；其libraries的unityRoot仍指向Forest29、ForestRock29等旧日期目录，目录名不等于旧像素版本。\n- `WindwardRuleTerrainAuthoring.CatalogPath`仍读取TerrainRules20261102/terrain-rules.json，负责普通/手动样式、对齐和原碰撞Tile绑定。\n- Canonical/Forest/LayeredDecorations等画笔有按材质、seed和variant拼接的动态路径；已将登记材质的完整Tiles/Materials库纳入保留，避免只保留现有地图出现的图形后破坏编辑。\n- 正式Legacy三章、Resources动态加载、当前Passability/IntegerGrid测试、Approach来源与已获确认方案另设保护根。所有根路径与代码字面路径见 [roots.json](roots.json)。\n\n## 不能整体删的内容\n\n原三章Level/Scene及其专属资源在正式路线不变期间保留。9套拾取目录按各自使用方保留；F/W/FW和S4共享Scheme不因位于历史目录而删除。Mountain对比图、Migration来源、源图集与批准JSON/失败成功证据、真实存档、.utmp回退备份均未列入本轮删除提案。\n'
write('preserved-art.md',text)

text='# 因证据直接引用而保留的候选\n\n下列文件虽然不在本轮运行/编辑/测试保护集合中，现有文档或记录仍直接引用它们。本轮不将其列为可删项；如以后希望精简，先复制为独立证据/更新指向，保存原哈希及来源，再确认清理。\n\n| 文件 | 原因/引用方 |\n|---|---|\n'
for r in holds:text+=f"| {link(r['path'])} | "+'<br>'.join(r['documentRecordUsers'][:3])+f"<br>共{len(r['documentRecordUsers'])}份记录，完整入链见evidence-linked-hold.json |\n"
write('evidence-holds.md',text)
print({'groups':s['groupStats'],'heldByEvidence':len(holds),'keptArt':len(kept)})
