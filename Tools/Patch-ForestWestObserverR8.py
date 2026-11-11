"""Use retained shortfall and ceiling traces; all control remains keyboard-only."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
p=r/'WindwardForestWestCases.cs';s=p.read_text(encoding='utf-8')
if 'mush-short-jump' in s:raise RuntimeError('R8 already applied')
s=s.replace('if(_phase=="launch-approach"){keys=Keys(InputKey.D);if(p.x>171.2f&&p.y>140.5f){',
'''if(_phase=="launch-approach"){if(ground&&t>.1){Phase("mush-short-jump",now);keys=Keys(InputKey.D,InputKey.Space);}}
                else if(_phase=="mush-short-jump"){keys=t<.08?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(p.x>171.2f&&p.y>145.2f&&p.y<147.8f){''')
s=s.replace('p.x<190.75f&&player.Context.JumpWindow.CanJump','p.x<190.15f&&player.Context.JumpWindow.CanJump').replace('else if(p.x<190.2f)throw','else if(p.x<189.4f)throw')
s=s.replace('if(p.x<184.1f&&p.y>164.3f)', 'if(p.x<180.2f&&p.y>163.8f)')
s=s.replace('if(_phase=="f-flight"){keys=BrakeAim(player,172.5f);','if(_phase=="f-flight"){keys=BrakeAim(player,carrier.transform.position.x);')
s=s.replace('else if(_phase=="f-ridden"){if(t>.25){Phase("f-cycle",now);keys=Keys(InputKey.Space);}}',
'''else if(_phase=="f-ridden"){if(t>.06&&carrier.HasRider){if(name=="Carrier-F"){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}Phase("f-depart",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="f-depart"){keys=t<.24?Keys(InputKey.A,InputKey.Space):BrakeAim(player,171.5f);if(t>.3&&ground&&player.Context.Support.Source!=carrier.Support&&Mathf.Abs(p.x-171.5f)<.3f&&Mathf.Abs(p.y-165.66f)<.15f){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}}''')
s=s.replace('else if(travel){if(t>.2&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-refresh",now);keys=Keys(InputKey.A,InputKey.J);}}', 'else if(travel){if(p.x<188.5f&&t>.35){Phase("travel-mushroom",now);keys=Keys(InputKey.A,InputKey.Space);}}')
s=s.replace('if(p.y>139.5f&&p.x<180.5f&&flag.CanWave)','if(p.y>136.4f&&p.x<177.3f&&flag.CanWave)')
s=s.replace('else if(_phase=="travel-exit-wave"){keys=Keys(InputKey.D,InputKey.J);','else if(_phase=="travel-exit-wave"){keys=flag.InAction&&flag.ActionElapsed>.06f?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.J);')
p.write_text(s,encoding='utf-8')
p=r/'WindwardForestWestAcceptance.cs';s=p.read_text(encoding='utf-8');needle='                var result=MainRoute(name,now,p,ground,flow,life,player);'
s=s.replace(needle,'                if(player.CurrentStateId=="air-jump")throw new InvalidOperationException("Future air-jump state is outside this selected original-mechanism route");\n'+needle)
p.write_text(s,encoding='utf-8')
print('Prepared short jump, existing edge/coyote jump, late Falling boarding and original Travel wall approach')
