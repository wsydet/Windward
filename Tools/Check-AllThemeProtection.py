"""Read-only final hashes; never restores or normalizes existing unrelated edits."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import hashlib,json,uuid
workspace=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=read(workspace/'.utmp/stage2-all-theme-batch-20261030/before.json')
external=read(workspace/'.utmp/stage2-forest-openings-20261030/external-baseline.json')
allowed={
 'Assets/Game/Module/WindwardFlow/WindwardRoomPresentation.cs',
 'Assets/Game/Module/WindwardFlow/WindwardRoomChapterParticipant.cs',
 'Assets/Game/Module/WindwardFlow/WindwardAuthoringBuildProbe.cs',
 'Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs',
 'Assets/Game/Module/WindwardFlow/WindwardRoomPortal.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomAuthoring.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCreator.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomThumbnail.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs',
 'docs/implementation/stage2-0243-acceptance-20261028.md',
 'docs/implementation/stage2-all-theme-migration-20261030.md',
 'docs/design/implementation/README.md',
}
changes=[name for name,expected in baseline.items() if not (workspace/name).exists() or digest(workspace/name)!=expected]
observed_path=workspace/'docs/implementation/evidence/stage2-all-theme-migration-20261030/protection-concurrent-observed.json'
observed=read(observed_path).get('files',{}) if observed_path.exists() else {}
concurrent_preserved={name:(workspace/name).exists() and digest(workspace/name)==expected for name,expected in observed.items()}
fonts=[name for name in baseline if name.startswith('Assets/GameResource/Resources/UI/Common/Fonts/')]
result={'scope':'Exact before.json includes existing uncommitted files; no Git reset/checkout used',
 'protectedExistingFiles':len(baseline),'changes':changes,'unexpectedChanges':[name for name in changes if name not in allowed and not concurrent_preserved.get(name,False)],
 'independentDocumentEditsPreserved':concurrent_preserved,
 'oldCandidateEvidenceAndFormalSourceChanges':[name for name in changes if name.startswith(('Assets/Game/Development/Windward/LevelAuthoring/','docs/implementation/evidence/','Assets/Game/Levels/Windward/'))],
 'projectFontFiles':len(fonts),'projectFontChanges':[name for name in fonts if digest(workspace/name)!=baseline[name]],
 'packageFontFiles':len(external['packageFonts']),'packageFontChanges':[name for name,expected in external['packageFonts'].items() if digest(Path(name))!=expected],
 'realStoreUnchanged':{str(path):digest(path) for path in Path(external['realStoreRoot']).rglob('*') if path.is_file()}==external['realStore'],
 'projectSettingsRestored':digest(workspace/'ProjectSettings/ProjectSettings.asset')==baseline['ProjectSettings/ProjectSettings.asset']}
path=workspace/'docs/implementation/evidence/stage2-all-theme-migration-20261030'/('protection-'+uuid.uuid4().hex+'.json')
path.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'receipt':str(path),**result},ensure_ascii=False,indent=2))
