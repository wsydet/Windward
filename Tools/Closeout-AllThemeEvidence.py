"""Validate explicit cohort receipts and create a single closeout index; no Unity mutation."""
import hashlib,json
from pathlib import Path
from PIL import Image

workspace=Path(__file__).resolve().parents[1]
evidence=workspace/'docs/implementation/evidence/stage2-all-theme-migration-20261030'
read=lambda name:json.loads((evidence/name).read_text(encoding='utf-8-sig'))
destination=evidence/'final-verification-r2.json'
if destination.exists():raise RuntimeError('Closeout already exists; preserve receipt')
summary=read('runtime-summary-current.json')
assert sum(r['passed'] for r in summary['counts'].values())==92
assert all(r['failed']==r['pendingRevalidation']==r['awaitingCleanup']==0 for r in summary['counts'].values())
build=read('build-r2-result.json')['structuredContent']['data']
assert build['result']=='succeeded' and build['errors']==0
player_name='player-three-theme-6793273c17694865ba6d9814d4964d9d.json'
players=read(player_name)
assert len(players)==3 and all(r['passed'] and r['scenarioPassed'] and r['exitCode']==0 for r in players)
font=read('font-memory-final-r2.json')['structuredContent']['data']['result']
expected='6e340b9cffb37a989ca544e6bb780a2c78901d3fb33738768511a30617afa01d'
assert len(font['rows'])==2
for row in font['rows']:
    assert not row['dirty'] and row['characters']==row['glyphs']==0 and row['atlasCount']==1
    assert all(not a['dirty'] for a in row['subassets'])
    atlas=row['atlas'][0]
    assert atlas['width']==atlas['height']==1 and atlas['rawSha256']==expected and not atlas['dirty']
assert font['inputEditor']=='PointersAndKeyboardsRespectGameViewFocus'
assert font['inputBackground']=='ResetAndDisableNonBackgroundDevices' and not font['runInBackground'] and font['targetFps']==60
editor=read('editor-final-r2.json')['structuredContent']['data']['result']
assert not any(editor[k] for k in ['playing','compiling','updating','trialActive','acceptance','trialError','preloadedAssets'])
assert editor['dataPath']=='C:/Users/wuyu/My/Windward/Assets'
protection_name='protection-1616b2e1794843f8abfb5659e143fb2a.json'
protection=read(protection_name)
assert not any(protection[k] for k in ['unexpectedChanges','oldCandidateEvidenceAndFormalSourceChanges','projectFontChanges','packageFontChanges'])
assert protection['realStoreUnchanged'] and protection['projectSettingsRestored']
assert all(protection['independentDocumentEditsPreserved'].values())
screens=[]
for player in players:
    for path in (evidence/Path(player['root']).name).glob('*.png'):
        with Image.open(path) as image:
            extrema=image.convert('RGB').getextrema()
            screens.append({'path':path.relative_to(evidence).as_posix(),'size':list(image.size),'rgbExtrema':extrema,'usableVisualEvidence':any(high!=0 for low,high in extrema)})
assert len(screens)==9 and not any(row['usableVisualEvidence'] for row in screens)
plan=read('build-plan-r2.json');exe=workspace/plan['output']
result={'date':'2026-10-31','scope':'Explicitly authorized AllThemes concentrated cohort only; no stage2 overall signoff','editorPassed':92,'buildSucceeded':True,'buildJob':build['job_id'],'buildResult':'build-r2-result.json','buildOutput':plan['output'],'exeSha256':hashlib.sha256(exe.read_bytes()).hexdigest(),'playerPassed':3,'playerSummary':player_name,'nativeExitCodes':[row['exitCode'] for row in players],'fontMemoryRestored':True,'fontAudit':'font-memory-final-r2.json','editorAudit':'editor-final-r2.json','consoleAudit':'console-final-r2.json','protectionPassed':True,'protectionReceipt':protection_name,'screenshots':screens,'visualLimit':'Hidden Player screenshots all black, excluded from visual acceptance; runtime load/continue/cleanup conclusions only','limitations':['Platformless to Wind edge undeclared','chapter transitions and formal adoption pending','all interior routes not covered','Summit first seam ordinary jump passes; walking snag observation open','difficulty scale/ratings/X pending','historical native exit exception retained separately; no engine investigation'],'originalFiveBatch':'editor-batch-c1252180d22c42c2a4dd40319ffd9801','originalFiveWasNotRestarted':True}
destination.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in result.items() if k!='screenshots'},ensure_ascii=False,indent=2))
