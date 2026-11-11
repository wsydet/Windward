"""New scoped observer derived from proven formal lifecycle/input observation, preserving old code."""
import json,re
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
target=folder/'WindwardForestCanopyMainAcceptance.cs'
if target.exists():raise RuntimeError('Preserve prior implementation')
out=root/'docs/implementation/evidence/stage2-forest-main-routes-20261029';out.mkdir()
(out/'authorization.json').write_text(json.dumps(dict(user='授权这组三条森林完整主路线',scope='Stand formal Bottom-to-Right single; same complete route then adjacent Bounce original checkpoint; Bounce formal Left through both original directional mushrooms and central collapsing platform to original upper-left ledge',estimate='20–40 minutes; input repair duration uncertain',excluded='Other rooms, optional branches, ratings/X, new abilities, claims of Player complete routes'),ensure_ascii=False,indent=2),encoding='utf-8')
s=(folder/'WindwardForestRouteAcceptance.cs').read_text(encoding='utf-8-sig')
s=s.replace('WindwardForestRouteAcceptance','WindwardForestCanopyMainAcceptance').replace('Windward.ForestRoutes.Tests','Windward.ForestCanopy.MainRoutes').replace('stage2-forest-routes-20261029','stage2-forest-main-routes-20261029').replace('WindwardForestBranchBuilder','WindwardForestCanopyBuilder')
s=re.sub(r'private static readonly string\[\] Allowed = .*?;', 'private static readonly string[] Allowed = { "S-MainSingle", "S-MainAdjacent", "O-MainSingle" };',s)
s=s.replace('Frames.Clear(); LaunchEvents.Clear(); Launched.Clear(); DeathContacts.Clear();','Frames.Clear(); LaunchEvents.Clear(); Launched.Clear(); DeathContacts.Clear(); ResetMain();')
a=s.index('            string prefix =');b=s.index('\n        }',a)
s=s[:a]+'''            string label=name=="S-MainAdjacent"?"StandOnMantis_Adjacent_Ready":name=="S-MainSingle"?"StandOnMantis_Single_Ready":"BounceOtherWay_Single_Ready";
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(WindwardForestCanopyBuilder.Root+"/"+label+"_Level.asset");
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Position,level.PlayerConfig.Spawn);'''+s[b:]
s=s.replace('_healthChanged = (before, after)', 'ObservePlatforms();\n            _healthChanged = (before, after)')
s=s.replace('flag.GeneratedCount, flag.RemainingUses, flag.CanWave','flag.GeneratedCount, flag.RemainingUses, flag.CanWave, wall=_player.Context.ContactWall, chapter.LoadCount, chapter.UnloadCount, carriers=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Select(c=>new{c.name,c.HasRider,x=c.transform.position.x,y=c.transform.position.y}).ToArray(),platforms=UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Select(c=>new{c.StableId,phase=c.Phase.ToString()}).ToArray()')
a=s.index('                    Phase(name ==');b=s.index('\n                }',a)
s=s[:a]+'                    Phase(name.StartsWith("S-")?"s-low-left":"o-left-approach",now);'+s[b:]
s=s.replace('chapter.CurrentRoom == "wwr-forest-ddcf6fc698203d14" ? "forest/75565365/" : "forest/7665112017050687200/"','chapter.CurrentRoom == "wwr-forest-7553d1e6c32e272b" ? "forest/1820702166/" : "forest/828152402/"')
a=s.index('                if (name.Contains("-Main"))');b=s.index('                if (life.IsDying',a)
s=s[:a]+'''                _rode|=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Any(c=>c.HasRider);
                if(flow.RunId!=_initialRun||player.GetEntityId().ToString()!=_initialPlayer||presentation.MusicStarts!=1)throw new InvalidOperationException("Ownership changed during continuous route");
                var result=MainRoute(name,now,p,ground,flow,life,player);if(result.finished)return;keys=result.keys;
'''+s[b:]
s=s.replace('(name.Contains("-Main") ? 60 : 35)','90')
s=s.replace('launchEvents = LaunchEvents.ToArray(), terminal', 'launchEvents = LaunchEvents.ToArray(),rode=_rode,stepped=Stepped.ToArray(),platformEvents=PlatformEvents.ToArray(), terminal')
s=s.replace('passed &= _mismatch == 0 && _maxPlayers == 1;', 'passed &= _mismatch == 0 && _maxPlayers == 1 && _recoveries==0 && _deathImpulses==0;')
s=s.replace('            if (_player != null && _healthChanged != null)', '            ReleasePlatforms();\n            if (_player != null && _healthChanged != null)')
target.write_text(s,encoding='utf-8')
(folder/'WindwardForestCanopyMainRoutes.cs').write_text((root/'Tools/Stage2-ForestCanopyMainRoutes.cs.txt').read_text(encoding='utf-8'),encoding='utf-8')
print('Prepared three explicitly authorized route cases')
