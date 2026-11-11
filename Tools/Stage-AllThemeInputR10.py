from pathlib import Path
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceConnections.cs')
s=p.read_text(encoding='utf-8-sig')
old='keys=Aim(player,291.25f);\n                if(p.y<71.9f&&!ground)Phase("return-under-platform");'
new='// The accepted Scheme already enables drop-through; use its real Down+Jump input on the original one-way support.\n                keys=T<.25?Keys(InputKey.S,InputKey.Space):Keys(InputKey.S);\n                if(p.y<71.9f&&!ground)Phase("return-under-platform");'
assert s.count(old)==1
p.write_text(s.replace(old,new),encoding='utf-8-sig')
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceCases.cs')
s=p.read_text(encoding='utf-8-sig')
old='checkpoint=node.room.CheckpointIds.Single(),adjacent=true});'
new='checkpoint=node.room.CheckpointIds.Single(),trap=node.room.RoomId=="wwr-summit-d9dd906c0be05107"?"summit/671313029/danger-9159914072777334422":null,adjacent=true});'
assert s.count(old)==1
s=s.replace(old,new)
old='float x=trap.Shape.bounds.center.x;int direction=x>p.x?1:-1;'
new='// Top has no own trap. Walk down the original left approach toward the already observed neighboring floor-hazard region.\n                if(c.room=="wwr-summit-2b668dc9eac49684")trap=traps.Single(t=>t.StableId=="summit/1902879274/danger-9159914072777334422");\n                // Aim into the original gaps, not the centers beneath solid terrain or intervening vines.\n                float x=c.room=="wwr-prologue-e918f1e550fd598f"?.75f:c.room=="wwr-forest-76b24395fccdde01"?254.5f:trap.Shape.bounds.center.x;int direction=x>p.x?1:-1;'
assert s.count(old)==1
s=s.replace(old,new)
old='return Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)?Jump(player,direction):Keys(direction>0?InputKey.D:InputKey.A);'
new='return Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)?Jump(player,direction):c.room is "wwr-prologue-e918f1e550fd598f" or "wwr-forest-76b24395fccdde01"?Aim(player,x):Keys(direction>0?InputKey.D:InputKey.A);'
assert s.count(old)==1
p.write_text(s.replace(old,new),encoding='utf-8-sig')
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceExtras.cs')
s=p.read_text(encoding='utf-8-sig')
old='if(_phase=="observe"){Phase(c.upper?"wide-face":"wide-jump");return Keys();}'
new='if(_phase=="observe"){Phase("wide-jump");return Keys();}'
assert s.count(old)==1
s=s.replace(old,new)
start=s.index('            if(_phase=="wide-face")')
end=s.index('            if(_phase=="wide-jump")',start)
s=s[:start]+'''            if(_phase=="wide-face")
            {
                if(T>.08){Phase("wide-wave");return Keys(opposite,InputKey.J);}
                return Keys(opposite);
            }
'''+s[end:]
old='if(p.y>181.3f&&flag.CanWave){Phase("wide-wave");return Keys(opposite,InputKey.J);}'
new='if(p.y>181.3f&&flag.CanWave){Phase("wide-face");return Keys(opposite);}'
assert s.count(old)==1
s=s.replace(old,new)
old='if(_phase=="wide-wave"){if(T>.08)Phase("wide-cross");return T<.08?Keys(opposite,InputKey.J):Keys(toward);}'
new='if(_phase=="wide-wave"){if(flag.GeneratedCount>0){Phase("wide-cross");return Keys(toward);}if(T>.7)throw new TimeoutException("Air-wave was not generated");return Keys(opposite,InputKey.J);}'
assert s.count(old)==1
s=s.replace(old,new)
old='Finish(pass,pass?null:"Cloud ownership/return mismatch");}'
new='Finish(pass,pass?null:"Cloud ownership/return mismatch");return Keys();}'
assert s.count(old)==1
s=s.replace(old,new)
old='if(T<.3)return Keys(InputKey.D,InputKey.Space);return Aim(player,cloud.transform.position.x);'
new='if(T<.3)return Keys(InputKey.D,InputKey.Space);int direction=cloud.transform.position.x>p.x?1:-1;return Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)?Jump(player,direction,.28f):Aim(player,cloud.transform.position.x);'
assert s.count(old)==1
p.write_text(s.replace(old,new),encoding='utf-8-sig')
print('Imported R10 original drop-through input; explicit Unity compile required.')
