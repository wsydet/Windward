"""Use retained R3 traces to correct only real-input routes; apply while idle."""
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
s=p.read_text(encoding='utf-8')
if 'travel-settle' in s:raise RuntimeError('R4 already applied')
s=s.replace('if(p.y>168.5f)Phase("carrier-wave",now);','if(p.y>167.2f)Phase("carrier-wave",now);')
s=s.replace('if(p.x<195&&p.y>139)Phase("launch-aim",now);','if(p.x<196&&p.y>139){_waveMark=player.GetComponent<WindwardFlagActor>().Session.GeneratedCount;Phase("mushroom-wave",now);}')
s=s.replace('}else keys=Aim(player,184);','}else if(_phase=="mushroom-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&player.GetComponent<WindwardFlagActor>().Session.GeneratedCount>_waveMark)Phase("launch-aim",now);}else keys=Aim(player,184);')
a=s.index('                bool left=name=="Dandelion-FLeft"');b=s.index('\n            }',a)
s=s[:a]+'''                bool left=name=="Dandelion-FLeft";float target=left?177.25f:187;
                if(_phase=="launch-approach"){keys=Keys(left?InputKey.D:InputKey.A);if(left?p.x>173.1f:p.x<190.9f)Phase("flower-jump",now);}
                else if(_phase=="flower-jump"){keys=t<.24?Keys(left?InputKey.D:InputKey.A,InputKey.Space):Aim(player,target);if(t>.24)Phase("launch-aim",now);}
                else keys=Aim(player,target);'''+s[b:]
s=s.replace('Phase("carrier-approach",now);keys=Keys();','Phase("travel-settle",now);keys=Keys();')
s=s.replace('else if(_phase=="falling-approach"){keys=AutoJump(player,-1,.4f);if(p.x<193&&p.y>169){Phase("carrier-board",now);}}',
'''else if(_phase=="travel-settle"){if(Settle(player,195.5f,out keys))Phase("carrier-approach",now);}
            else if(_phase=="falling-approach"){keys=AutoJump(player,-1,.4f);if(p.x<196.5f&&p.y>170){_waveMark=flag.GeneratedCount;Phase("falling-wave",now);}}
            else if(_phase=="falling-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("carrier-board",now);else if(t>1)throw new InvalidOperationException("Formal Falling air wave not accepted");}''')
s=s.replace('Phase("route-left",now);keys=Keys(InputKey.A,InputKey.Space);','Phase("falling-depart",now);keys=Keys(InputKey.A,InputKey.Space);')
s=s.replace('else if(_phase=="route-left"){','else if(_phase=="falling-depart"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Aim(player,171.5f);if(t>.22)Phase("route-left",now);}\n            else if(_phase=="route-left"){')
p.write_text(s,encoding='utf-8')
print('Prepared trace-based legal jump/air-wave/boarding routes; no player or world mutations')
