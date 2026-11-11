from pathlib import Path
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceConnections.cs')
s=p.read_text(encoding='utf-8-sig')
old='else if(_phase=="summit-upper-land")keys=Aim(player,294);'
new='else if(_phase=="summit-upper-land")keys=Aim(player,295);'
assert s.count(old)==1
s=s.replace(old,new)
old='// The accepted Scheme already enables drop-through; use its real Down+Jump input on the original one-way support.\n                keys=T<.25?Keys(InputKey.S,InputKey.Space):Keys(InputKey.S);'
new='// The actual Scheme slot for drop-through is disabled. Walk through the normalized two-cell return gap in the new content candidate.\n                keys=Aim(player,293.25f);'
assert s.count(old)==1
p.write_text(s.replace(old,new),encoding='utf-8-sig')
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceExtras.cs')
s=p.read_text(encoding='utf-8-sig')
old='x=upper?279.25f:281'
assert s.count(old)==1
s=s.replace(old,'x=upper?282.25f:281')
old='if(_phase=="observe"){Phase("wide-jump");return Keys();}'
assert s.count(old)==1
s=s.replace(old,'if(_phase=="observe"){Phase(c.upper?"wide-face":"wide-jump");return Keys();}')
old='if(T>.08){Phase("wide-wave");return Keys(opposite,InputKey.J);}\n                return Keys(opposite);'
new='if(player.Context.Facing.FacesRight==(direction<0)){Phase("wide-jump");return Keys();}\n                if(T>1)throw new TimeoutException("Facing did not settle on safe original support");return Keys(opposite);'
assert s.count(old)==1
s=s.replace(old,new)
old='if(p.y>181.3f&&flag.CanWave){Phase("wide-face");return Keys(opposite);}'
assert s.count(old)==1
p.write_text(s.replace(old,'if(p.y>181.3f&&flag.CanWave){Phase("wide-wave");return Keys(opposite,InputKey.J);}'),encoding='utf-8-sig')
print('R11 input targets normalized remaining platform and real return gap; compile explicitly before Play.')
