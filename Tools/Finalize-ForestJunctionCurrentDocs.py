"""Record measured Junction results without promoting failed routes or native exit."""
import json,re
from pathlib import Path

root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
s=json.loads((e/'runtime-summary.json').read_text(encoding='utf-8-sig'))
p=root/'docs/implementation/stage2-forest-junction-20261029.md'
text=p.read_text(encoding='utf-8-sig')
remaining='、'.join(s['remaining']) or '无（仅本组选定Editor范围）'
line=f'> 当前选定Editor为{len(s["selected"])}/35项通过、{s["selectedFrames"]}采样；剩余：{remaining}。原失败、已替代入口和中断队列全部保留，正常清理后才计通过。R1/R2 Windows构建成功；两次限定Player场景断言通过但退出0xC0000005，不计整体通过。旧十二节点及其证据保持，第二阶段整体未签收。'
text=re.sub(r'<!-- JUNCTION:RUN:BEGIN -->.*?<!-- JUNCTION:RUN:END -->','<!-- JUNCTION:RUN:BEGIN -->\n'+line+'\n<!-- JUNCTION:RUN:END -->',text,flags=re.S)
text=re.sub(r'\| W21 \|.*?\|',f'| W21 | 本组选定Editor {len(s["selected"])}/35；R1/R2 Windows构建成功，限定Player两次场景通过但异常退出；未整体签收，剩余逐项见runtime-summary |',text)
extra='''
## 2026-10-30接续：已运行、失败及保护边界

R7开始只在验收观察器内保存/恢复Application.runInBackground与targetFrameRate，以避免失焦停顿；目标60，实际采样约36—53 FPS，不写稳定60。停止时还原原background=false、FPS=-1；不改PlayerSettings、Time.fixedDeltaTime、认可Scheme或正式手感。R6只作静态/编译衔接，不计独立运行通过。

R8上层方向蘑菇采用原右壁→原悬块右面→原蘑菇的真实墙跳输入，通过原sourceId事件确认；Platformless右平台完成Counting→Hidden→WaitingForClearance→Ready后返回落地。R10中央平台改为返程下降初段挥旗、瞄准同一原平台右半部(267.5,148.66)，避免相邻蒲公英；原起点(266.5,148.66)、平台位置/计时/Prefab与危险区保持。两平台通过均不是手动复位。

R17 Platformless完整路线正式Left口(249.5,148.66)→两原蒲公英→原右塌陷平台，通过连续真实输入：两花均中央上弹、三次挥旗，终点(275.028137,148.639969)、落地；没有死亡/恢复/中途重启。中间支撑短暂落地时使用新的跳跃按下，二花上方制动、末段延后挥旗；只修改Editor输入脚本，没移动玩家或机关。详见[选定事实](evidence/stage2-forest-junction-20261029/selected-facts.json)。

Between早期直接追风会从风场下缘落出；R14实际记录到风速+8，不能误写成风场未接线。原平台/悬顶只读物理网格及失败帧保留，上部尝试没有通过。R18后实际使用原蘑菇→原两花→右向风→返回原蘑菇→通过受风花朵→反向挥旗→原中柱的连续路线，已实测到中柱；后续右端路径仍以各次真实回执为准，不能把途中到柱、局部机关或无死亡但落空的尝试计作完整通过。最新观察器的[主动编译记录](evidence/stage2-forest-junction-20261029/compiled-input-r20.json)含新MVID/编译导入状态及Console；中途R9六条既有包内空Editor asmdef诊断原样留档，其余对应轮次Console以实际回执为准，不改PackageCache。

[R1构建](evidence/stage2-forest-junction-20261029/build-r1-result.json)：66.564375秒、275.75MB、0错误/0警告，输出`Builds/Windows64/Stage2-ForestJunction-R1-20261029/Windward.exe`；显式22场景列表包含新Boot/宿主/14独立内容，EditorBuildSettings场景清单保持。后续变化仅为Editor观察器/输入脚本和本文档，未改变此Player产品内容版本。

[两次Player退出限制](evidence/stage2-forest-junction-20261029/native-exit-r1-limitation.json)：两个全新存储均完成Crossroad低右口→Between、内容4→2、玩家唯一、原危险区死亡一次/自身检查点恢复、同Run保存继续、Menu玩家0；但进程退出均0xC0000005，整体Player不计通过。既有本地退出门禁原样保留，日志已走正式框架清理/Application.Quit，不据此扩大引擎/原生AV调查。隐藏截图不作为视觉签收，Player限定场景也不外推三完整路线。

[构建副作用还原](evidence/stage2-forest-junction-20261029/build-side-effects-restored.json)仅精确还原本轮脏工作区的ProjectSettings已知preloadedAssets变动；两项目TMP字体磁盘未变化，20项目字体及34包字体按字节核对，不能把没有发生的字体写回声称为重新制作字体。最新保护/字体内存与Unity清理现场另见最终回执。B03/字体保护/本地退出的既有适用证据继续保留。

未覆盖仍包括Crossroad自身检查点死亡恢复、其余源分支/森林/山顶独立小关、逐条全部危险区恢复、D14难度标尺/逐关评级、X及A→X→B、原三主题组合；本组仍未整体签收，第三阶段不启动。
'''
if '## 2026-10-30接续：已运行、失败及保护边界' not in text:text+='\n'+extra
p.write_text(text,encoding='utf-8')
print(json.dumps(dict(selected=len(s['selected']),remaining=s['remaining'],samples=s['selectedFrames']),ensure_ascii=False))
