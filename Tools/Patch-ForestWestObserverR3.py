"""Extend the Falling reciprocal input to its original checkpoint; keep checkpoint retention intact."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
p=r/'WindwardForestWestCases.cs';s=p.read_text(encoding='utf-8')
if 'edge-back-lift' in s:raise RuntimeError('R3 already applied')
s=s.replace('float target=travel?201:200.5f;','float target=travel?201:193;')
s=s.replace('if(t>.3)Phase("edge-back",now);','if(t>.3)Phase(travel?"edge-back":"edge-back-lift",now);')
s=s.replace('else if(_phase=="edge-back"){keys=Keys(InputKey.D);',
'''else if(_phase=="edge-back-lift"){keys=p.x<197.5f?AutoJump(player,1,.22f):Aim(player,198.5f);if(ground&&p.x>197.5f)Phase("edge-back",now);else if(t>6)throw new InvalidOperationException("Original Falling right support not regained");}
            else if(_phase=="edge-back"){keys=Keys(InputKey.D);''')
s=s.replace('Phase("carrier-wave",now);keys=Keys(travel?InputKey.A:InputKey.D,InputKey.J);','Phase(travel?"carrier-wave":"carrier-rise",now);keys=travel?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.Space);')
s=s.replace('else if(_phase=="carrier-wave"){keys=', 'else if(_phase=="carrier-rise"){keys=Keys(InputKey.D,InputKey.Space);if(p.y>168.5f)Phase("carrier-wave",now);else if(t>2)throw new InvalidOperationException("Original left ledge jump did not reach carrier wind height");}\n            else if(_phase=="carrier-wave"){keys=')
p.write_text(s,encoding='utf-8')
print('Prepared Falling reciprocal input: activate original checkpoint, regain original right support, then cross back')
