"""Prepare explicitly scoped observer, preserving every previous harness and receipt."""
import hashlib, json, shutil
from pathlib import Path
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-forest-canopy-acceptance-20261029'
if backup.exists(): raise RuntimeError('Preserve existing baseline')
backup.mkdir(parents=True)
paths=[p for d in ['Assets','Packages','ProjectSettings','docs','Tools'] for p in (root/d).rglob('*') if p.is_file()]
(backup/'before.json').write_text(json.dumps({p.relative_to(root).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},indent=2),encoding='utf-8')
shutil.copytree(root/'Assets/GameResource/Resources/UI/Common/Fonts',backup/'fonts')
shutil.copy2(root/'ProjectSettings/ProjectSettings.asset',backup/'ProjectSettings.asset')
evidence=root/'docs/implementation/evidence/stage2-forest-canopy-20261029'
(evidence/'authorization.json').write_text(json.dumps(dict(user='授权这组两新森林小关定向验收，采用固定对接区段候选规则并实测，继续推进。',scope='Four new entrances x three flag states, old MF left short regression; MF-Stand and Stand-Bounce reciprocal passage/load/unload; two checkpoints, actual hazards/recovery/save/continue; existing Mantis ride/wind/death return, two collapse platforms and two directional mushrooms; stop/cancel; isolated Windows build and Player',estimate='25–40 minutes; input and wiring repair duration uncertain',fixedEdgeSpans='User accepted candidate for implementation and actual testing; no rating decision'),ensure_ascii=False,indent=2),encoding='utf-8')
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
s=(folder/'WindwardForestBranchAcceptance.cs').read_text(encoding='utf-8-sig')
s=s.replace('WindwardForestBranchAcceptance','WindwardForestCanopyAcceptance').replace('Windward.ForestBranch.Tests','Windward.ForestCanopy.Tests').replace('WindwardForestBranchBuilder','WindwardForestCanopyBuilder').replace('public static class','public static partial class')
s=s.replace('"FirstStep","BrokenRoad","BrokenRoad_Top","JumpMushroom","JumpMushroom_Bottom","MushroomForest"','"MushroomForest","MushroomForest_Top","StandOnMantis","StandOnMantis_Right","BounceOtherWay"')
a=s.index('private static readonly string[] Allowed=');b=s.index('private static readonly List<object>',a)
s=s[:a]+'''private static readonly string[] Allowed=States.Concat(new[]{"M-S","S-O","S-Death","O-Death","CP-S","CP-O","S-Carrier","S-Platform","O-Platform","O-Mushroom98","O-Mushroom126","Cancel"}).ToArray();
        '''+s[b:]
a=s.index('private static string LevelName(');b=s.index('private static void Begin',a)
s=s[:a]+'''private static string LevelName(string name)=>States.Contains(name)?name:name switch{
            "M-S"=>"MushroomForest_Top_Adjacent_Ready","S-O"=>"StandOnMantis_Right_Adjacent_Ready",
            "CP-S" or "S-Death" or "S-Carrier" or "S-Platform"=>"StandOnMantis_Single_Ready",_=>"BounceOtherWay_Single_Ready"};
        private static string Checkpoint(string name)=>name.StartsWith("S-")||name=="CP-S"?"forest/1820702166/6271823670815076622/checkpoint-9025530827235013759":"forest/828152402/6271823670815076622/checkpoint-9025530827235013759";
        '''+s[b:]
a=s.index('var point=name switch');b=s.index('\n        }',a)
s=s[:a]+'''var point=name switch{"S-Platform"=>new Vector2(63.25f,61.66f),"O-Platform"=>new Vector2(113.25f,69.66f),"O-Mushroom98"=>new Vector2(96.5f,58.66f),"O-Mushroom126"=>new Vector2(122.5f,66.66f),"S-Carrier"=>new Vector2(62.5f,54.66f),_=>level.PlayerConfig.Spawn};
            if(name.StartsWith("CP-")||name.EndsWith("Death"))EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Checkpoint,Vector2.zero,Checkpoint(name));else EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Position,point);
        '''+s[b:]
s=s.replace('_observing=_reloadDone=_duplicateRejected=_recovered=false;','ResetExtra();_observing=_reloadDone=_duplicateRejected=_recovered=false;')
s=s.replace('"wwr-forest-ddcf6fc698203d14"=>"forest/75565365/",_=>','"wwr-forest-ddcf6fc698203d14"=>"forest/75565365/","wwr-forest-7553d1e6c32e272b"=>"forest/1820702166/","wwr-forest-2df1548254742f3d"=>"forest/828152402/",_=>')
s=s.replace('ObserveMushrooms();_initialPlayer','ObserveMushrooms();ObserveExtra(player);_initialPlayer')
a=s.index('Phase(States.Contains(name)?');b=s.index('\n                }',a)
s=s[:a]+'Phase(States.Contains(name)?"ability":name.StartsWith("CP-")?"checkpoint":InitialPhase(name),now);'+s[b:]
s=s.replace('if(_chapter.LastError!=null)throw','SampleExtra(player);if(_chapter.LastError!=null)throw')
a=s.index('else if(_phase=="forward")');b=s.index('if(now-_at>',a)
s=s[:a]+'''else { var result=Drive(name,now,player,flow); if(result.finished)return; keys=result.keys; }
                '''+s[b:]
s=s.replace('States.Contains(name)?15:40','States.Contains(name)?15:55')
s=s.replace('scope="Explicitly authorized four forest candidates"','scope="Explicitly authorized two new adjacent forest candidates"')
s=s.replace('launchEvents=Launches.ToArray(),frames=Frames.ToArray()','launchEvents=Launches.ToArray(),extra=ExtraResult(),terminal=Terminal(),frames=Frames.ToArray()')
s=s.replace('private static void Stop(){ReleaseInput();','private static void Stop(){ReleaseExtra();ReleaseInput();')
(folder/'WindwardForestCanopyAcceptance.cs').write_text(s,encoding='utf-8')
print(json.dumps(dict(protected=len(paths),prepared=True)))
