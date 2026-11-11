from pathlib import Path
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptanceConnections.cs')
s=p.read_text(encoding='utf-8-sig')
assert s.count('if(p.y>22.4f)Phase("teaching-land");')==1
s=s.replace('if(p.y>22.4f)Phase("teaching-land");','if(p.y>25.4f)Phase("teaching-land");')
assert s.count('if(p.y>69.1f&&flag.CanWave)')==1
s=s.replace('if(p.y>69.1f&&flag.CanWave)','if(p.y>71.2f&&flag.CanWave)')
s=s.replace('if(flag.InAction&&flag.ActionElapsed>.08f)Phase("summit-upper-land");','if(flag.GeneratedCount>0)Phase("summit-upper-land");')
p.write_text(s,encoding='utf-8-sig')
print('Imported R9 input only; request Unity compile before Play.')
