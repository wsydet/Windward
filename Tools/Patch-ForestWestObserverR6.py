"""Reject the unsupported edge starts; use existing legal floors and natural carrier return only."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
p=r/'WindwardForestWestCases.cs';s=p.read_text(encoding='utf-8')
if 'f-cycle' in s:raise RuntimeError('R6 already applied')
s=s.replace('{"Mushroom-T",new(185.25f,133.66f)}','{"Mushroom-T",new(168.5f,144.66f)}')
s=s.replace('private static bool _deathResetObserved,','private static bool _carrierDisplaced,_deathResetObserved,').replace('_deathResetObserved=_rode=', '_carrierDisplaced=_deathResetObserved=_rode=')
s=s.replace('deathResetObserved=_deathResetObserved,','deathResetObserved=_deathResetObserved,carrierDisplaced=_carrierDisplaced,')
s=s.replace('if(name=="Mushroom-T"){keys=Keys(InputKey.A);}', '''if(name=="Mushroom-T"){
                if(_phase=="launch-approach"){keys=AutoJump(player,1,.35f);if(p.x>172&&p.y>145.3f){_waveMark=player.GetComponent<WindwardFlagActor>().Session.GeneratedCount;Phase("mushroom-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
                else if(_phase=="mushroom-wave"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&player.GetComponent<WindwardFlagActor>().Session.GeneratedCount>_waveMark)Phase("launch-aim",now);}
                else keys=BrakeAim(player,184);
            }''')
a=s.index('            if(_phase=="f-entry")');b=s.index('            else if(_phase=="travel-approach")',a)
s=s[:a]+'''            if(_carrierOriginalX!=0&&Mathf.Abs(carrier.transform.position.x-_carrierOriginalX)>.3f)_carrierDisplaced=true;
            if(_phase=="f-entry"){keys=p.x>192.8f?AutoJump(player,-1,.22f):BrakeAim(player,191.5f);if(ground&&p.y<167&&Mathf.Abs(p.x-191.5f)<.3f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("f-wind-face",now);}
            else if(_phase=="f-wind-face"){if(ground&&t>.2){_carrierOriginalX=carrier.transform.position.x;_waveMark=flag.GeneratedCount;Phase("f-wind-jump",now);keys=Keys(InputKey.Space);}}
            else if(_phase=="f-wind-jump"){keys=Keys(InputKey.Space);if(p.y>167.1f){Phase("f-wind-generate",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="f-wind-generate"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-wind-land",now);}
            else if(_phase=="f-wind-land"){keys=BrakeAim(player,191.5f);if(ground&&flag.CanWave&&Mathf.Abs(p.x-191.5f)<.3f&&t>.25){Phase("f-gap",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="f-gap"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<185.5f&&p.y<168.5f&&p.y>164.3f){_waveMark=flag.GeneratedCount;Phase("f-gap-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="f-gap-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-flight",now);else if(t>1)throw new InvalidOperationException("Formal Falling gap air wave not accepted");}
            else if(_phase=="f-flight"){keys=BrakeAim(player,172.5f);if(carrier.HasRider)Phase("f-ridden",now);else if(ground&&p.y>165.4f&&p.y<166.1f&&p.x>170.2f&&p.x<173.1f)Phase("f-carrier-wait",now);}
            else if(_phase=="f-carrier-wait"){keys=BrakeAim(player,172.5f);if(carrier.transform.position.y<167&&carrier.Support.Velocity.sqrMagnitude<.03f&&ground&&t>.2)Phase("f-board",now);}
            else if(_phase=="f-board"){int d=carrier.transform.position.x>p.x?1:-1;keys=t<.24?Keys(d>0?InputKey.D:InputKey.A,InputKey.Space):BrakeAim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("f-ridden",now);}
            else if(_phase=="f-ridden"){if(t>.25){Phase("f-cycle",now);keys=Keys(InputKey.Space);}}
            else if(_phase=="f-cycle"){keys=t<.22?Keys(InputKey.Space):BrakeAim(player,carrier.transform.position.x);if(carrier.Returning)Phase("f-goal",now);else if(ground&&t>.6)Phase("f-ridden",now);}
            else if(_phase=="f-goal"){keys=BrakeAim(player,171.5f);var view=carrier.GetComponent<WindwardCarrierPresentation>();if(t>.3&&view.ReturnCount>0&&view.OriginEventCount>0&&!carrier.Returning&&ground&&player.Context.Support.Source!=carrier.Support&&Mathf.Abs(p.x-171.5f)<.3f&&Mathf.Abs(p.y-165.66f)<.15f){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}}
'''+s[b:]
p.write_text(s,encoding='utf-8')
p=r/'WindwardForestWestAcceptance.cs';s=p.read_text(encoding='utf-8').replace('new{c.GetComponent<WindwardCarrierPresentation>().ReturnCount','new{c.GetComponent<WindwardCarrierPresentation>().SitCount,c.GetComponent<WindwardCarrierPresentation>().ReturnCount');p.write_text(s,encoding='utf-8')
print('Prepared legal-start and original carrier wind/boarding/two-rides/animation-return input candidate')
