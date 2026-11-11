
if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import hashlib,json,uuid
root=Path(__file__).resolve().parents[1]
before=json.loads((root/'.utmp/stage2-connection-closure-20261031/before.json').read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
changes=[name for name,value in before.items() if not (root/name).exists() or sha(root/name)!=value]
allowed={'Assets/Game/Module/WindwardFlow/WindwardLevel.cs','Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs','Assets/Game/Module/WindwardFlow/WindwardEnding.cs','Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardLevelAuthoringAdapter.cs','Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs','docs/implementation/stage2-0243-acceptance-20261028.md','docs/design/implementation/README.md'}
documentation=root/'docs/implementation/evidence/stage2-connection-closure-20261031/documentation-maintenance-20261031-r2.json'
if not documentation.exists():documentation=root/'docs/implementation/evidence/stage2-connection-closure-20261031/documentation-maintenance-20261031.json'
maintained=json.loads(documentation.read_text(encoding='utf-8-sig')).get('documentAfterHashes',{}) if documentation.exists() else {}
maintained_preserved={name:(root/name).exists() and sha(root/name)==value for name,value in maintained.items()}
allowed.update(name for name,value in maintained_preserved.items() if value)
old=[name for name in changes if name.startswith(('Assets/Game/Development/Windward/LevelAuthoring/','docs/implementation/evidence/','Assets/Game/Levels/Windward/'))]
fonts=[name for name in before if name.startswith('Assets/GameResource/Resources/UI/Common/Fonts/')]
external=json.loads((root/'.utmp/stage2-forest-openings-20261030/external-baseline.json').read_text(encoding='utf-8-sig'))
result={'authorizedDocumentationEditsPreserved':maintained_preserved,'protectedExistingFiles':len(before),'changes':changes,'unexpectedChanges':[name for name in changes if name not in allowed],'oldCandidatesEvidenceFormalChanges':old,'fontChanges':[name for name in fonts if sha(root/name)!=before[name]],'projectSettingsUnchanged':sha(root/'ProjectSettings/ProjectSettings.asset')==before['ProjectSettings/ProjectSettings.asset'],'packageFontChanges':[name for name,value in external['packageFonts'].items() if sha(Path(name))!=value],'realStoreUnchanged':{str(p):sha(p) for p in Path(external['realStoreRoot']).rglob('*') if p.is_file()}==external['realStore']}
path=root/'docs/implementation/evidence/stage2-connection-closure-20261031'/('protection-'+uuid.uuid4().hex+'.json')
path.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'receipt':path.name,**result},ensure_ascii=False,indent=2))
