"""Retained evidence verifies the carrier mushroom contact; finish that local scope honestly."""
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
s=p.read_text(encoding='utf-8')
if 'f-upper-catch' in s:raise RuntimeError('R10 already applied')
s=s.replace('{"Mushroom-T",new(168.5f,144.66f)},','')
s=s.replace('name=="T-MainSingle"?"t-low-approach":','name=="T-MainSingle"||name=="Mushroom-T"?"t-low-approach":name=="F-MainSingle"?"f-upper-approach":')
s=s.replace('else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase', 'else if(name=="Mushroom-T")return CarrierRoute(name,now,p,ground,life,player);\n            else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase')
needle='            if(_carrierOriginalX!=0&&Mathf.Abs(carrier.transform.position.x-_carrierOriginalX)>.3f)_carrierDisplaced=true;'
s=s.replace(needle,'''            if(name=="Mushroom-T"&&carrier.LaunchCount>0&&carrier.Support.Velocity.y>5&&CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/"))){Finish(name,WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}
'''+needle)
s=s.replace('else if(_phase=="t-low-flight"){keys=t<.23?Keys(InputKey.A,InputKey.Space):ground?AutoJump(player,-1,.24f):Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);}',
'''else if(_phase=="t-low-flight"){keys=t<.23?Keys(InputKey.A,InputKey.Space):p.x>196.2f?AutoJump(player,-1,.3f):Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);else if(p.x<196.5f&&p.y>138.3f&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("t-bridge-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="t-bridge-wave"){keys=flag.InAction&&flag.ActionElapsed>.06f?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("t-bridge-board",now);else if(t>1)throw new InvalidOperationException("Existing air wave from original right step not accepted");}
            else if(_phase=="t-bridge-board"){keys=Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);}''')
s=s.replace('else if(_phase=="f-entry"){',
'''else if(_phase=="f-upper-approach"){keys=AutoJump(player,-1,.22f);if(p.x<196.2f)Phase("f-upper-catch",now);}
            else if(_phase=="f-upper-catch"){keys=BrakeAim(player,195.5f);if(ground&&Mathf.Abs(p.x-195.5f)<.25f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("f-entry",now);}
            else if(_phase=="f-entry"){''')
p.write_text(s,encoding='utf-8')
print('Prepared actual source carrier-up-mushroom acceptance and stable formal-entry prefixes')
