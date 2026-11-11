"""Finalize current Hub scope; preserve historical receipts and remaining phase-two work."""
import json,hashlib,re
from pathlib import Path
root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-hub-20261029'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
baseline=read(root/'.utmp/stage2-forest-hub-20261029/before.json')
font_rows=[dict(path=p,unchanged=hashlib.sha256((root/p).read_bytes()).hexdigest()==h) for p,h in baseline.items() if p.startswith('Assets/GameResource/Resources/UI/Common/Fonts/')]
assert all(f['unchanged'] for f in font_rows)
(e/'project-font-final.json').write_text(json.dumps(dict(files=len(font_rows),changed=[],rows=font_rows),ensure_ascii=False,indent=2),encoding='utf-8')
current='十二节点森林枢纽接续（2026-10-29）：Rest/Crossroad独立内容与固定区段接口已完成，本组28/28选定Editor、三完整路线及R1/R2 Windows/限定Player通过，旧十节点与证据保持。Crossroad自身危险区恢复、其余分支未覆盖。E05-R1/R3仍部分，R4评级/X与W19—W21整体未签收；序章A—D保持，剩余森林及山顶独立小关按后续顺序推进，阶段3不启动。'
for rel in ['docs/implementation/stage2-0243-acceptance-20261028.md','docs/design/implementation/README.md']:
    p=root/rel;text=p.read_text(encoding='utf-8-sig');lines=text.splitlines()
    for i,line in enumerate(lines):
        if line.startswith('> 十二节点森林枢纽接续（2026-10-29）'):
            link='stage2-forest-hub-20261029.md' if '/implementation/stage2-' in rel else '../../implementation/stage2-forest-hub-20261029.md'
            lines[i]='> '+current+'见[本组实际E/W与边界]('+link+')。'
    p.write_text('\n'.join(lines)+'\n',encoding='utf-8')
p=root/'docs/implementation/stage2-forest-hub-20261029.md'
text=p.read_text(encoding='utf-8')
text=text.replace('> 新独立内容与候选接线已制作、主动编译和Edit预检通过；用户明确授权本组定向运行验收，当前执行中，尚未整体签收。旧ForestFork十节点29/29 Editor、R1 Windows/限定Player及旧证据保持。第二阶段仍包括序章、森林、山顶三个主题，森林样板不替代其余主题。','> 本组已授权范围完成：28/28选定Editor、三条连续完整路线、R1/R2 Windows构建及各自限定Player通过。41次Editor实际尝试中的13次失败与2次Player输入失败原样保留。旧ForestFork十节点及证据保持。Crossroad自身危险区恢复和其他分支未覆盖；原三主题全部覆盖、评级/X及第二阶段整体仍未完成。')
text=text.replace('先完成本组，再继续原相邻分支和剩余有效镜头段','本组限定通过；继续原相邻分支和剩余有效镜头段')
text=text.replace('限定Player的实际尝试和通过状态见顶部汇总','R1限定Player选定通过回执为[player-1671fb2aa30344479c9f112720fbb8bb](evidence/stage2-forest-hub-20261029/player-1671fb2aa30344479c9f112720fbb8bb/summary.json)。限定Player的实际尝试和通过状态见顶部汇总')
text=text.replace('| W21 | 本组选定Editor28/28及新Windows构建通过；限定Player按顶部实际回执续记，全主题/全分支未签收 |','| W21 | 本组选定Editor28/28、R1/R2 Windows构建及各自限定Player通过；全主题/全分支未签收 |')
extra='''
## 最终资源、构建与保护

图卡已写回真实挑战依据、所需已有挥旗和本组通过/未覆盖状态，[制作信息同步](evidence/stage2-forest-hub-20261029/authoring-status-sync.json)及[逐字段字节对照](evidence/stage2-forest-hub-20261029/authoring-status-byte-proof.json)确认只改说明/状态/需求标签；身份、端口、几何、评级和解锁预设保持，132份捕获通过，不自动授予能力。首次对照脚本未取EditorJson的MonoBehaviour外层而中断，核对原备份差异后修正；不是内容或运行时失败。

为覆盖最终制作信息，另建[R2 Windows](evidence/stage2-forest-hub-20261029/build-r2.json)：107.720220秒、275.58MB、错误0、警告2。[BuildReport原始警告](evidence/stage2-forest-hub-20261029/build-r2-messages.json)均为MCP WebSocket保活/关闭警告；首次断连后间隔30秒第1次重连恢复，查询原job完成，未重复构建。输出`Builds/Windows64/Stage2-ForestHub-R2-20261029/Windward.exe`，R1保持。

[R2限定Player](evidence/stage2-forest-hub-20261029/player-e380cc805dcf42228eb7afb59ed96f45/summary.json)：Rest上口→Crossroad原检查点，内容3→2、玩家唯一、越口保持同玩家/Run、无死亡/roomError；正式返回并继续后Crossroad落地，同Run；返回Menu玩家0、退出0。R1/R2是同一限定原生场景的两个资源版本，不能计作两套新关卡覆盖；隐藏截图不作为视觉签收。完整三路线的范围仍为Editor。

[R2设置还原](evidence/stage2-forest-hub-20261029/build-r2-side-effects-restored.json)及[项目字体最终字节](evidence/stage2-forest-hub-20261029/project-font-final.json)确认按本轮脏工作区精确恢复。[最终保护](evidence/stage2-forest-hub-20261029/protection-acceptance.json)：16884份既有文件中16882份未变，只有主工作文档和实施README两份授权更新；unexpected=[]，旧正式场景/候选/证据无变化，34份包字体、真实存储保持。

[最终Unity现场](evidence/stage2-forest-hub-20261029/final-editor-state-r2.json)：最新已验证MVID仍加载；非Play/切换/编译/导入、无编译失败、无Trial/清理，运行时玩家0，仅原B02编辑用玩家（Context为空），物理Keyboard一份。B02与图资产均无脏标记；图为本Hub、缩放(1,1,1)，Rest实际约270×270、Crossroad约270×810。两项目TMP字体源/材质/Atlas无脏标记；仅6个原生TTF导入Font Texture保留NotEditable内存脏标记，文件字节未变，未清标记掩盖。最终Console为0错误和上述2条已留档传输警告。

未覆盖：Crossroad自身检查点死亡恢复、其余原分支/顶部、剩余森林/山顶独立内容、全部危险区逐条恢复、评级标尺/具体评级、已有机制X及A→X→B、全主题组合验收。E05-R1/R3仍部分，E05-R2本组限定通过，E05-R4/W20及W19/W21整体未签收。沿用B03/字体保护/本地退出适用证据，未扩展原生AV调查。
'''
if '## 最终资源、构建与保护' not in text:text+='\n'+extra
p.write_text(text,encoding='utf-8')
print(json.dumps(dict(projectFontFiles=len(font_rows),changedFonts=0,documentsFinalized=3),ensure_ascii=False))
