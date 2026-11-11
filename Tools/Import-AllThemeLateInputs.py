"""Use only after MCP confirms the current29 connection batch has fully stopped and cleaned."""
import hashlib,json,shutil,uuid
from pathlib import Path
evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
batch=evidence/'editor-batch-0f1c6c322b5d4441ace3578604f4f84a'
if not (batch/'complete.json').exists():raise RuntimeError('The29-case batch is still active; preserve Assets during Play')
selection=json.loads((batch/'complete.json').read_text(encoding='utf-8-sig'))['cases']
if len(selection)!=29:raise RuntimeError('Inspect interrupted batch instead of replaying an import')
for case in selection:
    path=batch/(case['id']+'-cleanup.json')
    if not path.exists():raise RuntimeError('Missing cleanup: '+case['id'])
    cleanup=json.loads(path.read_text(encoding='utf-8-sig'))
    if cleanup['play'] or cleanup['trial'] or cleanup['cleaning'] or cleanup['LastError'] or any(scene['isDirty']for scene in cleanup['scenes']):raise RuntimeError('Unclean case: '+case['id'])
names={'Stage2-AllThemeAcceptanceCases-DeathInput.cs.txt':'Editor/LevelAuthoring/WindwardAllThemeAcceptanceCases.cs','Stage2-AllThemeAcceptanceConnections-Vertical.cs.txt':'Editor/LevelAuthoring/WindwardAllThemeAcceptanceConnections.cs',
 'Stage2-AllThemeRoomDefinition-Vertical.cs.txt':'WindwardRoomDefinition.cs','Stage2-AllThemeRoomPortal-Vertical.cs.txt':'WindwardRoomPortal.cs',
 'Stage2-AllThemeRoomAuthoring-Vertical.cs.txt':'Editor/LevelAuthoring/WindwardRoomAuthoring.cs','Stage2-AllThemeRoomCreator-Vertical.cs.txt':'Editor/LevelAuthoring/WindwardRoomCreator.cs'}
revision='late-input-import-'+uuid.uuid4().hex
backup=Path('.utmp/stage2-all-theme-batch-20261030')/revision
rows=[]
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for source,name in names.items():
    source=Path('Tools')/source;target=Path('Assets/Game/Module/WindwardFlow')/name
    previous=backup/name;previous.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(target,previous)
    before=digest(target);shutil.copy2(source,target);rows.append({'source':str(source),'target':str(target),'before':before,'after':digest(target)})
path=evidence/(revision+'.json');path.write_text(json.dumps({'scope':'Directly-related input plans and opt-in vertical full-body handoff. Existing definitions retain false/default center rule; new AllThemes migration must explicitly enable the new policy and resync/validate actual endpoints before Play. No terrain/player/Scheme changes. Request explicit MCP compile, confirm new MVID and Console.','rows':rows},ensure_ascii=False,indent=2),encoding='utf-8')
print(str(path))
