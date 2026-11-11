"""Import the staged batch ONLY after MCP has confirmed the previous suite is idle and cleaned."""
from pathlib import Path
import hashlib,json,shutil,uuid
base=Path('Assets/Game/Module/WindwardFlow')
batch=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030/editor-batch-a07f1b32467647b2956d01cefb055add')
complete=batch/'complete.json'
if not complete.exists():raise RuntimeError('Default batch is still active; do not import C# during Play')
selection=json.loads(complete.read_text(encoding='utf-8-sig'))['cases']
if len(selection)!=32:raise RuntimeError('Inspect actual default batch selection')
for case in selection:
    cleanup=json.loads((batch/(case['id']+'-cleanup.json')).read_text(encoding='utf-8-sig'))
    if cleanup['play'] or cleanup['trial'] or cleanup['cleaning'] or cleanup['LastError'] or any(s['isDirty']for s in cleanup['scenes']):raise RuntimeError('Previous case not clean: '+case['id'])
mappings={
 'Tools/Stage2-AllThemeChapter.cs.txt':base/'WindwardRoomChapterParticipant.cs',
 'Tools/Stage2-AllThemeCrossing.cs.txt':base/'WindwardRoomCrossing.cs',
 'Tools/Stage2-AllThemeBuildProbe.cs.txt':base/'WindwardAuthoringBuildProbe.cs',
 'Tools/Stage2-AllThemeAcceptance.cs.txt':base/'Editor/LevelAuthoring/WindwardAllThemeAcceptance.cs',
 'Tools/Stage2-AllThemeAcceptanceCases.cs.txt':base/'Editor/LevelAuthoring/WindwardAllThemeAcceptanceCases.cs',
 'Tools/Stage2-AllThemeAcceptanceExtras.cs.txt':base/'Editor/LevelAuthoring/WindwardAllThemeAcceptanceExtras.cs',
 'Tools/Stage2-AllThemeAcceptanceConnections.cs.txt':base/'Editor/LevelAuthoring/WindwardAllThemeAcceptanceConnections.cs',
}
generation='observer-import-'+uuid.uuid4().hex
backup=Path('.utmp/stage2-all-theme-batch-20261030')/generation
digest=lambda path:hashlib.sha256(path.read_bytes()).hexdigest()
rows=[]
for source,target in mappings.items():
    source=Path(source)
    if not source.is_file():raise RuntimeError('Missing staged source: '+str(source))
    before=digest(target) if target.exists() else None
    if target.exists():
        path=backup/target;path.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(target,path)
    shutil.copy2(source,target)
    rows.append({'source':str(source),'target':str(target),'before':before,'after':digest(target)})
receipt=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')/(generation+'.json')
receipt.write_text(json.dumps({'scope':'Next observer/canonical-crossing evidence batch; request explicit MCP compilation, verify new assemblies and Console before Play','rows':rows},ensure_ascii=False,indent=2),encoding='utf-8')
print(str(receipt))
